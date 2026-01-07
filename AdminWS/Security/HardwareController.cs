using System;
using System.Management;

namespace Security
{
	// Token: 0x02000016 RID: 22
	public class HardwareController
	{
		// Token: 0x0600002B RID: 43 RVA: 0x000028A8 File Offset: 0x00000AA8
		public static string GetCombinedKey()
		{
			return string.Concat(new string[]
			{
				HardwareController.GetCPUId(),
				"-",
				HardwareController.GetMotherBoardId(),
				"-",
				HardwareController.GetHDDSerial()
			});
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000028F0 File Offset: 0x00000AF0
		public static string GetHDDSerial()
		{
			string result;
			try
			{
				ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PhysicalMedia");
				foreach (ManagementBaseObject managementBaseObject in searcher.Get())
				{
					ManagementObject wmi_HD = (ManagementObject)managementBaseObject;
					if (wmi_HD["SerialNumber"] != null)
					{
						return wmi_HD["SerialNumber"].ToString().Trim().Replace('-', '#');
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

		// Token: 0x0600002D RID: 45 RVA: 0x000029B0 File Offset: 0x00000BB0
		public static string GetMotherBoardId()
		{
			string mbInfo = string.Empty;
			ManagementScope scope = new ManagementScope("\\\\" + Environment.MachineName + "\\root\\cimv2");
			scope.Connect();
			ManagementObject wmiClass = new ManagementObject(scope, new ManagementPath("Win32_BaseBoard.Tag=\"Base Board\""), new ObjectGetOptions());
			foreach (PropertyData propData in wmiClass.Properties)
			{
				if (propData.Name == "SerialNumber")
				{
					mbInfo = string.Format("{0}", Convert.ToString(propData.Value).Trim()).Replace('-', '#');
				}
			}
			return mbInfo;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002A98 File Offset: 0x00000C98
		public static string GetCPUId()
		{
			string processorID = "";
			ManagementObjectSearcher searcher = new ManagementObjectSearcher("Select * FROM WIN32_Processor");
			ManagementObjectCollection mObject = searcher.Get();
			foreach (ManagementBaseObject managementBaseObject in mObject)
			{
				ManagementObject obj = (ManagementObject)managementBaseObject;
				processorID = obj["ProcessorId"].ToString().Trim().Replace('-', '#');
			}
			return processorID;
		}
	}
}
