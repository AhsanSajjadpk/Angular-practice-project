using BL_DLL.Controller;
using Microsoft.VisualBasic;
using MODELS_DLL.Models;

public class clsPasswordEvaluator
{
    public static string Password { get; set; }
    public static int Length { get; set; }

    public static int TotalNumberChars { get; set; }

    public bool ContainsNumberChars
    {
        get
        {
            return TotalNumberChars > 0;
        }
    }

    public static int TotalUppercaseChars { get; set; }

    public static bool ContainsUppercaseChars
    {
        get
        {
            return TotalUppercaseChars > 0;
        }
    }

    public static int TotalLowercaseChars { get; set; }

    public static bool ContainsLowercaseChars
    {
        get
        {
            return TotalLowercaseChars > 0;
        }
    }

    public static int TotalSpecialChars { get; set; }

    public static bool ContainsSpecialChars
    {
        get
        {
            return TotalSpecialChars > 0;
        }
    }

    public void checkPassword(string password)
    {
        password = password.Trim();
        Length = password.Length;        

        foreach (var c in password)
        {
            var charCode = System.Convert.ToInt32(Strings.AscW(c));

            if (charCode >= 48 && charCode <= 57)
                TotalNumberChars += 1;
            else if (charCode >= 65 && charCode <= 90)
                TotalUppercaseChars += 1;
            else if (charCode >= 97 && charCode <= 122)
                TotalLowercaseChars += 1;
            else
                TotalSpecialChars += 1;
        }
    }

    public bool StrongEnough(string Password)
    {
        checkPassword(Password);
        if (Length < 8)
            return false; // Settings.PasswordMinLength
        if (!ContainsLowercaseChars && !ContainsUppercaseChars)
            return false;
        if (TotalSpecialChars < 1)
            return false;
        if (TotalLowercaseChars < 3)
            return false;
        if (TotalUppercaseChars < 1)
            return false;
        return true;
    }
}
