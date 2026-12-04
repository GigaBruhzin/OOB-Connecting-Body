using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace OliveBranchBakes.Branches.RainbowCity.Models
{
    public class Customer
    {
        private string firstName = "";
        private string lastName = "";
        private string phone = "";
        private string email = "";

        public Customer()
        {
        }

        public Customer(string firstName, string lastName, string phone, string email)
        {
            FirstName = firstName;
            LastName = lastName;
            Phone = phone;
            Email = email;
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = RequireName(value, "first name"); }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = RequireName(value, "last name"); }
        }

        // Stored as 10 digits so "(334) 555-0123" and "334.555.0123" match.
        public string Phone
        {
            get { return phone; }
            set
            {
                string digits = new string((value ?? "").Where(char.IsDigit).ToArray());
                if (digits.Length == 11 && digits[0] == '1')
                {
                    digits = digits.Substring(1);
                }
                if (digits.Length != 10)
                {
                    throw new ArgumentException("Please enter a 10-digit phone number, like (334) 555-0123.");
                }
                phone = digits;
            }
        }

        // Email is optional for guests, so an empty value is allowed here.
        // AccountService (3C) requires it for accounts.
        public string Email
        {
            get { return email; }
            set
            {
                string trimmed = (value ?? "").Trim();
                if (trimmed.Length > 0 && !IsValidEmail(trimmed))
                {
                    throw new ArgumentException("Please enter an email address like name@example.com.");
                }
                email = trimmed;
            }
        }

        public ContactMethod PreferredContact { get; set; } = ContactMethod.Phone;

        public string Allergies { get; set; } = "";

        [JsonIgnore]
        public string FullName => $"{FirstName} {LastName}";

        [JsonIgnore]
        public string PhoneDisplay =>
            Phone.Length == 10 ? $"({Phone.Substring(0, 3)}) {Phone.Substring(3, 3)}-{Phone.Substring(6)}" : Phone;

        public static bool IsValidEmail(string value)
        {
            return Regex.IsMatch(value ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        private static string RequireName(string value, string label)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException($"Please enter your {label}.");
            }
            string trimmed = value.Trim();
            if (trimmed.Length > 40)
            {
                throw new ArgumentException($"Your {label} can be at most 40 characters.");
            }
            return trimmed;
        }
    }
}
