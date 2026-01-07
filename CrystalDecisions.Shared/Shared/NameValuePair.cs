using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000DA RID: 218
	[XmlRoot]
	[CLSCompliant(true)]
	public class NameValuePair
	{
		// Token: 0x06000287 RID: 647 RVA: 0x00008681 File Offset: 0x00007681
		public NameValuePair()
		{
		}

		// Token: 0x06000288 RID: 648 RVA: 0x000086A2 File Offset: 0x000076A2
		public NameValuePair(string sName, string sValue)
		{
			this.m_sName = sName;
			this.m_sValue = sValue;
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000289 RID: 649 RVA: 0x000086D4 File Offset: 0x000076D4
		// (set) Token: 0x0600028A RID: 650 RVA: 0x000086EC File Offset: 0x000076EC
		[XmlAttribute]
		public string Name
		{
			get
			{
				return this.m_sName;
			}
			set
			{
				this.m_sName = value;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600028B RID: 651 RVA: 0x000086F8 File Offset: 0x000076F8
		// (set) Token: 0x0600028C RID: 652 RVA: 0x00008710 File Offset: 0x00007710
		[XmlAttribute]
		public string Value
		{
			get
			{
				return this.m_sValue;
			}
			set
			{
				this.m_sValue = value;
			}
		}

		// Token: 0x04000BC1 RID: 3009
		protected string m_sName = string.Empty;

		// Token: 0x04000BC2 RID: 3010
		protected string m_sValue = string.Empty;
	}
}
