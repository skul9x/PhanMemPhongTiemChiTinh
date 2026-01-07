using System;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.NS027;
using Aspose.Words.NS068;
using Aspose.Words.NS069;
using Aspose.Words.NS070;

namespace Aspose.Words.NS067
{
	// Token: 0x0200052C RID: 1324
	internal class c0005ac : c00057a, IComparable
	{
		// Token: 0x060032AC RID: 12972 RVA: 0x00119A90 File Offset: 0x00117C90
		internal c0005ac(ShapeBase value)
		{
			this.f000ca6 = value;
		}

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x060032AD RID: 12973 RVA: 0x00119AA8 File Offset: 0x00117CA8
		internal c0005ac p000693
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x060032AE RID: 12974 RVA: 0x00119AAC File Offset: 0x00117CAC
		// (set) Token: 0x060032AF RID: 12975 RVA: 0x00119AB4 File Offset: 0x00117CB4
		internal string p000364
		{
			get
			{
				return this.f001f6a;
			}
			set
			{
				this.f001f6a = value;
			}
		}

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x060032B0 RID: 12976 RVA: 0x00119AC0 File Offset: 0x00117CC0
		internal override int p00001b
		{
			get
			{
				if (0 > this.f000087)
				{
					this.f000087 = this.f000ca6.m000c32() - this.f000ca6.m000c31();
				}
				return this.f000087;
			}
		}

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x060032B1 RID: 12977 RVA: 0x00119AF0 File Offset: 0x00117CF0
		internal override int p0000b3
		{
			get
			{
				if (this.p00027b.p000326 == WrapType.Inline)
				{
					return base.p0000b3;
				}
				return this.p000460 + this.p000461;
			}
		}

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x060032B2 RID: 12978 RVA: 0x00119B14 File Offset: 0x00117D14
		internal override int p000308
		{
			get
			{
				return c000603.m00109a((float)this.f000ca6.Height);
			}
		}

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x060032B3 RID: 12979 RVA: 0x00119B28 File Offset: 0x00117D28
		internal override int p000239
		{
			get
			{
				return c000603.m00109a((float)this.f000ca6.Width);
			}
		}

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x060032B4 RID: 12980 RVA: 0x00119B3C File Offset: 0x00117D3C
		internal override int p000667
		{
			get
			{
				return base.p000288.p00023e - this.p000308 + this.p00022b.p000692;
			}
		}

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x060032B5 RID: 12981 RVA: 0x00119B5C File Offset: 0x00117D5C
		internal override int p000460
		{
			get
			{
				return Math.Max(0, this.p000308 + base.p00066b - this.p00022b.p000250);
			}
		}

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x060032B6 RID: 12982 RVA: 0x00119B80 File Offset: 0x00117D80
		internal override int p000461
		{
			get
			{
				return Math.Max(0, base.p00066b + this.p00022b.p000250);
			}
		}

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x060032B7 RID: 12983 RVA: 0x00119B9C File Offset: 0x00117D9C
		internal override StoryType p000403
		{
			get
			{
				return StoryType.Textbox;
			}
		}

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x060032B8 RID: 12984 RVA: 0x00119BA0 File Offset: 0x00117DA0
		internal override c00058a p000238
		{
			get
			{
				return 25604;
			}
		}

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x060032B9 RID: 12985 RVA: 0x00119BAC File Offset: 0x00117DAC
		internal override c00058d p00065f
		{
			get
			{
				if (this.f001a71 == null)
				{
					this.f001a71 = new c00058d(this);
				}
				return this.f001a71;
			}
		}

		// Token: 0x060032BA RID: 12986 RVA: 0x00119BC8 File Offset: 0x00117DC8
		internal override c00057a m0013c4()
		{
			c0005ac c0005ac = new c0005ac(this.f000ca6);
			c0005ac.p00022b = this.p00022b;
			c0005ac.p00027b = this.p00027b;
			c0005ac.p00028d = base.p00028d;
			c0005ac.f001f6a = this.f001f6a;
			c0005ac.f000087 = this.f000087;
			if (this.f001a71 != null)
			{
				c0005ac.f001a71 = this.f001a71.m000f5d(c0005ac);
			}
			return c0005ac;
		}

		// Token: 0x060032BB RID: 12987 RVA: 0x00119C38 File Offset: 0x00117E38
		public int CompareTo(object obj)
		{
			c0005ac c0005ac = obj as c0005ac;
			if (c0005ac != null)
			{
				return this.p00027b.p000659.CompareTo(c0005ac.p00027b.p000659);
			}
			if (this.p00027b.p000659 == 0)
			{
				return 0;
			}
			if (0 >= this.p00027b.p000659)
			{
				return -1;
			}
			return 1;
		}

		// Token: 0x060032BC RID: 12988 RVA: 0x00119C90 File Offset: 0x00117E90
		internal override Point m000f33()
		{
			if (this.p00027b.p000326 == WrapType.Inline)
			{
				return base.m000f33();
			}
			Point empty = Point.Empty;
			int num;
			int num2;
			int num3;
			int num4;
			this.m0013db(out num, out num2, out num3, out num4);
			switch (this.p00027b.p000322)
			{
			case HorizontalAlignment.Left:
			case HorizontalAlignment.Inside:
				empty.X = num;
				goto IL_9F;
			case HorizontalAlignment.Center:
				empty.X = (num + num3 - this.p0000e9) / 2;
				goto IL_9F;
			case HorizontalAlignment.Right:
			case HorizontalAlignment.Outside:
				empty.X = num3 - this.p0000e9;
				goto IL_9F;
			}
			empty.X = num + c000603.m00109a(this.p00027b.p000171);
			IL_9F:
			switch (this.p00027b.p0002ef)
			{
			case VerticalAlignment.Inline:
			case VerticalAlignment.Top:
			case VerticalAlignment.Inside:
				empty.Y = num2;
				return empty;
			case VerticalAlignment.Center:
				empty.Y = (num2 + num4 - this.p0000b3) / 2;
				return empty;
			case VerticalAlignment.Bottom:
			case VerticalAlignment.Outside:
				empty.Y = num4 - this.p0000b3;
				return empty;
			}
			empty.Y = num2 + c000603.m00109a(this.p00027b.p000172);
			return empty;
		}

		// Token: 0x060032BD RID: 12989 RVA: 0x00119DBC File Offset: 0x00117FBC
		internal static void m0013da(c00057a p0, out c0005a0 p1, out c0005a0 p2)
		{
			c0005a0 p3;
			p2 = (p3 = p0.p000288);
			p1 = p3;
			while (p1.p00020b != null)
			{
				if (p1.p00020b.f001a2f != p1.f001a2f)
				{
					break;
				}
				p1 = p1.p00020b;
			}
			while (p2.p0003e8 != null && p2.p0003e8.f001a2f == p2.f001a2f)
			{
				p2 = p2.p0003e8;
			}
		}

		// Token: 0x060032BE RID: 12990 RVA: 0x00119E28 File Offset: 0x00118028
		private void m0013db(out int p0, out int p1, out int p2, out int p3)
		{
			c0005a6 c0005a = base.m000f30();
			c0005aa p00022b = c0005a.p000212.p00022b;
			switch (this.p00027b.p000324)
			{
			case RelativeHorizontalPosition.Margin:
			case RelativeHorizontalPosition.InsideMargin:
			case RelativeHorizontalPosition.OutsideMargin:
			case RelativeHorizontalPosition.LeftMargin:
			case RelativeHorizontalPosition.RightMargin:
				p0 = p00022b.p000446;
				p2 = p00022b.p000444 - p00022b.p000447;
				goto IL_E8;
			case RelativeHorizontalPosition.Page:
				p0 = 0;
				p2 = p00022b.p000444;
				goto IL_E8;
			case RelativeHorizontalPosition.Character:
				p0 = c00057e.m000600(this, Point.Empty, enum000580.f000f30).X;
				p2 = p0;
				goto IL_E8;
			}
			c00057e c00057e;
			if (0 < base.p00028d)
			{
				c00057e = base.m000f32(0, enum000580.f000f2e);
			}
			else if (this.p0003f8.p000406)
			{
				c00057e = base.m000f32(0, enum000580.f000f31);
			}
			else
			{
				c00057e = this.p0003f8.p0003fb;
			}
			p0 = c00057e.m000f33().X;
			p2 = p0 + c00057e.p0000e9;
			IL_E8:
			switch (this.p00027b.p000325)
			{
			case RelativeVerticalPosition.Margin:
			case RelativeVerticalPosition.InsideMargin:
			case RelativeVerticalPosition.OutsideMargin:
			case RelativeVerticalPosition.TopMargin:
			case RelativeVerticalPosition.BottomMargin:
				p1 = c0005a.p000306;
				p3 = c0005a.p000307;
				return;
			case RelativeVerticalPosition.Page:
				p1 = 0;
				p3 = c0005a.p0000b3;
				return;
			case RelativeVerticalPosition.Line:
			{
				c0005a0 c0005a2 = (c0005a0)base.m000f32(0, enum000580.f000f32);
				p1 = c0005a2.m000f33().Y;
				p3 = p1;
				return;
			}
			}
			c0005a0 c0005a3;
			c0005a0 c0005a4;
			c0005ac.m0013da(this, out c0005a3, out c0005a4);
			p1 = c0005a3.m000f33().Y;
			p3 = c0005a4.m000f33().Y + c0005a4.p0000b3;
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x060032BF RID: 12991 RVA: 0x00119FD0 File Offset: 0x001181D0
		// (set) Token: 0x060032C0 RID: 12992 RVA: 0x0011A01C File Offset: 0x0011821C
		internal override c0005eb p0003f6
		{
			get
			{
				if (base.p0003f6 == null)
				{
					c0005f5 p = c0005a8.m000fb5(this);
					c00060a c00060a = c0005a8.m000fb7(this, p);
					c00060d c00060d = new c00060d(c00060a);
					c0002d8 p2 = new c0002d8(this);
					c00060d.m0010d2(p2);
					base.p0003f6 = c00060a.p000288;
				}
				return base.p0003f6;
			}
			set
			{
				if (value == null && this.f001a71 != null)
				{
					c0005b2 c0005b = (c0005b2)this.f001a71.get_p000013(StoryType.Textbox);
					c00057e.m000f3c(c0005b.p0003fb);
				}
			}
		}

		// Token: 0x04002688 RID: 9864
		internal readonly ShapeBase f000ca6;

		// Token: 0x04002689 RID: 9865
		private string f001f6a;

		// Token: 0x0400268A RID: 9866
		private int f000087 = -1;

		// Token: 0x0400268B RID: 9867
		private c00058d f001a71;
	}
}
