using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Xml.Linq;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x0200005F RID: 95
	public static class LablinkServiceConfig
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000391 RID: 913 RVA: 0x0001E4CC File Offset: 0x0001C6CC
		// (set) Token: 0x06000392 RID: 914 RVA: 0x0001E4E2 File Offset: 0x0001C6E2
		public static List<Device> Devices { get; set; }

		// Token: 0x06000393 RID: 915 RVA: 0x0001E720 File Offset: 0x0001C920
		static LablinkServiceConfig()
		{
			if (File.Exists("LablinkServiceConfiguration.xml"))
			{
				try
				{
					XElement xelement = XElement.Load("LablinkServiceConfiguration.xml");
					LablinkServiceConfig.Devices = (from d in xelement.Descendants("Device")
					select new Device
					{
						DeviceGuid = new Guid(d.Element("DeviceGuid").Value),
						DeviceType = (ConnectorType)Enum.Parse(typeof(ConnectorType), d.Element("DeviceType").Value, true),
						Status = bool.Parse(d.Element("Status").Value),
						DeviceName = d.Element("DeviceName").Value,
						DeviceAsembly = d.Element("DeviceAsembly").Value,
						DeviceNameSpace = d.Element("DeviceNameSpace").Value,
						Connector = d.Element("Connector").Value,
						BaudRate = int.Parse(d.Element("BaudRate").Value),
						DataBits = int.Parse(d.Element("DataBits").Value),
						StopBits = (StopBits)Enum.Parse(typeof(StopBits), d.Element("StopBits").Value, true),
						Parity = (Parity)Enum.Parse(typeof(Parity), d.Element("Parity").Value, true),
						Handshake = (Handshake)Enum.Parse(typeof(Handshake), d.Element("Handshake").Value, true),
						RtsEnable = bool.Parse(d.Element("RTSEnable").Value),
						DtrEnable = bool.Parse(d.Element("DTREnable").Value),
						TimeInterval = int.Parse(d.Element("TimeInterval").Value)
					}).ToList<Device>();
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0001E7B8 File Offset: 0x0001C9B8
		public static void RefreshConfig()
		{
			LablinkServiceConfig._serviceConfig = new Config("App.Config", "LABLinkService");
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0001E7D0 File Offset: 0x0001C9D0
		public static string GetTestTypeBarcode()
		{
			return LablinkServiceConfig._serviceConfig.Get("UseTestTypeIdToGenerateBarcode").ToString();
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0001E7F8 File Offset: 0x0001C9F8
		public static string GetLogState()
		{
			return LablinkServiceConfig._serviceConfig.Get("LogState").ToString();
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0001E820 File Offset: 0x0001CA20
		public static string GetDateFormat()
		{
			return LablinkServiceConfig._serviceConfig.Get("DateFormat").ToString();
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0001E848 File Offset: 0x0001CA48
		public static string GetPort()
		{
			return LablinkServiceConfig._serviceConfig.Get("Port").ToString();
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0001E870 File Offset: 0x0001CA70
		public static string GetDatabase()
		{
			return LablinkServiceConfig._serviceConfig.Get("Database").ToString();
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0001E898 File Offset: 0x0001CA98
		public static string GetPassword()
		{
			return LablinkServiceConfig._serviceConfig.Get("Password").ToString();
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0001E8C0 File Offset: 0x0001CAC0
		public static string GetUserId()
		{
			return LablinkServiceConfig._serviceConfig.Get("UserId").ToString();
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0001E8E8 File Offset: 0x0001CAE8
		public static string GetServer()
		{
			return LablinkServiceConfig._serviceConfig.Get("Server").ToString();
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0001E910 File Offset: 0x0001CB10
		public static string GetTimerInternal()
		{
			return LablinkServiceConfig._serviceConfig.Get("Timerinterval").ToString();
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0001E938 File Offset: 0x0001CB38
		public static string GetDelayTime()
		{
			return LablinkServiceConfig._serviceConfig.Get("Delaytime").ToString();
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0001E960 File Offset: 0x0001CB60
		public static string GetIpAdress()
		{
			return LablinkServiceConfig._serviceConfig.Get("IpAdress").ToString();
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0001E988 File Offset: 0x0001CB88
		public static string GetPortNumber()
		{
			return LablinkServiceConfig._serviceConfig.Get("PortNumber").ToString();
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0001E9B0 File Offset: 0x0001CBB0
		public static string GetRS232Status()
		{
			return LablinkServiceConfig._serviceConfig.Get("RS232").ToString();
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0001E9D8 File Offset: 0x0001CBD8
		public static string GetTCPIPStatus()
		{
			return LablinkServiceConfig._serviceConfig.Get("TCPIP").ToString();
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0001EA00 File Offset: 0x0001CC00
		public static string GetFileStatus()
		{
			return LablinkServiceConfig._serviceConfig.Get("File").ToString();
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0001EA28 File Offset: 0x0001CC28
		public static string GetUseMultiInsertResultToDB()
		{
			return LablinkServiceConfig._serviceConfig.Get("UseMultiInsertResultToDB").ToString();
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0001EA50 File Offset: 0x0001CC50
		public static string GetAutoGeneratePatientAndTestOrder()
		{
			return LablinkServiceConfig._serviceConfig.Get("AutoGeneratePatientAndTestOrder").ToString();
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0001EA78 File Offset: 0x0001CC78
		public static string GetAutoUpdateOrderStatusAfterSend()
		{
			return LablinkServiceConfig._serviceConfig.Get("AutoUpdateOrderStatusAfterSend").ToString();
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0001EAA0 File Offset: 0x0001CCA0
		public static bool SetTestTypeBarcode(string value)
		{
			return LablinkServiceConfig._serviceConfig.Set("UseTestTypeIdToGenerateBarcode", value);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0001EAC4 File Offset: 0x0001CCC4
		public static bool SetLogState(string value)
		{
			return LablinkServiceConfig._serviceConfig.Set("LogState", value);
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0001EAE8 File Offset: 0x0001CCE8
		public static bool SetDateFormat(string value)
		{
			return LablinkServiceConfig._serviceConfig.Set("DateFormat", value);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0001EB0C File Offset: 0x0001CD0C
		public static bool SetPort(string value)
		{
			return LablinkServiceConfig._serviceConfig.Set("Port", value);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0001EB30 File Offset: 0x0001CD30
		public static bool SetDatabase(string value)
		{
			return LablinkServiceConfig._serviceConfig.Set("Database", value);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0001EB54 File Offset: 0x0001CD54
		public static bool SetServer(string value)
		{
			return LablinkServiceConfig._serviceConfig.Set("Server", value);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0001EB78 File Offset: 0x0001CD78
		public static bool SetPassword(string value)
		{
			return LablinkServiceConfig._serviceConfig.Set("Password", value);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0001EB9C File Offset: 0x0001CD9C
		public static bool SetUserId(string value)
		{
			return LablinkServiceConfig._serviceConfig.Set("UserId", value);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0001EBC0 File Offset: 0x0001CDC0
		public static bool SetTimerInternal(string value)
		{
			return LablinkServiceConfig._serviceConfig.Set("Timerinterval", value);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0001EBE4 File Offset: 0x0001CDE4
		public static bool SetDelayTime(string value)
		{
			return LablinkServiceConfig._serviceConfig.Set("Delaytime", value);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0001EC08 File Offset: 0x0001CE08
		public static bool SetIpAdress(string value)
		{
			return LablinkServiceConfig._serviceConfig.Set("IpAdress", value);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0001EC2C File Offset: 0x0001CE2C
		public static bool SetPortNumber(string value)
		{
			return LablinkServiceConfig._serviceConfig.Set("PortNumber", value);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0001EC50 File Offset: 0x0001CE50
		public static bool SetRS232Status(string value)
		{
			return LablinkServiceConfig._serviceConfig.Set("RS232", value);
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x0001EC74 File Offset: 0x0001CE74
		public static bool SetTCPIPStatus(string value)
		{
			return LablinkServiceConfig._serviceConfig.Set("TCPIP", value);
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x0001EC98 File Offset: 0x0001CE98
		public static bool SetFileStatus(string value)
		{
			return LablinkServiceConfig._serviceConfig.Set("File", value);
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0001ECBC File Offset: 0x0001CEBC
		public static bool SetUseMultiInsertResultToDB(string value)
		{
			return LablinkServiceConfig._serviceConfig.Set("UseMultiInsertResultToDB", value);
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0001ECE0 File Offset: 0x0001CEE0
		public static bool SetAutoUpdateOrderStatusAfterSend(string value)
		{
			return LablinkServiceConfig._serviceConfig.Set("AutoUpdateOrderStatusAfterSend", value);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0001ED02 File Offset: 0x0001CF02
		public static void SaveConfig()
		{
			LablinkServiceConfig._serviceConfig.SaveConfig();
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0001EEE0 File Offset: 0x0001D0E0
		public static bool SaveDeviceConfig()
		{
			bool result;
			try
			{
				XElement xelement = XElement.Load("LablinkServiceConfiguration.xml");
				XElement xelement2 = xelement.Element("Devices");
				xelement2.RemoveAll();
				IEnumerable<XElement> content = from d in LablinkServiceConfig.Devices
				select new XElement("Device", new object[]
				{
					new XElement("DeviceGuid", d.DeviceGuid),
					new XElement("DeviceType", d.DeviceType),
					new XElement("Status", d.Status),
					new XElement("DeviceName", d.DeviceName),
					new XElement("DeviceAsembly", d.DeviceAsembly),
					new XElement("DeviceNameSpace", d.DeviceNameSpace),
					new XElement("Connector", d.Connector),
					new XElement("BaudRate", d.BaudRate),
					new XElement("DataBits", d.DataBits),
					new XElement("StopBits", d.StopBits),
					new XElement("Parity", d.Parity),
					new XElement("Handshake", d.Handshake),
					new XElement("RTSEnable", d.RtsEnable),
					new XElement("DTREnable", d.DtrEnable),
					new XElement("TimeInterval", d.TimeInterval)
				});
				if (xelement2 != null)
				{
					xelement2.Add(content);
				}
				xelement.Save("LablinkServiceConfiguration.xml");
				result = true;
			}
			catch (Exception)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0400022B RID: 555
		private const string StrLabLinkService = "LABLinkService";

		// Token: 0x0400022C RID: 556
		private const string FileName = "App.Config";

		// Token: 0x0400022D RID: 557
		private const string Port = "Port";

		// Token: 0x0400022E RID: 558
		private const string Database = "Database";

		// Token: 0x0400022F RID: 559
		private const string UserId = "UserId";

		// Token: 0x04000230 RID: 560
		private const string Password = "Password";

		// Token: 0x04000231 RID: 561
		private const string Server = "Server";

		// Token: 0x04000232 RID: 562
		private const string Timerinterval = "Timerinterval";

		// Token: 0x04000233 RID: 563
		private const string Delaytime = "Delaytime";

		// Token: 0x04000234 RID: 564
		private const string IpAdress = "IpAdress";

		// Token: 0x04000235 RID: 565
		private const string PortNumber = "PortNumber";

		// Token: 0x04000236 RID: 566
		private const string DateFormat = "DateFormat";

		// Token: 0x04000237 RID: 567
		private const string LogState = "LogState";

		// Token: 0x04000238 RID: 568
		private const string RS232Status = "RS232";

		// Token: 0x04000239 RID: 569
		private const string TCPIPStatus = "TCPIP";

		// Token: 0x0400023A RID: 570
		private const string FileStatus = "File";

		// Token: 0x0400023B RID: 571
		private const string UseTestTypeIdToGenerateBarcode = "UseTestTypeIdToGenerateBarcode";

		// Token: 0x0400023C RID: 572
		private const string UseMultiInsertResultToDB = "UseMultiInsertResultToDB";

		// Token: 0x0400023D RID: 573
		private const string AutoGeneratePatientAndTestOrder = "AutoGeneratePatientAndTestOrder";

		// Token: 0x0400023E RID: 574
		private const string AutoUpdateOrderStatusAfterSend = "AutoUpdateOrderStatusAfterSend";

		// Token: 0x0400023F RID: 575
		private const string LablinkServiceConfigurationFile = "LablinkServiceConfiguration.xml";

		// Token: 0x04000240 RID: 576
		private static Config _serviceConfig = new Config("App.Config", "LABLinkService");
	}
}
