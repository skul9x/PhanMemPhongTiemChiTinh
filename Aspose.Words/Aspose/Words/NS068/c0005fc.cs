using System;
using System.Drawing;

namespace Aspose.Words.NS068
{
	// Token: 0x02000583 RID: 1411
	internal class c0005fc : c0005eb
	{
		// Token: 0x06003613 RID: 13843 RVA: 0x00125E44 File Offset: 0x00124044
		public c0005fc(PointF origin, int level, string title)
		{
			this.f000f67 = origin;
			this.f000af6 = level;
			this.f000f60 = title;
		}

		// Token: 0x06003614 RID: 13844 RVA: 0x00125E64 File Offset: 0x00124064
		public override void Accept(c0005ed visitor)
		{
			visitor.VisitOutlineItem(this);
		}

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x06003615 RID: 13845 RVA: 0x00125E70 File Offset: 0x00124070
		public PointF p0001ed
		{
			get
			{
				return this.f000f67;
			}
		}

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x06003616 RID: 13846 RVA: 0x00125E78 File Offset: 0x00124078
		public int p00022f
		{
			get
			{
				return this.f000af6;
			}
		}

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x06003617 RID: 13847 RVA: 0x00125E80 File Offset: 0x00124080
		public string p000230
		{
			get
			{
				return this.f000f60;
			}
		}

		// Token: 0x04002787 RID: 10119
		private readonly PointF f000f67;

		// Token: 0x04002788 RID: 10120
		private readonly int f000af6;

		// Token: 0x04002789 RID: 10121
		private readonly string f000f60;
	}
}
