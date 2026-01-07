using System;
using System.Drawing;
using Aspose.Words.NS027;
using Aspose.Words.NS068;

namespace Aspose.Words.NS070
{
	// Token: 0x0200058D RID: 1421
	internal class c000604
	{
		// Token: 0x0600369D RID: 13981 RVA: 0x00126B5C File Offset: 0x00124D5C
		internal c000604(enum000605 gridType)
		{
			this.f00192b = gridType;
			this.f001b1f = new c000606();
		}

		// Token: 0x0600369E RID: 13982 RVA: 0x00126B78 File Offset: 0x00124D78
		internal void m0010a8()
		{
			if (this.f001b20 == null)
			{
				return;
			}
			this.f001b20 = this.f001b23;
			this.f001b21 = this.f001b20.p0004bb;
			this.f001b22 = null;
		}

		// Token: 0x0600369F RID: 13983 RVA: 0x00126BA8 File Offset: 0x00124DA8
		internal void m0009e2(RectangleF p0, Border p1, Border p2, Border p3, Border p4)
		{
			if (p3.Shadow)
			{
				p0.Inflate(-p3.p0000e6, -p3.p0000e6);
			}
			if (this.f001b20 == null)
			{
				this.f001b20 = new c000607();
				this.f001b20.p0004b5 = p0.Location;
				this.f001b00 = this.f001b20;
			}
			if (this.f001b21 == null)
			{
				this.f001b21 = new c000607();
				this.f001b21.p0004b5 = new PointF(p0.Right, p0.Top);
				this.f001b21.p00021d = p3;
				this.f001b20.p0004bb = this.f001b21;
				this.f001b21.p0004ba = this.f001b20;
			}
			if (this.f00192b == enum000605.f000f2c && p3.IsVisible)
			{
				this.f001b21.p00021d = p3;
			}
			if (this.f001b22 == null)
			{
				this.f001b22 = new c000607();
				this.f001b22.p0004b5 = new PointF(p0.Left, p0.Bottom);
				this.f001b22.p00021f = p1;
				this.f001b20.p0004bd = this.f001b22;
				this.f001b22.p0004bc = this.f001b20;
				this.f001b23 = this.f001b22;
			}
			else if (!this.f001b22.p00021f.IsVisible)
			{
				this.f001b22.p00021f = p1;
			}
			c000607 c = new c000607();
			c.p0004b5 = new PointF(p0.Right, p0.Bottom);
			c.p00021d = p4;
			c.p00021f = p2;
			this.f001b21.p0004bd = c;
			c.p0004bc = this.f001b21;
			this.f001b22.p0004bb = c;
			c.p0004ba = this.f001b22;
			this.f001b20 = this.f001b21;
			this.f001b21 = this.f001b20.p0004bb;
			this.f001b22 = c;
		}

		// Token: 0x060036A0 RID: 13984 RVA: 0x00126D94 File Offset: 0x00124F94
		internal void m0010a9(c00060a p0)
		{
			if (this.p0004a7)
			{
				this.m0010aa();
				this.m0010ab(p0);
				this.m0010ac(p0);
				this.m0001af();
			}
		}

		// Token: 0x060036A1 RID: 13985 RVA: 0x00126DB8 File Offset: 0x00124FB8
		internal c0005f9 m0010a9()
		{
			c0005f9 c0005f = null;
			if (this.p0004a7)
			{
				c0005f = new c0005f9();
				c00060a p = new c00060a(c0005f, new c0000ba());
				this.m0010aa();
				this.m0010ab(p);
				this.m0010ac(p);
				this.m0001af();
			}
			return c0005f;
		}

		// Token: 0x060036A2 RID: 13986 RVA: 0x00126DFC File Offset: 0x00124FFC
		private void m0010aa()
		{
			if (this.f00192b == enum000605.f000a31)
			{
				float num = 2.1474836E+09f;
				float num2 = -2.1474836E+09f;
				for (c000607 p0004bd = this.f001b00; p0004bd != null; p0004bd = p0004bd.p0004bd)
				{
					num = Math.Min(num, p0004bd.p0004b5.X);
					num2 = Math.Max(num2, p0004bd.p0004bb.p0004b5.X - num);
				}
				for (c000607 p0004bd2 = this.f001b00; p0004bd2 != null; p0004bd2 = p0004bd2.p0004bd)
				{
					p0004bd2.p0004b5 = new PointF(num, p0004bd2.p0004b5.Y);
					p0004bd2.p0004bb.p0004b5 = new PointF(num + num2, p0004bd2.p0004b5.Y);
				}
			}
			for (c000607 p0004bd3 = this.f001b00; p0004bd3 != null; p0004bd3 = p0004bd3.p0004bd)
			{
				for (c000607 c = p0004bd3; c != null; c = c.p0004bb)
				{
					c.m0010aa();
				}
			}
		}

		// Token: 0x060036A3 RID: 13987 RVA: 0x00126EF0 File Offset: 0x001250F0
		private void m0001af()
		{
			this.f001b00 = null;
			this.f001b20 = null;
			this.f001b21 = null;
			this.f001b22 = null;
			this.f001b23 = null;
		}

		// Token: 0x060036A4 RID: 13988 RVA: 0x00126F18 File Offset: 0x00125118
		private void m0010ab(c00060a p0)
		{
			for (c000607 p0004bb = this.f001b00; p0004bb != null; p0004bb = p0004bb.p0004bb)
			{
				c000607 c = p0004bb;
				for (c000607 p0004bd = p0004bb.p0004bd; p0004bd != null; p0004bd = p0004bd.p0004bd)
				{
					if (!c.p000220.IsVisible)
					{
						c = p0004bd;
					}
					else if (!p0004bd.p0004c0)
					{
						this.f001b1f.m000931(c, p0004bd, this.f00192b == enum000605.f000f2c, true, p0);
						c = p0004bd;
					}
				}
			}
		}

		// Token: 0x060036A5 RID: 13989 RVA: 0x00126F80 File Offset: 0x00125180
		private void m0010ac(c00060a p0)
		{
			for (c000607 p0004bd = this.f001b00; p0004bd != null; p0004bd = p0004bd.p0004bd)
			{
				c000607 c = p0004bd;
				for (c000607 p0004bb = p0004bd.p0004bb; p0004bb != null; p0004bb = p0004bb.p0004bb)
				{
					if (!c.p00021e.IsVisible)
					{
						c = p0004bb;
					}
					else if (!p0004bb.p0004bf)
					{
						this.f001b1f.m000931(c, p0004bb, this.f00192b == enum000605.f000f2c, false, p0);
						c = p0004bb;
					}
				}
			}
		}

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x060036A6 RID: 13990 RVA: 0x00126FE8 File Offset: 0x001251E8
		internal c000607 p00048f
		{
			get
			{
				return this.f001b00;
			}
		}

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x060036A7 RID: 13991 RVA: 0x00126FF0 File Offset: 0x001251F0
		internal bool p0004a7
		{
			get
			{
				return this.f001b00 != null;
			}
		}

		// Token: 0x040027B7 RID: 10167
		private readonly enum000605 f00192b;

		// Token: 0x040027B8 RID: 10168
		private readonly c000606 f001b1f;

		// Token: 0x040027B9 RID: 10169
		private c000607 f001b00;

		// Token: 0x040027BA RID: 10170
		private c000607 f001b20;

		// Token: 0x040027BB RID: 10171
		private c000607 f001b21;

		// Token: 0x040027BC RID: 10172
		private c000607 f001b22;

		// Token: 0x040027BD RID: 10173
		private c000607 f001b23;
	}
}
