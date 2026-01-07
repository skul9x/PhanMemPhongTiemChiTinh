using System;
using System.Management;
using System.Security.Cryptography;
using System.Text;

namespace Security
{
	// Token: 0x02000008 RID: 8
	public class HardWare
	{
		// Token: 0x06000052 RID: 82 RVA: 0x00006194 File Offset: 0x00004394
		public static string Value(string AppName)
		{
			HardWare.fingerPrint = string.Empty;
			if (string.IsNullOrEmpty(HardWare.fingerPrint))
			{
				string text = HardWare.cpuId();
				string text2 = HardWare.biosId();
				string text3 = HardWare.baseId();
				string s = string.Concat(new string[]
				{
					AppName,
					">>AppName\nCPU >> ",
					text,
					"\nBIOS >> ",
					text2,
					"\nBASE >> ",
					text3
				});
				HardWare.fingerPrint = HardWare.GetHash(s);
			}
			return HardWare.fingerPrint.Replace("-", "");
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00006238 File Offset: 0x00004438
		public static string GetKey(string Value)
		{
			string s = "YOURHARDKEY:" + Value;
			return HardWare.GetHash(s);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x0000625C File Offset: 0x0000445C
		private static string GetHash(string s)
		{
			MD5 md = new MD5CryptoServiceProvider();
			ASCIIEncoding asciiencoding = new ASCIIEncoding();
			byte[] bytes = asciiencoding.GetBytes(s);
			return HardWare.GetHexString(md.ComputeHash(bytes));
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00006290 File Offset: 0x00004490
		private static string GetHexString(byte[] bt)
		{
			string text = string.Empty;
			for (int i = 0; i < bt.Length; i++)
			{
				byte b = bt[i];
				int num = (int)b;
				int num2 = num & 15;
				int num3 = num >> 4 & 15;
				if (num3 > 9)
				{
					text += ((char)(num3 - 10 + 65)).ToString();
				}
				else
				{
					text += num3.ToString();
				}
				if (num2 > 9)
				{
					text += ((char)(num2 - 10 + 65)).ToString();
				}
				else
				{
					text += num2.ToString();
				}
				if (i + 1 != bt.Length && (i + 1) % 2 == 0)
				{
					text += "-";
				}
			}
			return text;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00006374 File Offset: 0x00004574
		private static string identifier(string wmiClass, string wmiProperty, string wmiMustBeTrue)
		{
			string text = "";
			ManagementClass managementClass = new ManagementClass(wmiClass);
			ManagementObjectCollection instances = managementClass.GetInstances();
			foreach (ManagementBaseObject managementBaseObject in instances)
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				if (managementObject[wmiMustBeTrue].ToString() == "True")
				{
					if (text == "")
					{
						try
						{
							text = managementObject[wmiProperty].ToString();
							break;
						}
						catch
						{
						}
					}
				}
			}
			return text;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00006448 File Offset: 0x00004648
		private static string identifier(string wmiClass, string wmiProperty)
		{
			string text = "";
			ManagementClass managementClass = new ManagementClass(wmiClass);
			ManagementObjectCollection instances = managementClass.GetInstances();
			foreach (ManagementBaseObject managementBaseObject in instances)
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				if (text == "")
				{
					try
					{
						text = managementObject[wmiProperty].ToString();
						break;
					}
					catch
					{
					}
				}
			}
			return text;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000064F8 File Offset: 0x000046F8
		private static string cpuId()
		{
			string text = HardWare.identifier("Win32_Processor", "UniqueId");
			if (text == "")
			{
				text = HardWare.identifier("Win32_Processor", "ProcessorId");
				if (text == "")
				{
					text = HardWare.identifier("Win32_Processor", "Name");
					if (text == "")
					{
						text = HardWare.identifier("Win32_Processor", "Manufacturer");
					}
					text += HardWare.identifier("Win32_Processor", "MaxClockSpeed");
				}
			}
			return text;
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000065A0 File Offset: 0x000047A0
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

		// Token: 0x0600005A RID: 90 RVA: 0x0000662C File Offset: 0x0000482C
		private static string diskId()
		{
			return HardWare.identifier("Win32_DiskDrive", "Model") + HardWare.identifier("Win32_DiskDrive", "Manufacturer") + HardWare.identifier("Win32_DiskDrive", "Signature") + HardWare.identifier("Win32_DiskDrive", "TotalHeads");
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00006680 File Offset: 0x00004880
		private static string baseId()
		{
			return HardWare.identifier("Win32_BaseBoard", "Model") + HardWare.identifier("Win32_BaseBoard", "Manufacturer") + HardWare.identifier("Win32_BaseBoard", "Name") + HardWare.identifier("Win32_BaseBoard", "SerialNumber");
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000066D4 File Offset: 0x000048D4
		private static string videoId()
		{
			return HardWare.identifier("Win32_VideoController", "DriverVersion") + HardWare.identifier("Win32_VideoController", "Name");
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0000670C File Offset: 0x0000490C
		private static string macId()
		{
			return HardWare.identifier("Win32_NetworkAdapterConfiguration", "MACAddress", "IPEnabled");
		}

		// Token: 0x04000042 RID: 66
		private static string fingerPrint = string.Empty;
	}
}
