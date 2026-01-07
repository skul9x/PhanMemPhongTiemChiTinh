using System;
using System.Collections.Specialized;
using System.Configuration;
using System.IO;
using System.Xml.Serialization;
using Microsoft.Win32;

namespace CrystalDecisions.Web.Services
{
	// Token: 0x0200004C RID: 76
	[XmlRoot]
	public class ServerFileConfig
	{
		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x0001D064 File Offset: 0x0001C064
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x0001D07C File Offset: 0x0001C07C
		[XmlElement]
		public string RootDirectory
		{
			get
			{
				return this.m_sRootDirectory;
			}
			set
			{
				this.m_sRootDirectory = value;
			}
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0001D088 File Offset: 0x0001C088
		public static ServerFileConfig ReadServerFileConfig()
		{
			NameValueCollection nameValueCollection = (NameValueCollection)ConfigurationManager.GetSection(ServerFileConfig.CONFIG_NODEPATH);
			ServerFileConfig serverFileConfig = new ServerFileConfig();
			if (nameValueCollection == null)
			{
				serverFileConfig.RootDirectory = ServerFileConfig.GetDefaultReportsDir();
			}
			else
			{
				serverFileConfig.RootDirectory = nameValueCollection[ServerFileConfig.CONFIG_ROOT_DIR];
			}
			return serverFileConfig;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0001D0E0 File Offset: 0x0001C0E0
		protected static string GetDefaultReportsDir()
		{
			string crystalReportsDir = ServerFileConfig.GetCrystalReportsDir();
			string text = Path.Combine(crystalReportsDir, ServerFileConfig.SAMPLES_SUBDIR);
			string text2;
			try
			{
				string[] directories = Directory.GetDirectories(text);
				foreach (string path in directories)
				{
					text2 = Path.Combine(text, path);
					text2 = Path.Combine(text2, ServerFileConfig.REPORTS_SUBDIR);
					if (Directory.Exists(text2))
					{
						return text2;
					}
				}
			}
			catch
			{
			}
			text2 = Path.Combine(text, "En");
			return Path.Combine(text2, ServerFileConfig.REPORTS_SUBDIR);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0001D194 File Offset: 0x0001C194
		protected static string GetCrystalReportsDir()
		{
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\VisualStudio\\9.0\\setup\\VS");
			string text = string.Empty;
			if (registryKey != null)
			{
				try
				{
					text = (string)registryKey.GetValue("ProductDir");
					text = Path.Combine(text, ServerFileConfig.CRYSTAL_REPORTS_SUBDIR);
				}
				catch
				{
					throw;
				}
			}
			return text;
		}

		// Token: 0x040002A1 RID: 673
		protected string m_sRootDirectory = string.Empty;

		// Token: 0x040002A2 RID: 674
		protected static readonly string CONFIG_NODEPATH = "crystalDecisions/serverFileReportManager";

		// Token: 0x040002A3 RID: 675
		protected static readonly string CONFIG_ROOT_DIR = "rootDirectory";

		// Token: 0x040002A4 RID: 676
		protected static readonly string CRYSTAL_REPORTS_SUBDIR = "Crystal Reports";

		// Token: 0x040002A5 RID: 677
		protected static readonly string SAMPLES_SUBDIR = "Samples";

		// Token: 0x040002A6 RID: 678
		protected static readonly string REPORTS_SUBDIR = "Reports";
	}
}
