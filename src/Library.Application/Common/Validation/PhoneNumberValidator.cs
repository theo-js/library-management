using PhoneNumbers;

namespace Library.Application.Common.Validation;

public static class PhoneNumberValidator
{
    public static bool BeValidPhoneNumber(this string phoneNumber, string? region = "BE")
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return false;

        try
        {
            var phoneUtil = PhoneNumberUtil.GetInstance();
            var number = phoneUtil.Parse(phoneNumber, region);

            return phoneUtil.IsValidNumber(number);
        }
        catch (NumberParseException)
        {
            return false;
        }
    }
}
