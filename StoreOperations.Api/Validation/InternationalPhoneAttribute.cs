using System.ComponentModel.DataAnnotations;
using PhoneNumbers;

namespace StoreOperations.Api.Validation;

public class InternationalPhoneAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        if (value is not string phoneNumber ||
            string.IsNullOrWhiteSpace(phoneNumber))
        {
            return false;
        }

        try
        {
            var phoneUtil = PhoneNumberUtil.GetInstance();

            var parsedNumber = phoneUtil.Parse(
                phoneNumber,
                null);

            return phoneUtil.IsValidNumber(parsedNumber);
        }
        catch (NumberParseException)
        {
            return false;
        }
    }
}
