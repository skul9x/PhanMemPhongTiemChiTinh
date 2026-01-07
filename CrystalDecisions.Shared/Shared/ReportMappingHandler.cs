using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration;
using System.Xml;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000180 RID: 384
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ReportMappingHandler : IConfigurationSectionHandler
	{
		// Token: 0x060006C3 RID: 1731 RVA: 0x0001A21C File Offset: 0x0001921C
		public virtual object Create(object parent, object configContext, XmlNode section)
		{
			Hashtable hashtable = new Hashtable();
			foreach (object obj in section.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text = string.Empty;
				string value = string.Empty;
				foreach (object obj2 in xmlNode.Attributes)
				{
					XmlAttribute xmlAttribute = (XmlAttribute)obj2;
					string name = xmlAttribute.Name;
					if (name != null)
					{
						if (!(name == "reportClassName"))
						{
							if (!(name == "reportName"))
							{
								if (name == "path")
								{
									value = xmlAttribute.Value;
								}
							}
							else
							{
								text = xmlAttribute.Value;
							}
						}
						else
						{
							text = xmlAttribute.Value;
						}
					}
				}
				if (text.Length > 0)
				{
					hashtable[text] = value;
				}
			}
			return hashtable;
		}

		// Token: 0x04000F8E RID: 3982
		private const string REPORT_NAME = "reportName";

		// Token: 0x04000F8F RID: 3983
		private const string REPORT_CLASS_NAME = "reportClassName";

		// Token: 0x04000F90 RID: 3984
		private const string PATH = "path";
	}
}
