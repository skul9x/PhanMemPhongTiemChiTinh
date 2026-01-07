using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Xml.XPath;

namespace Leadtools
{
	// Token: 0x020002A7 RID: 679
	internal class LeadtoolsConfigReader
	{
		// Token: 0x06000996 RID: 2454 RVA: 0x000176EC File Offset: 0x00016AEC
		private LeadtoolsConfigReader()
		{
			this.IsChecked = true;
			this.nSetLicenseStatus = 0;
			try
			{
				LeadtoolsConfigReader.License[] array = LeadtoolsConfigReader.a();
				if (array != null)
				{
					this.Licenses = array;
					foreach (LeadtoolsConfigReader.License license in array)
					{
						string developerKey = license.DeveloperKey;
						if (!string.IsNullOrEmpty(developerKey))
						{
							this.nSetLicenseStatus = RasterSupport.IntSetLicense(license.File, developerKey, false);
						}
					}
				}
				else
				{
					this.Licenses = null;
				}
			}
			catch (Exception)
			{
				this.Licenses = null;
			}
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00017214 File Offset: 0x00016614
		public static LeadtoolsConfigReader GetInstance()
		{
			return LeadtoolsConfigReader.NestedConfigReader.Singlton;
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00017790 File Offset: 0x00016B90
		private static LeadtoolsConfigReader.License[] a()
		{
			Uri uri = new Uri(Path.GetDirectoryName(Assembly.GetCallingAssembly().CodeBase));
			string text = LeadtoolsConfigReader.a(uri, null);
			if (text == null)
			{
				text = LeadtoolsConfigReader.a(uri, "App_Data");
			}
			if (text == null)
			{
				text = LeadtoolsConfigReader.a(uri, "App_Code");
			}
			if (text != null)
			{
				List<LeadtoolsConfigReader.License> list = null;
				try
				{
					XPathNavigator xpathNavigator = new XPathDocument(text).CreateNavigator();
					if (xpathNavigator != null)
					{
						XPathNodeIterator xpathNodeIterator = xpathNavigator.Select("configuration/LeadtoolsLicenses/add");
						if (xpathNodeIterator != null)
						{
							while (xpathNodeIterator.MoveNext())
							{
								XPathNavigator xpathNavigator2 = xpathNodeIterator.Current;
								string attribute = xpathNavigator2.GetAttribute("key", xpathNavigator2.NamespaceURI);
								string attribute2 = xpathNavigator2.GetAttribute("value", xpathNavigator2.NamespaceURI);
								if (list == null)
								{
									list = new List<LeadtoolsConfigReader.License>();
								}
								list.Add(new LeadtoolsConfigReader.License
								{
									File = attribute,
									DeveloperKey = attribute2
								});
							}
						}
					}
					if (list != null && list.Count > 0)
					{
						return list.ToArray();
					}
				}
				catch (Exception)
				{
				}
			}
			return null;
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x000178C0 File Offset: 0x00016CC0
		private static string a(Uri A_0, string A_1)
		{
			try
			{
				if (A_0 == null)
				{
					return null;
				}
				string text = A_0.LocalPath;
				if (A_1 != null)
				{
					text = Path.Combine(Path.GetDirectoryName(text), A_1);
				}
				text = Path.Combine(text, "Leadtools.dll.config");
				if (File.Exists(text))
				{
					return text;
				}
			}
			catch (Exception)
			{
			}
			return null;
		}

		// Token: 0x04000AC2 RID: 2754
		public LeadtoolsConfigReader.License[] Licenses;

		// Token: 0x04000AC3 RID: 2755
		public bool IsChecked;

		// Token: 0x04000AC4 RID: 2756
		public int nSetLicenseStatus;

		// Token: 0x020002A8 RID: 680
		private class NestedConfigReader
		{
			// Token: 0x04000AC5 RID: 2757
			internal static readonly LeadtoolsConfigReader Singlton = new LeadtoolsConfigReader();
		}

		// Token: 0x020002A9 RID: 681
		private struct License
		{
			// Token: 0x04000AC6 RID: 2758
			public string DeveloperKey;

			// Token: 0x04000AC7 RID: 2759
			public string File;
		}
	}
}
