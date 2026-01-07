using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000011 RID: 17
	[XmlRoot]
	[CLSCompliant(true)]
	public class ExportRequestContext : ReportPageRequestContext
	{
		// Token: 0x06000098 RID: 152 RVA: 0x00005182 File Offset: 0x00004182
		public ExportRequestContext()
		{
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00005194 File Offset: 0x00004194
		public ExportRequestContext(ExportRequestContext exportRequestContext) : base(exportRequestContext)
		{
			if (exportRequestContext != null)
			{
				this.m_ExportInfo = (ExportOptions)exportRequestContext.ExportInfo.Clone();
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000051D8 File Offset: 0x000041D8
		public override object Clone()
		{
			return new ExportRequestContext(this);
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600009B RID: 155 RVA: 0x000051F0 File Offset: 0x000041F0
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00005208 File Offset: 0x00004208
		[XmlElement(typeof(ExportOptions))]
		public ExportOptions ExportInfo
		{
			get
			{
				return this.m_ExportInfo;
			}
			set
			{
				this.m_ExportInfo = value;
			}
		}

		// Token: 0x0400004F RID: 79
		private ExportOptions m_ExportInfo = null;
	}
}
