using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000138 RID: 312
	[XmlRoot]
	[CLSCompliant(true)]
	public class DiskFileDestinationOptions : ExportDestinationOptions
	{
		// Token: 0x060003E8 RID: 1000 RVA: 0x000109DC File Offset: 0x0000F9DC
		public DiskFileDestinationOptions()
		{
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x000109F2 File Offset: 0x0000F9F2
		public DiskFileDestinationOptions(DiskFileDestinationOptions destOption)
		{
			this.DiskFileName = destOption.DiskFileName;
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x00010A18 File Offset: 0x0000FA18
		// (set) Token: 0x060003EB RID: 1003 RVA: 0x00010A30 File Offset: 0x0000FA30
		[XmlAttribute]
		public string DiskFileName
		{
			get
			{
				return this.m_DiskFileName;
			}
			set
			{
				this.m_DiskFileName = value;
			}
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00010A3C File Offset: 0x0000FA3C
		public override object Clone()
		{
			return new DiskFileDestinationOptions(this);
		}

		// Token: 0x04000E17 RID: 3607
		private string m_DiskFileName = string.Empty;
	}
}
