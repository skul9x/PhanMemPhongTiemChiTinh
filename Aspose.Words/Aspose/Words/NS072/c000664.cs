using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Aspose.Words.NS072
{
	// Token: 0x020005E2 RID: 1506
	internal class c000664 : c00065c
	{
		// Token: 0x06003A20 RID: 14880 RVA: 0x00137454 File Offset: 0x00135654
		public c000664(c000624 context) : base(context)
		{
		}

		// Token: 0x06003A21 RID: 14881 RVA: 0x00137460 File Offset: 0x00135660
		internal override void m001162(c000621 p0)
		{
			base.m001162(p0);
			p0.m00113a("/Type", "/XObject");
			p0.m00113a("/Subtype", "/Form");
			p0.m00113a("/FormType", 1);
			p0.m00113a("/BBox", c000622.m001143(this.f001cb0));
			p0.m00113a("/Matrix", this.f001b75.Elements);
			if (this.f001c15 != null)
			{
				p0.m000006("/Resources");
				p0.m001138();
				this.f001c15.m001162(p0);
				p0.m001139();
			}
		}

		// Token: 0x06003A22 RID: 14882 RVA: 0x001374F8 File Offset: 0x001356F8
		public override void WriteToPdf(c000621 writer)
		{
			base.m000006(this.f001caf);
			base.WriteToPdf(writer);
		}

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06003A23 RID: 14883 RVA: 0x00137510 File Offset: 0x00135710
		// (set) Token: 0x06003A24 RID: 14884 RVA: 0x00137518 File Offset: 0x00135718
		internal RectangleF p000496
		{
			get
			{
				return this.f001cb0;
			}
			set
			{
				this.f001cb0 = value;
			}
		}

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06003A25 RID: 14885 RVA: 0x00137524 File Offset: 0x00135724
		// (set) Token: 0x06003A26 RID: 14886 RVA: 0x0013752C File Offset: 0x0013572C
		internal Matrix p000127
		{
			get
			{
				return this.f001b75;
			}
			set
			{
				this.f001b75 = value;
			}
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06003A27 RID: 14887 RVA: 0x00137538 File Offset: 0x00135738
		// (set) Token: 0x06003A28 RID: 14888 RVA: 0x00137540 File Offset: 0x00135740
		internal string p000526
		{
			get
			{
				return this.f001caf;
			}
			set
			{
				this.f001caf = value;
			}
		}

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06003A29 RID: 14889 RVA: 0x0013754C File Offset: 0x0013574C
		// (set) Token: 0x06003A2A RID: 14890 RVA: 0x00137554 File Offset: 0x00135754
		internal c00062a p0004df
		{
			get
			{
				return this.f001c15;
			}
			set
			{
				this.f001c15 = value;
			}
		}

		// Token: 0x040029A1 RID: 10657
		private c00062a f001c15;

		// Token: 0x040029A2 RID: 10658
		private string f001caf;

		// Token: 0x040029A3 RID: 10659
		private RectangleF f001cb0;

		// Token: 0x040029A4 RID: 10660
		private Matrix f001b75;
	}
}
