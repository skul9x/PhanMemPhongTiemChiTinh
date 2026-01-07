using System;
using System.Collections;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000EE RID: 238
	[XmlRoot]
	public class ReportManagerResponse : ResponseContext
	{
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000348 RID: 840 RVA: 0x0000FD20 File Offset: 0x0000ED20
		// (set) Token: 0x06000349 RID: 841 RVA: 0x0000FD38 File Offset: 0x0000ED38
		[XmlElement("ReportUri", typeof(string))]
		public ArrayList ReportUris
		{
			get
			{
				return this.m_ReportUris;
			}
			set
			{
				this.m_ReportUris = value;
			}
		}

		// Token: 0x04000C10 RID: 3088
		protected ArrayList m_ReportUris = new ArrayList();
	}
}
