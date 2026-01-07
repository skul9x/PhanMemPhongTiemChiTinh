using System;
using System.Management;

namespace Security
{
	// Token: 0x02000007 RID: 7
	public class HardwareController
	{
		// Token: 0x0600004D RID: 77 RVA: 0x00005F00 File Offset: 0x00004100
		public static string GetCombinedKey()
		{
			return string.Concat(new string[]
			{
				HardwareController.GetCPUId(),
				"-",
				HardwareController.GetMotherBoardID(),
				"-",
				HardwareController.GetHDDSerial()
			});
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00005F48 File Offset: 0x00004148
		public static string GetHDDSerial()
		{
			string result;
			try
			{
				ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMedia");
				foreach (ManagementBaseObject managementBaseObject in managementObjectSearcher.Get())
				{
					ManagementObject managementObject = (ManagementObject)managementBaseObject;
					if (managementObject["SerialNumber"] != null)
					{
						return managementObject["SerialNumber"].ToString().Trim().Replace('-', '#');
					}
				}
				result = "SRLNBR";
			}
			catch
			{
				result = "SRLNBR";
			}
			return result;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00006008 File Offset: 0x00004208
		public static string GetMotherBoardID()
		{
			string result = string.Empty;
			ManagementScope managementScope = new ManagementScope("\\\\" + Environment.MachineName + "\\root\\cimv2");
			managementScope.Connect();
			ManagementObject managementObject = new ManagementObject(managementScope, new ManagementPath("Win32_BaseBoard.Tag=\"Base Board\""), new ObjectGetOptions());
			foreach (PropertyData propertyData in managementObject.Properties)
			{
				if (propertyData.Name == "SerialNumber")
				{
					result = string.Format("{0}", Convert.ToString(propertyData.Value).Trim()).Replace('-', '#');
				}
			}
			return result;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000060F0 File Offset: 0x000042F0
		public static string GetCPUId()
		{
			string result = "";
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("Select * FROM WIN32_Processor");
			ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
			foreach (ManagementBaseObject managementBaseObject in managementObjectCollection)
			{
				ManagementObject managementObject = (ManagementObject)managementBaseObject;
				result = managementObject["ProcessorId"].ToString().Trim().Replace('-', '#');
			}
			return result;
		}
	}
}
