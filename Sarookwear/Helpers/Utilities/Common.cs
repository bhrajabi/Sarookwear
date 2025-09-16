using System;

public static class Common
{
    public static string GenerateVerificationCode(int length)
    {
        return GenerateRandomString("123456789".ToCharArray(), length);
    }

    private static string GenerateRandomString(char[] charArray, int length)
    {
        var str = string.Empty;
        var random = new Random((int)DateTime.Now.Ticks + length);
        for (int i = 0; i < length; i++)
        {
            var index = random.Next(1, charArray.Length);
            if (!str.Contains(charArray.GetValue(index).ToString()))
            {
                str += charArray.GetValue(index);
            }
            else
            {
                i--;
            }
        }
        return str;
    }

    public static string GenerateTimeStampKey(string data, int durationInMinutes)
    {
        var expireAt = DateTime.Now.AddMinutes(durationInMinutes);
        var text = data + "@" + expireAt.ToString();

        return text.Encrypt();
    }

    public static bool IsValidTimeStampKey(string data, string key)
    {
        var plain_text = key.Decrypt();
        var parts = plain_text.Split('@');

        if (parts.Length != 2)
        {
            return false;// Result.InvalidCode;
        }

        if (data != parts[0])
        {
            return false;// Result.InvalidCode;
        }

        var expireAt = DateTime.Parse(parts[1]);
        if (DateTime.Now > expireAt)
        {
            return false;// Result.IsExpired;
        }

        return true;// Result.Success;
    }

}