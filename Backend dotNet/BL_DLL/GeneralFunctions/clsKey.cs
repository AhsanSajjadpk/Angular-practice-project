using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace HRA.LicenseCore
{
    public class clsKey
    {
        ////// Methods
        //public object ExtractKeyFBits(string KeyCode, string UserName, string ProjName)
        //{
        //    if (this.ValidateKeyCode(KeyCode, UserName, ProjName))
        //    {
        //        object obj6 = Module1.DigestStrToHexStr((Strings.LCase(UserName) + Strings.LCase(ProjName)));
        //        object obj3 = Strings.Right(KeyCode, 4);
        //        object obj5 = Strings.Right(Conversions.ToString(obj6), 4);
        //        string str = Module2.HexStrToBinStr(Conversions.ToString(obj3));
        //        string str2 = Module2.HexStrToBinStr(Conversions.ToString(obj5));
        //        byte num = System.Convert.ToByte(Strings.Asc(Strings.Mid(str, 1, 1)));
        //        object left = Strings.Asc(Strings.Mid(str, 2, 1));
        //        byte num3 = System.Convert.ToByte(Strings.Asc(Strings.Mid(str2, 1, 1)));
        //        byte right = System.Convert.ToByte(Strings.Asc(Strings.Mid(str2, 2, 1)));
        //        long num2 = System.Convert.ToInt64(System.Convert.ToUInt64((num ^ num3)));
        //        long num4 = Conversions.ToLong(Operators.XorObject(left, right));
        //        return ((num2 * 0x100) | num4);
        //    }
        //    return 0;
        //}

        //public string FormatKeyCode(string StrIn, long GrpLen)
        //{
        //    string str3 = "";
        //    long num3 = Strings.Len(StrIn);
        //    object left = Conversion.Int(System.Convert.ToDouble((System.Convert.ToDouble(num3) / System.Convert.ToDouble(GrpLen))));
        //    object obj3 = (num3 % GrpLen);
        //    long num4 = Conversions.ToLong(Operators.SubtractObject(left, 1));
        //    long i = 0;
        //    while ((i <= num4))
        //    {
        //        long num2 = ((i * GrpLen) + 1);
        //        string str2 = Strings.Mid(StrIn, System.Convert.ToInt32(num2), System.Convert.ToInt32(GrpLen));
        //        if ((i > 0))
        //            str3 = (str3 + "-" + str2);
        //        else
        //            str3 = (str3 + str2);
        //        i = (i + 1);
        //    }
        //    if (Operators.ConditionalCompareObjectGreater(obj3, 0, false))
        //        str3 = (str3 + "-" + Strings.Right(StrIn, Conversions.ToInteger(obj3)));
        //    return str3;
        //}

        //public string GenKeyString(string UserName, string ProdName, long F_Code)
        //{
        //    string str = Module2.HexStrToBinStr(Module1.DigestStrToHexStr((Strings.LCase(UserName) + Strings.LCase(ProdName))));
        //    long num3 = (F_Code & 0xFFFF);
        //    byte num2 = System.Convert.ToByte((num3 & 0xFF));
        //    byte num = System.Convert.ToByte((System.Convert.ToInt64(Math.Round(System.Convert.ToDouble((System.Convert.ToDouble((num3 & 0xFF00)) / 256)))) & 0xFF));
        //    object objectValue = Strings.Mid(str, Strings.Len(str), 1);
        //    object obj5 = Strings.Mid(str, (Strings.Len(str) - 1), 1);
        //    object[] arguments = new object[] { RuntimeHelpers.GetObjectValue(objectValue) };
        //    bool[] copyBack = new bool[] { true };
        //    if (copyBack[0])
        //        objectValue = RuntimeHelpers.GetObjectValue(arguments[0]);
        //    byte charCode = Conversions.ToByte(NewLateBinding.LateGet(null/* TODO Change to default(_) if this is not a reference type */, typeof(Strings), "Asc", arguments, null/* TODO Change to default(_) if this is not a reference type */, null/* TODO Change to default(_) if this is not a reference type */, copyBack));
        //    object[] objArray = new object[] { RuntimeHelpers.GetObjectValue(obj5) };
        //    copyBack = new bool[] { true };
        //    if (copyBack[0])
        //        obj5 = RuntimeHelpers.GetObjectValue(objArray[0]);
        //    byte num5 = Conversions.ToByte(NewLateBinding.LateGet(null/* TODO Change to default(_) if this is not a reference type */, typeof(Strings), "Asc", objArray, null/* TODO Change to default(_) if this is not a reference type */, null/* TODO Change to default(_) if this is not a reference type */, copyBack));
        //    charCode = System.Convert.ToByte((charCode ^ num2));
        //    num5 = System.Convert.ToByte((num5 ^ num));
        //    object right = Strings.Chr(charCode);
        //    object obj3 = Strings.Chr(num5);
        //    str = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Strings.Mid(str, 1, (Strings.Len(str) - 2)), obj3), right));
        //    str = Strings.Mid(str, 3, (Strings.Len(str) - 2));
        //    object obj6 = Module1.DigestStrToHexStr(str);
        //    object left = Strings.Mid(Conversions.ToString(obj6), 1, 2);
        //    object obj8 = Strings.Mid(Conversions.ToString(obj6), (Strings.Len(RuntimeHelpers.GetObjectValue(obj6)) - 1), 2);
        //    object obj9 = Module2.BinStrToHexStr(str);
        //    return Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(left, obj8), obj9));
        //}

        //public bool ValidateKeyCode(string KeyCode, string UserName, string ProjName)
        //{
        //    bool flag2 = false;
        //    if ((Strings.Len(KeyCode) == 0x20))
        //    {
        //        string str2 = Module1.DigestStrToHexStr(Strings.Right(Conversions.ToString(Module2.HexStrToBinStr(KeyCode)), 14));
        //        object right = (Strings.Left(str2, 2) + Strings.Right(str2, 2));
        //        if (Operators.ConditionalCompareObjectEqual(Strings.Left(KeyCode, 4), right, false))
        //            flag2 = true;
        //        else
        //            flag2 = false;
        //        if (!flag2)
        //            return flag2;
        //        string str5 = Module1.DigestStrToHexStr((Strings.LCase(UserName) + Strings.LCase(ProjName)));
        //        string str = Strings.Mid(KeyCode, 5, 0x18);
        //        str5 = Strings.Mid(str5, 5, 0x18);
        //        return (str == str5);
        //    }
        //    return false;
        //}
    }
}
