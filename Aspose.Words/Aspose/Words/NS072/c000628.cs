using System;
using System.Drawing;
using System.IO;
using Aspose.Words.NS073;

namespace Aspose.Words.NS072
{
	// Token: 0x020005AE RID: 1454
	internal abstract class c000628 : c000623
	{
		// Token: 0x06003881 RID: 14465 RVA: 0x00130C30 File Offset: 0x0012EE30
		protected c000628(c000624 context, string familyName, FontStyle requestedStyle) : base(context)
		{
			this.f001bcb = familyName;
			this.f001bcc = requestedStyle;
			this.f001bcd = c000671.m000694(familyName, requestedStyle, false);
			this.BuildBaseFontName();
		}

		// Token: 0x06003882 RID: 14466 RVA: 0x00130C5C File Offset: 0x0012EE5C
		public virtual void SubsetFont(Stream dstStream)
		{
		}

		// Token: 0x06003883 RID: 14467
		internal abstract string m00115a();

		// Token: 0x06003884 RID: 14468 RVA: 0x00130C60 File Offset: 0x0012EE60
		public static c000628 m00115b(c000624 p0, string p1, FontStyle p2, bool p3)
		{
			if (p3)
			{
				return new c00062c(p0, p1, p2);
			}
			return new c00063d(p0, p1, p2);
		}

		// Token: 0x06003885 RID: 14469
		protected abstract void BuildBaseFontName();

		// Token: 0x06003886 RID: 14470 RVA: 0x00130C78 File Offset: 0x0012EE78
		protected int m00115c(int p0)
		{
			return p0 * 1000 / this.f001bcd.p000531;
		}

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x06003887 RID: 14471 RVA: 0x00130C90 File Offset: 0x0012EE90
		public bool p000503
		{
			get
			{
				return (this.f001bcc & FontStyle.Italic) != FontStyle.Regular && (this.f001bcd.p0000ce & FontStyle.Italic) == FontStyle.Regular;
			}
		}

		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x06003888 RID: 14472 RVA: 0x00130CB0 File Offset: 0x0012EEB0
		public bool p000504
		{
			get
			{
				return (this.f001bcc & FontStyle.Bold) != FontStyle.Regular && (this.f001bcd.p0000ce & FontStyle.Bold) == FontStyle.Regular;
			}
		}

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x06003889 RID: 14473 RVA: 0x00130CD0 File Offset: 0x0012EED0
		public string p000505
		{
			get
			{
				return this.f001bce;
			}
		}

		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x0600388A RID: 14474 RVA: 0x00130CD8 File Offset: 0x0012EED8
		public int p000141
		{
			get
			{
				return -this.m00115c(this.f001bcd.p000141);
			}
		}

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x0600388B RID: 14475 RVA: 0x00130CEC File Offset: 0x0012EEEC
		public int p000140
		{
			get
			{
				return this.m00115c(this.f001bcd.p000140);
			}
		}

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x0600388C RID: 14476 RVA: 0x00130D00 File Offset: 0x0012EF00
		public int p000506
		{
			get
			{
				return this.m00115c(this.f001bcd.p000506);
			}
		}

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x0600388D RID: 14477 RVA: 0x00130D14 File Offset: 0x0012EF14
		public int p00010c
		{
			get
			{
				int num = 0;
				num |= 32;
				num |= (((this.f001bcd.p0000ce & FontStyle.Italic) != FontStyle.Regular) ? 64 : 0);
				return num | (((this.f001bcd.p0000ce & FontStyle.Bold) != FontStyle.Regular) ? 262144 : 0);
			}
		}

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x0600388E RID: 14478 RVA: 0x00130D5C File Offset: 0x0012EF5C
		public RectangleF p000507
		{
			get
			{
				return new RectangleF((float)this.m00115c(this.f001bcd.p000538), (float)this.m00115c(this.f001bcd.p000539), (float)this.m00115c(this.f001bcd.p00053a - this.f001bcd.p000538), (float)this.m00115c(this.f001bcd.p00053b - this.f001bcd.p000539));
			}
		}

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x0600388F RID: 14479 RVA: 0x00130DD0 File Offset: 0x0012EFD0
		public float p000508
		{
			get
			{
				return this.f001bcd.p000508;
			}
		}

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x06003890 RID: 14480 RVA: 0x00130DE0 File Offset: 0x0012EFE0
		internal override enum000629 p0004e7
		{
			get
			{
				return enum000629.f0007c4;
			}
		}

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x06003891 RID: 14481
		internal abstract bool p000509 { get; }

		// Token: 0x0400289A RID: 10394
		protected string f001bcb;

		// Token: 0x0400289B RID: 10395
		protected FontStyle f001bcc;

		// Token: 0x0400289C RID: 10396
		protected c00066d f001bcd;

		// Token: 0x0400289D RID: 10397
		protected string f001bce;
	}
}
