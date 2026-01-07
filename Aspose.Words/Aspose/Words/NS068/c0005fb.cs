using System;
using System.Drawing;

namespace Aspose.Words.NS068
{
	// Token: 0x02000582 RID: 1410
	internal class c0005fb : c0005eb
	{
		// Token: 0x0600360F RID: 13839 RVA: 0x00125E10 File Offset: 0x00124010
		public c0005fb(PointF origin, string name)
		{
			this.f000f67 = origin;
			this.f00055e = name;
		}

		// Token: 0x06003610 RID: 13840 RVA: 0x00125E28 File Offset: 0x00124028
		public override void Accept(c0005ed visitor)
		{
			visitor.VisitBookmark(this);
		}

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x06003611 RID: 13841 RVA: 0x00125E34 File Offset: 0x00124034
		public PointF p0001ed
		{
			get
			{
				return this.f000f67;
			}
		}

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x06003612 RID: 13842 RVA: 0x00125E3C File Offset: 0x0012403C
		public string p0000a1
		{
			get
			{
				return this.f00055e;
			}
		}

		// Token: 0x04002785 RID: 10117
		private readonly PointF f000f67;

		// Token: 0x04002786 RID: 10118
		private readonly string f00055e;
	}
}
