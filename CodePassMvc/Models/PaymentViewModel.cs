using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;

namespace CodePassMvc.Models
{
    /// <summary>
    /// Ödeme formu. Ödeme simülasyon: kart bilgisi hiçbir yere gönderilmez,
    /// sadece formatı kontrol edilir ve son 4 hane siparişe yazılır.
    /// </summary>
    public class PaymentViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Enter the card holder's name.")]
        [StringLength(60)]
        public string CardHolderName { get; set; }

        [Required(ErrorMessage = "Enter the card number.")]
        public string CardNumber { get; set; }

        [Required(ErrorMessage = "Enter the expiry date.")]
        public string ExpiryDate { get; set; }

        [Required(ErrorMessage = "Enter the CVV.")]
        public string CVV { get; set; }

        // Sayfada gösterilen sepet özeti (formdan okunmaz)
        public List<CartItem> Cart { get; set; } = new List<CartItem>();

        public decimal Total
        {
            get { return Cart.Sum(c => c.Price); }
        }

        public string CardDigits
        {
            get { return new string((CardNumber ?? "").Where(char.IsDigit).ToArray()); }
        }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var digits = CardDigits;
            if (!string.IsNullOrEmpty(CardNumber) && (digits.Length < 13 || digits.Length > 19 || !PassesLuhn(digits)))
                yield return new ValidationResult("This card number is not valid.", new[] { "CardNumber" });

            if (!string.IsNullOrEmpty(ExpiryDate) && !IsFutureExpiry(ExpiryDate))
                yield return new ValidationResult("Enter a valid expiry date (MM/YY) that is not in the past.", new[] { "ExpiryDate" });

            var cvv = (CVV ?? "").Trim();
            if (!string.IsNullOrEmpty(CVV) && (cvv.Length < 3 || cvv.Length > 4 || !cvv.All(char.IsDigit)))
                yield return new ValidationResult("CVV must be 3 or 4 digits.", new[] { "CVV" });
        }

        /// <summary>Kart numaralarının son hanesi bu algoritmayla kontrol edilir (yazım hatalarını yakalar).</summary>
        public static bool PassesLuhn(string digits)
        {
            int sum = 0;
            bool doubleIt = false;
            for (int i = digits.Length - 1; i >= 0; i--)
            {
                int d = digits[i] - '0';
                if (doubleIt)
                {
                    d *= 2;
                    if (d > 9) d -= 9;
                }
                sum += d;
                doubleIt = !doubleIt;
            }
            return sum % 10 == 0;
        }

        private static bool IsFutureExpiry(string value)
        {
            DateTime parsed;
            if (!DateTime.TryParseExact(value.Trim(), "MM/yy", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                return false;

            // Kart, son kullanma ayının sonuna kadar geçerlidir.
            var endOfMonth = new DateTime(parsed.Year, parsed.Month, 1).AddMonths(1);
            return endOfMonth > DateTime.Now && parsed.Year <= DateTime.Now.Year + 20;
        }
    }

    /// <summary>Kart bilgisi geçtikten sonra 3D Secure adımına kadar oturumda tutulan bilgi.</summary>
    [Serializable]
    public class PendingPayment
    {
        public string CardLast4 { get; set; }
        public decimal Total { get; set; }
    }
}
