using System;
using System.Drawing;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x0200014A RID: 330
	[CLSCompliant(true)]
	public class SubreportContext
	{
		// Token: 0x06000514 RID: 1300 RVA: 0x00014CA2 File Offset: 0x00013CA2
		public SubreportContext()
		{
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00014CE0 File Offset: 0x00013CE0
		public SubreportContext(SubreportContext subreportContext)
		{
			if (subreportContext != null)
			{
				this.subreportName = subreportContext.SubreportName;
				if (subreportContext.containingGroupInfo != null)
				{
					this.containingGroupInfo = new TotallerNodeID(subreportContext.containingGroupInfo);
				}
				this.pageN = subreportContext.PageNumber;
				this.pos = subreportContext.Position;
				this.rect = new TwipRect(subreportContext.Rect);
				this.index = subreportContext.SubreportIndex;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x00014D94 File Offset: 0x00013D94
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x00014DAC File Offset: 0x00013DAC
		[XmlAttribute]
		public int SubreportIndex
		{
			get
			{
				return this.index;
			}
			set
			{
				this.index = value;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x00014DB8 File Offset: 0x00013DB8
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x00014DD0 File Offset: 0x00013DD0
		[XmlElement(typeof(TotallerNodeID))]
		public TotallerNodeID ContainingGroupInfo
		{
			get
			{
				return this.containingGroupInfo;
			}
			set
			{
				this.containingGroupInfo = value;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x00014DDC File Offset: 0x00013DDC
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x00014DF4 File Offset: 0x00013DF4
		[XmlAttribute]
		public string SubreportName
		{
			get
			{
				return this.subreportName;
			}
			set
			{
				this.subreportName = value;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x00014E00 File Offset: 0x00013E00
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x00014E18 File Offset: 0x00013E18
		[XmlAttribute]
		public int PageNumber
		{
			get
			{
				return this.pageN;
			}
			set
			{
				this.pageN = value;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x00014E24 File Offset: 0x00013E24
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x00014E3C File Offset: 0x00013E3C
		[XmlAttribute]
		public int HashCode
		{
			get
			{
				return this.instanceHashCode;
			}
			set
			{
				this.instanceHashCode = value;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x00014E48 File Offset: 0x00013E48
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x00014E60 File Offset: 0x00013E60
		[XmlElement(typeof(Point))]
		public Point Position
		{
			get
			{
				return this.pos;
			}
			set
			{
				this.pos = value;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x00014E6C File Offset: 0x00013E6C
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x00014E84 File Offset: 0x00013E84
		[XmlElement(typeof(TwipRect))]
		public TwipRect Rect
		{
			get
			{
				return this.rect;
			}
			set
			{
				this.rect = value;
			}
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00014E90 File Offset: 0x00013E90
		public bool MatchSubreport(SubreportContext context)
		{
			return context.SubreportName == this.SubreportName && context.PageNumber == this.PageNumber && ((this.ContainingGroupInfo == null && context.ContainingGroupInfo == null) || (this.ContainingGroupInfo != null && this.ContainingGroupInfo.matchID(context.ContainingGroupInfo))) && context.SubreportIndex == this.SubreportIndex && context.HashCode == this.HashCode;
		}

		// Token: 0x04000E57 RID: 3671
		private string subreportName = null;

		// Token: 0x04000E58 RID: 3672
		private TotallerNodeID containingGroupInfo = null;

		// Token: 0x04000E59 RID: 3673
		private int pageN = 0;

		// Token: 0x04000E5A RID: 3674
		private Point pos = new Point(0, 0);

		// Token: 0x04000E5B RID: 3675
		private TwipRect rect;

		// Token: 0x04000E5C RID: 3676
		private int index = 0;

		// Token: 0x04000E5D RID: 3677
		private int instanceHashCode = 0;
	}
}
