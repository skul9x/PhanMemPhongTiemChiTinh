using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000010 RID: 16
	[CLSCompliant(true)]
	[XmlRoot]
	public class DrillDownRequestContext : PageRequestContext
	{
		// Token: 0x06000090 RID: 144 RVA: 0x000050BA File Offset: 0x000040BA
		public DrillDownRequestContext()
		{
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000050D3 File Offset: 0x000040D3
		public DrillDownRequestContext(int x, int y, PageRequestContext pageRequestContext) : base(pageRequestContext)
		{
			this.m_xOffset = x;
			this.m_yOffset = y;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000050FB File Offset: 0x000040FB
		public DrillDownRequestContext(DrillDownRequestContext requestContext) : base(requestContext)
		{
			this.XOffset = requestContext.XOffset;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00005124 File Offset: 0x00004124
		public override object Clone()
		{
			return new DrillDownRequestContext(this);
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000094 RID: 148 RVA: 0x0000513C File Offset: 0x0000413C
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00005154 File Offset: 0x00004154
		[XmlAttribute]
		public int XOffset
		{
			get
			{
				return this.m_xOffset;
			}
			set
			{
				this.m_xOffset = value;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00005160 File Offset: 0x00004160
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00005178 File Offset: 0x00004178
		[XmlAttribute]
		public int YOffset
		{
			get
			{
				return this.m_yOffset;
			}
			set
			{
				this.m_yOffset = value;
			}
		}

		// Token: 0x0400004D RID: 77
		private int m_xOffset = 0;

		// Token: 0x0400004E RID: 78
		private int m_yOffset = 0;
	}
}
