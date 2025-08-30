
using System.Text.RegularExpressions;
using Exchangable_App.Domain.Entities;
using FluentValidation;

namespace Exchangable_App.Application.Validation
{
    public class UserValidation : AbstractValidator<User>
    {
        public UserValidation()
        {
            RuleFor(e => e.UserName)
                .NotEmpty().WithMessage("Full name is required.");

            RuleFor(e => e.Location)
                .NotEmpty().WithMessage("Location is required.")
                .Must(BeCityAndStreet).WithMessage("Location must contain both a city and a street (e.g., 'Cairo, Tahrir Street').");
        }

        //private bool BeFourValidNames(string fullName)
        //{
        //    var names = fullName?.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        //    if (names?.Length != 4) return false;

        //    return names.All(name =>
        //        name.Length >= 2 &&
        //        Regex.IsMatch(name, @"^[A-Za-z]+$")); 
        //}

        private bool BeCityAndStreet(string location)
        {
            if (string.IsNullOrWhiteSpace(location)) return false;

           
            var parts = location.Split(',', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2) return false;

            var city = parts[0].Trim();
            var street = parts[1].Trim();

            return city.Length >= 2 && street.Length >= 3;
        }
    }
}
