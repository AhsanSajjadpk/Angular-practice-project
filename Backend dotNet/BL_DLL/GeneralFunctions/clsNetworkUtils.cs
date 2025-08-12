using System;
using System.Collections.Generic;
using System.Diagnostics;

using System.Runtime.InteropServices;
using System.Net.NetworkInformation;
using BL_DLL.General;
using Microsoft.VisualBasic;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.CodeDom.Compiler;
using System.Management;

public class clsNetworkUtils
{
    private readonly clsEncryption _encryption;
  
    public clsNetworkUtils(clsEncryption encrypt)
    {
        _encryption = encrypt;
    }
    #region -------------------GetMACAddress----------------
    public string GetMACAddress()
    {
        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return GetWindowsMACAddress();
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                return GetLinuxMACAddress();
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                return GetMacMACAddress();
            }

            return "Unknown OS";
        }
        catch
        {
            return string.Empty;
        }
    }

    // For Windows, NetworkInterface class works cross-platform
    private string GetWindowsMACAddress()
    {
        var mac = NetworkInterface
            .GetAllNetworkInterfaces()
            .Where(nic =>
                nic.OperationalStatus == OperationalStatus.Up &&
                nic.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                nic.GetPhysicalAddress().GetAddressBytes().Length == 6) // Valid MAC
            .Select(nic => nic.GetPhysicalAddress().ToString())
            .FirstOrDefault();

        return mac?.Replace(":", "").Replace("-", "") ?? string.Empty;
    }

    // For Linux, we can also use NetworkInterface but the `/sys/class/net/eth0/address` approach might be used too
    private string GetLinuxMACAddress()
    {
        try
        {
            string mac = string.Empty;
            var interfaces = NetworkInterface.GetAllNetworkInterfaces();

            foreach (var nic in interfaces)
            {
                if (nic.OperationalStatus == OperationalStatus.Up && nic.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                {
                    mac = nic.GetPhysicalAddress().ToString();
                    break;
                }
            }

            return mac?.Replace(":", "").Replace("-", "") ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    // For macOS, we can use NetworkInterface or `ifconfig` command as well
    private string GetMacMACAddress()
    {
        try
        {
            string mac = string.Empty;
            var interfaces = NetworkInterface.GetAllNetworkInterfaces();

            foreach (var nic in interfaces)
            {
                if (nic.OperationalStatus == OperationalStatus.Up && nic.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                {
                    mac = nic.GetPhysicalAddress().ToString();
                    break;
                }
            }

            return mac?.Replace(":", "").Replace("-", "") ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    #endregion 

    #region -------GetMotherboardID-------------------

    public string GetMotherboardID()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return GetWindowsMotherboardID();
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return GetLinuxMotherboardID();
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return GetMacMotherboardID();
        }

        return "Unknown OS";
    }

    private string GetWindowsMotherboardID()
    {
        try
        {
            var searcher = new System.Management.ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BaseBoard");
            foreach (var obj in searcher.Get())
            {
                return obj["SerialNumber"]?.ToString()?.Trim();
            }
        }
        catch
        {
            return "Unavailable";
        }

        return "Unavailable";
    }
   
    private string GetLinuxMotherboardID()
    {
        try
        {
            string path = "/sys/class/dmi/id/board_serial";
            if (File.Exists(path))
            {
                return File.ReadAllText(path).Trim();
            }
        }
        catch
        {
            return "Unavailable";
        }

        return "Unavailable";
    }

    private string GetMacMotherboardID()
    {
        try
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "ioreg",
                    Arguments = "-l | grep IOPlatformSerialNumber",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };

            process.Start();
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            if (!string.IsNullOrWhiteSpace(output))
            {
                var parts = output.Split('"');
                if (parts.Length > 3)
                    return parts[3]; // The serial number
            }
        }
        catch
        {
            return "Unavailable";
        }

        return "Unavailable";
    }

    #endregion

    #region --------GetProcessorID--------------------

    public string GetProcessorId()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return GetWindowsProcessorId();
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return GetLinuxProcessorId();
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return GetMacProcessorId();
        }

        return "Unknown OS";
    }

    private string GetWindowsProcessorId()
    {
        try
        {
            var searcher = new System.Management.ManagementObjectSearcher("select ProcessorId from Win32_Processor");
            foreach (var item in searcher.Get())
            {
                return item["ProcessorId"]?.ToString()?.Trim();
            }
        }
        catch { }

        return "Unavailable";
    }

    private string GetLinuxProcessorId()
    {
        try
        {
            var cpuInfo = File.ReadAllText("/proc/cpuinfo");
            foreach (var line in cpuInfo.Split('\n'))
            {
                if (line.StartsWith("Serial") || line.StartsWith("Processor"))
                {
                    return line.Split(':')[1].Trim();
                }
            }
        }
        catch { }

        return "Unavailable";
    }

    private string GetMacProcessorId()
    {
        try
        {
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "system_profiler",
                    Arguments = "SPHardwareDataType",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            process.Start();
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            using (var reader = new StringReader(output))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line.Trim().StartsWith("Serial Number"))
                    {
                        return line.Split(":")[1].Trim();
                    }
                }
            }
        }
        catch { }

        return "Unavailable";
    }


    #endregion
    public string GenerateIdentification()
    {
        string combinedata = GetID();//GetMACAddress() + GetMotherboardID() + GetProcessorId();
        string base64String = Convert.ToBase64String(_encryption.EncryptPass(combinedata));
        return base64String;
    }
    public string GenerateLisence(string IdentificationId)
    {
        // string combinedata = GetMACAddress() + GetMotherboardID() + GetProcessorId();
        // string base64String = Convert.ToBase64String(_encryptor.EncryptPass(GetID()));

        string againbase64String = Convert.ToBase64String(_encryption.EncryptPass(IdentificationId));
        return againbase64String;
    }

    public string GetID()
    {
        string identificationId = GetMotherboardID().Replace(".", "") + GetProcessorId().Replace(".", "") + GetVolumeSerial().Replace(".", "");
        return identificationId;
    }

    public string GetDecryptKEy()
    {
        return _encryption.EncryptDecryptString("sa=+2025+", "E");
    }

    public string GenerateIdentificationID(string identificationId, string identificationPassword)
    {
        string uniqueString = _encryption.EncryptDecryptString(identificationPassword, "D");

        if (uniqueString == "sa=+2025+")
        {
            return Convert.ToBase64String(_encryption.EncryptPass(identificationId));
            //return _encryptor.EncryptPassword(identificationId);
        }
        else
        {
            return "Please Enter Valid Indentification ID";
        }
    }

    //public string GenerateIdentificationID(string pIdentificationID, string pIdentificationIDPassword)
    //{
    //    string uniqueString = _encryptor.EncryptDecryptString(pIdentificationID, "D");

    //    if (uniqueString == "ks=+2025+")
    //    {
    //        return _encryptor.EncryptPassword(pIdentificationID);
    //    }
    //    else
    //    {
    //        return "Please Enter Valid Indentification ID";
    //    }
    // }

    public static string GetVolumeSerial(string driveLetter = "C")
    {
        try
        {
            using (var searcher = new ManagementObject($"win32_logicaldisk.deviceid=\"{driveLetter}:\""))
            {
                searcher.Get();
                return searcher["VolumeSerialNumber"]?.ToString() ?? string.Empty;
            }
        }
        catch
        {
            return string.Empty;
        }
    }
}
