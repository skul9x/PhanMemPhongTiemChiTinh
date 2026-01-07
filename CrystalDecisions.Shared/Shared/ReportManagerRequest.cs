using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000EB RID: 235
	[CLSCompliant(true)]
	[XmlRoot]
	public class ReportManagerRequest
	{
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000335 RID: 821 RVA: 0x0000FB80 File Offset: 0x0000EB80
		// (set) Token: 0x06000336 RID: 822 RVA: 0x0000FB98 File Offset: 0x0000EB98
		[XmlAttribute]
		public string ParentUri
		{
			get
			{
				return this.m_sParentUri;
			}
			set
			{
				this.m_sParentUri = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000337 RID: 823 RVA: 0x0000FBA4 File Offset: 0x0000EBA4
		// (set) Token: 0x06000338 RID: 824 RVA: 0x0000FBBC File Offset: 0x0000EBBC
		[XmlElement("ExtraDataItem", typeof(NameValuePair), IsNullable = true)]
		public NameValuePairs ExtraData
		{
			get
			{
				return this.m_ExtraData;
			}
			set
			{
				this.m_ExtraData = value;
			}
		}

		// Token: 0x04000C06 RID: 3078
		private string m_sParentUri = string.Empty;

		// Token: 0x04000C07 RID: 3079
		private NameValuePairs m_ExtraData = new NameValuePairs();
	}
}
