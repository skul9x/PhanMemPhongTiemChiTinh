using System;
using System.Management;
using System.Security.Cryptography;
using System.Text;

namespace Security
{
	// Token: 0x02000017 RID: 23
	public class HardWare
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00002B3C File Offset: 0x00000D3C
		public static string Value(string AppName)
		{
			HardWare.fingerPrint = string.Empty;
			if (string.IsNullOrEmpty(HardWare.fingerPrint))
			{
				string _cpuIdVal = HardWare.cpuId();
				string _biosIdVal = HardWare.biosId();
				string _baseIdVal = HardWare.baseId();
				string _combineVal = string.Concat(new string[]
				{
					AppName,
					">>AppName\nCPU >> ",
					_cpuIdVal,
					"\nBIOS >> ",
					_biosIdVal,
					"\nBASE >> ",
					_baseIdVal
				});
				HardWare.fingerPrint = HardWare.GetHash(_combineVal);
			}
			return HardWare.fingerPrint.Replace("-", "");
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002BE0 File Offset: 0x00000DE0
		public static string GetKey(string Value)
		{
			string reval = "YOURHARDKEY:" + Value;
			return HardWare.GetHash(reval);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002C04 File Offset: 0x00000E04
		private static string GetHash(string s)
		{
			MD5 sec = new MD5CryptoServiceProvider();
			ASCIIEncoding enc = new ASCIIEncoding();
			byte[] bt = enc.GetBytes(s);
			return HardWare.GetHexString(sec.ComputeHash(bt));
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002C38 File Offset: 0x00000E38
		private static string GetHexString(byte[] bt)
		{
			string s = string.Empty;
			for (int i = 0; i < bt.Length; i++)
			{
				byte b = bt[i];
				int j = (int)b;
				int n = j & 15;
				int n2 = j >> 4 & 15;
				if (n2 > 9)
				{
					s += ((char)(n2 - 10 + 65)).ToString();
				}
				else
				{
					s += n2.ToString();
				}
				if (n > 9)
				{
					s += ((char)(n - 10 + 65)).ToString();
				}
				else
				{
					s += n.ToString();
				}
				if (i + 1 != bt.Length && (i + 1) % 2 == 0)
				{
					s += "-";
				}
			}
			return s;
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002D1C File Offset: 0x00000F1C
		private static string identifier(string wmiClass, string wmiProperty, string wmiMustBeTrue)
		{
			string result = "";
			ManagementClass mc = new ManagementClass(wmiClass);
			ManagementObjectCollection moc = mc.GetInstances();
			foreach (ManagementBaseObject managementBaseObject in moc)
			{
				ManagementObject mo = (ManagementObject)managementBaseObject;
				if (mo[wmiMustBeTrue].ToString() == "True")
				{
					if (result == "")
					{
						try
						{
							result = mo[wmiProperty].ToString();
							break;
						}
						catch
						{
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002DF0 File Offset: 0x00000FF0
		private static string identifier(string wmiClass, string wmiProperty)
		{
			string result = "";
			ManagementClass mc = new ManagementClass(wmiClass);
			ManagementObjectCollection moc = mc.GetInstances();
			foreach (ManagementBaseObject managementBaseObject in moc)
			{
				ManagementObject mo = (ManagementObject)managementBaseObject;
				if (result == "")
				{
					try
					{
						result = mo[wmiProperty].ToString();
						break;
					}
					catch
					{
					}
				}
			}
			return result;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002EA0 File Offset: 0x000010A0
		private static string cpuId()
		{
			string retVal = HardWare.identifier("Win32_Processor", "UniqueId");
			if (retVal == "")
			{
				retVal = HardWare.identifier("Win32_Processor", "ProcessorId");
				if (retVal == "")
				{
					retVal = HardWare.identifier("Win32_Processor", "Name");
					if (retVal == "")
					{
						retVal = HardWare.identifier("Win32_Processor", "Manufacturer");
					}
					retVal += HardWare.identifier("Win32_Processor", "MaxClockSpeed");
				}
			}
			return retVal;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002F48 File Offset: 0x00001148
		private static string biosId()
		{
			return string.Concat(new string[]
			{
				HardWare.identifier("Win32_BIOS", "Manufacturer"),
				HardWare.identifier("Win32_BIOS", "SMBIOSBIOSVersion"),
				HardWare.identifier("Win32_BIOS", "IdentificationCode"),
				HardWare.identifier("Win32_BIOS", "SerialNumber"),
				HardWare.identifier("Win32_BIOS", "ReleaseDate"),
				HardWare.identifier("Win32_BIOS", "Version")
			});
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002FD4 File Offset: 0x000011D4
		private static string diskId()
		{
			return HardWare.identifier("Win32_DiskDrive", "Model") + HardWare.identifier("Win32_DiskDrive", "Manufacturer") + HardWare.identifier("Win32_DiskDrive", "Signature") + HardWare.identifier("Win32_DiskDrive", "TotalHeads");
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003028 File Offset: 0x00001228
		private static string baseId()
		{
			return HardWare.identifier("Win32_BaseBoard", "Model") + HardWare.identifier("Win32_BaseBoard", "Manufacturer") + HardWare.identifier("Win32_BaseBoard", "Name") + HardWare.identifier("Win32_BaseBoard", "SerialNumber");
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000307C File Offset: 0x0000127C
		private static string videoId()
		{
			return HardWare.identifier("Win32_VideoController", "DriverVersion") + HardWare.identifier("Win32_VideoController", "Name");
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000030B4 File Offset: 0x000012B4
		private static string macId()
		{
			return HardWare.identifier("Win32_NetworkAdapterConfiguration", "MACAddress", "IPEnabled");
		}

		// Token: 0x0400005D RID: 93
		private static string fingerPrint = string.Empty;
	}
}
