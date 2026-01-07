using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.ServiceProcess;
using System.Xml;
using NLog;
using NLog.Config;
using NLog.Targets;
using SubSonic;
using VNS.Libs;

namespace VMS.FSW
{
	// Token: 0x0200000A RID: 10
	public class FSWService : ServiceBase
	{
		// Token: 0x06000032 RID: 50 RVA: 0x00003744 File Offset: 0x00001944
		public FSWService()
		{
			this.InitializeComponent();
			FSWService.LogConfig();
			FSWService.InitSubSonic(FSWService.GetConnectionString("C:\\VMSConfig\\HISconfig"), "ORM");
			string intervalFile = AppDomain.CurrentDomain.BaseDirectory + "\\timerInterval.txt";
			if (File.Exists(intervalFile))
			{
				this._interval = Convert.ToInt32(File.ReadAllText(intervalFile));
			}
			else
			{
				File.WriteAllText(intervalFile, this._interval.ToString(CultureInfo.InvariantCulture));
			}
			this.HLCFW = new HLCFileWatcherServer();
			this.HLCFW.MyLog.Trace(string.Format("Add SystemFileWatcher for the Folder {0}", Utility.Laygiatrithamsohethong("ASTM_RESULTS_FOLDER", "\\\\192.168.1.254\\Results\\", false)));
			this.HLCFW.AddWatcher(Utility.Laygiatrithamsohethong("ASTM_RESULTS_FOLDER", "\\\\192.168.1.254\\Results\\", false), this._interval);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003840 File Offset: 0x00001A40
		public static void LogConfig()
		{
			try
			{
				LoggingConfiguration config = new LoggingConfiguration();
				FileTarget fileTarget = new FileTarget
				{
					FileName = "${basedir}/AppLogs/${date:format=yy}${date:format=MM}${date:format=dd}/${logger}.log",
					Layout = "${date:format=dd/MM/yyy HH\\:mm\\:ss}|${threadid}|${level}|${logger}|${message}",
					ArchiveAboveSize = 5242880L
				};
				config.AddTarget("file", fileTarget);
				config.LoggingRules.Add(new LoggingRule("*", LogLevel.Trace, fileTarget));
				LogManager.Configuration = config;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x000038D8 File Offset: 0x00001AD8
		private static string GetConnectionString(string configDir)
		{
			string _defaultConnString = "workstation id=192.168.0.168; Data Source=192.168.0.168; Initial catalog=PACS;uid=sa;pwd=123456";
			string result;
			try
			{
				if (configDir.Trim() == "")
				{
					configDir = "C:\\VMSConfig\\HISconfig";
				}
				string filePath = configDir + "\\Servers.xml";
				if (File.Exists(filePath))
				{
					XmlDocument xmLdoc = new XmlDocument();
					xmLdoc.Load(filePath);
					XmlNode xmlNode = xmLdoc.SelectSingleNode("NewDataSet/SQLSERVER/CONNECTSTRING");
					if (xmlNode != null)
					{
						return xmlNode.InnerText;
					}
				}
				result = _defaultConnString;
			}
			catch
			{
				result = _defaultConnString;
			}
			return result;
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003978 File Offset: 0x00001B78
		public static void InitSubSonic(string sqlConnstr, string providerName)
		{
			DataService.Providers = new DataProviderCollection();
			FSWService.CustomSqlProvider myProvider = new FSWService.CustomSqlProvider(sqlConnstr);
			if (DataService.Providers[providerName] == null)
			{
				DataService.Providers.Add(myProvider);
				DataService.Provider = myProvider;
			}
			else
			{
				DataService.Provider.DefaultConnectionString = sqlConnstr;
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000039D4 File Offset: 0x00001BD4
		protected override void OnStart(string[] args)
		{
			try
			{
				this.HLCFW.MyLog.Trace("Start Server..........");
				this.HLCFW.StartServer();
			}
			catch (Exception ex)
			{
				this.HLCFW.MyLog.Trace("OnStart.Exception-->" + ex.Message);
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003A40 File Offset: 0x00001C40
		protected override void OnStop()
		{
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003A44 File Offset: 0x00001C44
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003A7C File Offset: 0x00001C7C
		private void InitializeComponent()
		{
			base.ServiceName = "HRService";
		}

		// Token: 0x04000017 RID: 23
		private HLCFileWatcherServer HLCFW = null;

		// Token: 0x04000018 RID: 24
		private int _interval = 600000;

		// Token: 0x04000019 RID: 25
		private IContainer components = null;

		// Token: 0x0200000B RID: 11
		internal class CustomSqlProvider : SqlDataProvider
		{
			// Token: 0x0600003A RID: 58 RVA: 0x00003A8B File Offset: 0x00001C8B
			public CustomSqlProvider(string connectionString)
			{
				base.DefaultConnectionString = connectionString;
			}

			// Token: 0x17000006 RID: 6
			// (get) Token: 0x0600003B RID: 59 RVA: 0x00003AA0 File Offset: 0x00001CA0
			public override string Name
			{
				get
				{
					return "ORM";
				}
			}
		}
	}
}
