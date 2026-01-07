using System;
using System.Web.Services.Protocols;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x020000F0 RID: 240
	[CLSCompliant(true)]
	public class ReportServiceVersionHeader : SoapHeader
	{
		// Token: 0x0600034F RID: 847 RVA: 0x0000FDB2 File Offset: 0x0000EDB2
		public ReportServiceVersionHeader()
		{
			this.m_OSVersion = new OSVersion();
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000350 RID: 848 RVA: 0x0000FDD4 File Offset: 0x0000EDD4
		// (set) Token: 0x06000351 RID: 849 RVA: 0x0000FDEC File Offset: 0x0000EDEC
		[XmlElement]
		public OSVersion OSVersion
		{
			get
			{
				return this.m_OSVersion;
			}
			set
			{
				this.m_OSVersion = value;
			}
		}

		// Token: 0x04000C12 RID: 3090
		public static int VER_CR9 = 920;

		// Token: 0x04000C13 RID: 3091
		public int version = ReportServiceVersionHeader.VER_CR9;

		// Token: 0x04000C14 RID: 3092
		private OSVersion m_OSVersion;
	}
}
