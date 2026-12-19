using System;
using System.ComponentModel;
using System.Configuration;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace CodePassMvc.Models
{
    public class CodePassContext : DbContext
    {
        // Bağlantı dizesi Web.config'teki "DefaultConnection"dan gelir.
        // ARM Windows'ta (ör. Apple Silicon Mac'te Parallels) LocalDbConnection onu çalışır hale getirir.
        public CodePassContext() : base(LocalDbConnection.Resolve("DefaultConnection"))
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Artist> Artists { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Satışı olan bir konser silinirse siparişler de silinmesin.
            modelBuilder.Entity<Order>()
                .HasRequired(o => o.Artist)
                .WithMany()
                .HasForeignKey(o => o.ArtistId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Order>()
                .HasIndex(o => o.Code)
                .IsUnique();

            base.OnModelCreating(modelBuilder);
        }
    }

    /// <summary>
    /// ARM Windows'ta "(localdb)\..." adresi çalışmaz: ARM64 uygulama, LocalDB'nin x64
    /// SQLUserInstance.dll dosyasını yükleyemez ("%1 is not a valid Win32 application").
    /// Bu sınıf ARM'de LocalDB'yi başlatıp güncel pipe adresini bulur ve onu kullanır.
    /// Pipe adresi LocalDB her yeniden başladığında değiştiği için sonuç kısa süre önbellekte tutulur.
    /// Normal (x64/x86) Windows'ta hiçbir şey yapmaz, Web.config'teki değer aynen kullanılır.
    /// </summary>
    public static class LocalDbConnection
    {
        private static readonly object Sync = new object();
        private static readonly TimeSpan RecheckAfter = TimeSpan.FromSeconds(60);
        private static readonly Regex LocalDbSource = new Regex(@"^\(localdb\)\\(?<instance>.+)$", RegexOptions.IgnoreCase);
        private static readonly Regex PipeName = new Regex(@"np:\\\\\.\\pipe\\\S+", RegexOptions.IgnoreCase);

        private static string _cached;
        private static DateTime _checkedAtUtc;

        public static string Resolve(string name)
        {
            var configured = ConfigurationManager.ConnectionStrings[name];
            if (configured == null)
                return "name=" + name;

            var connectionString = configured.ConnectionString;
            if (RuntimeInformation.ProcessArchitecture != Architecture.Arm64)
                return connectionString;

            var builder = new SqlConnectionStringBuilder(connectionString);
            var match = LocalDbSource.Match(builder.DataSource ?? "");
            if (!match.Success)
                return connectionString;

            lock (Sync)
            {
                if (_cached != null && DateTime.UtcNow - _checkedAtUtc < RecheckAfter)
                    return _cached;

                var instance = match.Groups["instance"].Value;
                var pipe = ReadPipe(instance);
                if (pipe == null)
                {
                    // LocalDB boşta kalınca kendini kapatır; kapalıysa başlat ve tekrar oku.
                    RunSqlLocalDb("start \"" + instance + "\"");
                    pipe = ReadPipe(instance);
                }

                if (pipe == null)
                    return connectionString; // Bulunamadı: en azından orijinal hatayı görelim.

                builder.DataSource = pipe;
                _cached = builder.ConnectionString;
                _checkedAtUtc = DateTime.UtcNow;
                return _cached;
            }
        }

        private static string ReadPipe(string instance)
        {
            // "Instance pipe name" satırı sadece LocalDB çalışırken dolu olur.
            var output = RunSqlLocalDb("info \"" + instance + "\"");
            if (output == null)
                return null;

            var match = PipeName.Match(output);
            return match.Success ? match.Value : null;
        }

        private static string RunSqlLocalDb(string arguments)
        {
            foreach (var exe in SqlLocalDbCandidates())
            {
                try
                {
                    var info = new ProcessStartInfo(exe, arguments)
                    {
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true
                    };

                    using (var process = Process.Start(info))
                    {
                        var output = process.StandardOutput.ReadToEnd();
                        process.WaitForExit(15000);
                        return output;
                    }
                }
                catch (Win32Exception)
                {
                    // Bu yolda yok; sıradakini dene.
                }
            }
            return null;
        }

        private static string[] SqlLocalDbCandidates()
        {
            var installed = new string[0];
            var root = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                "Microsoft SQL Server");

            if (Directory.Exists(root))
            {
                // En yeni sürüm önce (160 > 150 > 130 ...)
                installed = Directory.GetDirectories(root)
                    .Select(d => Path.Combine(d, "Tools", "Binn", "SqlLocalDB.exe"))
                    .Where(File.Exists)
                    .OrderByDescending(p => p, StringComparer.OrdinalIgnoreCase)
                    .ToArray();
            }

            // PATH'teki sürüm de denensin.
            return installed.Concat(new[] { "SqlLocalDB.exe" }).ToArray();
        }
    }
}
