using System;
using Aspose.Words.Drawing;
using Aspose.Words.Lists;
using Aspose.Words.NS013;

namespace Aspose.Words.NS067
{
	// Token: 0x02000561 RID: 1377
	internal class c0005e3 : c0005d6
	{
		// Token: 0x06003529 RID: 13609 RVA: 0x00123E08 File Offset: 0x00122008
		internal c0005e3(Node node) : base(0)
		{
			this.f001f74 = (Paragraph)node;
		}

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x0600352A RID: 13610 RVA: 0x00123E2C File Offset: 0x0012202C
		internal override enum00058c p00065a
		{
			get
			{
				return enum00058c.f001208;
			}
		}

		// Token: 0x0600352B RID: 13611 RVA: 0x00123E30 File Offset: 0x00122030
		internal override void m0013b9(enum00059e p0)
		{
			if (p0 != enum00059e.f001a37)
			{
				return;
			}
			if (this.f001f6d)
			{
				return;
			}
			if (this.f001f6e == null && this.f001f6f == null)
			{
				if (this.p000694)
				{
					if (this.f001f71 != null)
					{
						this.f001f6e = new c0005ac(this.f001f71);
						c000578 c = new c000578(this.p0003f9.p000252);
						c.p000326 = WrapType.Inline;
						this.f001f6e.p00027b = c000578.m000f62(c);
					}
					else
					{
						this.f001f6e = new c00057d(this.f001f70);
					}
					this.f001f6e.p000409 = enum00058b.f001a6f;
					this.f001f6e.p00022b = this.p00022b;
				}
				if (this.p000695)
				{
					if (this.p000698 == ListTrailingCharacter.Tab)
					{
						this.f001f6f = new c0005e4();
					}
					else if (this.p000698 == ListTrailingCharacter.Space)
					{
						this.f001f6f = new c0005a3(1);
					}
					if (this.f001f6f != null)
					{
						this.f001f6f.p000409 = enum00058b.f001a6f;
						this.f001f6f.p00022b = this.p00022b;
					}
				}
			}
			c00057a c00057a = this.m0013de();
			if (this.p000695 && this.f001f6f.p00065d)
			{
				if (c00057a != this.f001f6f.p0003e8)
				{
					this.m0013df(false);
				}
			}
			else if (this.p000694 && this.f001f6e.p00065d && c00057a != this.f001f6e.p0003e8)
			{
				this.m0013df(false);
			}
			if ((this.p000694 && !this.f001f6e.p00065d) || (this.p000695 && !this.f001f6f.p00065d))
			{
				if (this.f001f6e != null)
				{
					this.f001f6e.p00028d = c00057a.p00028d;
				}
				if (this.f001f6f != null)
				{
					this.f001f6f.p00028d = c00057a.p00028d;
				}
				this.m0013e0(c00057a.p00020b);
			}
			this.f001f6d = true;
		}

		// Token: 0x0600352C RID: 13612 RVA: 0x00124008 File Offset: 0x00122208
		private static bool m0013dd(c00059f p0)
		{
			c00057a c00057a = p0.p00041f;
			while (!c00057a.p000238.p0001f3)
			{
				if (c00057a.p000238 != 0 || c00057a.p0003ec)
				{
					return false;
				}
				c00057a = c00057a.p0003e8;
			}
			return true;
		}

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x0600352D RID: 13613 RVA: 0x00124054 File Offset: 0x00122254
		private bool p000694
		{
			get
			{
				return c0001c3.m00064e(this.f001f70) || null != this.f001f71;
			}
		}

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x0600352E RID: 13614 RVA: 0x00124074 File Offset: 0x00122274
		private bool p000695
		{
			get
			{
				return ListTrailingCharacter.Nothing != this.f001f75;
			}
		}

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x0600352F RID: 13615 RVA: 0x00124084 File Offset: 0x00122284
		// (set) Token: 0x06003530 RID: 13616 RVA: 0x0012408C File Offset: 0x0012228C
		internal string p000696
		{
			get
			{
				return this.f001f70;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				this.f001f70 = value;
				this.m0013df(true);
				this.f001f6d = false;
			}
		}

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x06003531 RID: 13617 RVA: 0x001240B0 File Offset: 0x001222B0
		// (set) Token: 0x06003532 RID: 13618 RVA: 0x001240B8 File Offset: 0x001222B8
		internal Shape p000697
		{
			get
			{
				return this.f001f71;
			}
			set
			{
				this.f001f71 = value;
				this.m0013df(true);
				this.f001f6d = false;
			}
		}

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x06003533 RID: 13619 RVA: 0x001240D0 File Offset: 0x001222D0
		// (set) Token: 0x06003534 RID: 13620 RVA: 0x001240D8 File Offset: 0x001222D8
		internal ListTrailingCharacter p000698
		{
			get
			{
				return this.f001f75;
			}
			set
			{
				this.f001f75 = value;
				this.m0013df(true);
				this.f001f6d = false;
			}
		}

		// Token: 0x06003535 RID: 13621 RVA: 0x001240F0 File Offset: 0x001222F0
		private c00057a m0013de()
		{
			c00057a c00057a = base.p000212.p00041f;
			while (c00057a.p000238 == 21779 || c00057a.p000238 == 21788 || c00057a == this || (this.f001f6e != null && c00057a == this.f001f6e) || (this.f001f6f != null && c00057a == this.f001f6f))
			{
				c00057a = c00057a.p0003e8;
			}
			return c00057a;
		}

		// Token: 0x06003536 RID: 13622 RVA: 0x00124168 File Offset: 0x00122368
		private void m0013df(bool p0)
		{
			if (!base.p00065e)
			{
				return;
			}
			if (this.p000694 && this.f001f6e != null)
			{
				if (this.f001f6e.p00065e)
				{
					this.p0003f9.m000071(this.f001f6e);
				}
				if (p0)
				{
					this.f001f70 = null;
				}
			}
			if (this.p000695 && this.f001f6f != null)
			{
				if (this.f001f6f.p00065e)
				{
					this.p0003f9.m000071(this.f001f6f);
				}
				if (p0)
				{
					this.f001f6f = null;
				}
			}
			this.p0003f9.m000f9e();
		}

		// Token: 0x06003537 RID: 13623 RVA: 0x001241FC File Offset: 0x001223FC
		private void m0013e0(c00057a p0)
		{
			if (!base.p00065e)
			{
				return;
			}
			if (this.p000694 && this.f001f6e != null)
			{
				this.p0003f9.m00006f(this.p0003f8, p0, this.f001f6e);
				p0 = this.f001f6e;
			}
			if (this.p000695 && this.f001f6f != null)
			{
				this.p0003f9.m00006f(this.p0003f8, p0, this.f001f6f);
			}
			this.p0003f9.m000f9e();
		}

		// Token: 0x06003538 RID: 13624 RVA: 0x00124278 File Offset: 0x00122478
		internal override void m000f2f(c000584 p0)
		{
			this.m0013df(true);
			base.m000f2f(p0);
		}

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x06003539 RID: 13625 RVA: 0x00124288 File Offset: 0x00122488
		// (set) Token: 0x0600353A RID: 13626 RVA: 0x00124290 File Offset: 0x00122490
		internal c0005e3 p000699
		{
			get
			{
				return this.f001f72;
			}
			set
			{
				if (this.f001f72 == value)
				{
					return;
				}
				if (value == null)
				{
					if (this.f001f72 != null)
					{
						this.f001f72.f001f73 = this.f001f73;
					}
					if (this.f001f73 != null)
					{
						this.f001f73.f001f72 = this.f001f72;
					}
					this.f001f73 = null;
					this.f001f72 = null;
					this.m0013e1();
					return;
				}
				if (value.f001f73 != null)
				{
					this.f001f73 = value.f001f73;
					this.f001f73.f001f72 = this;
				}
				value.f001f73 = this;
				this.f001f72 = value;
			}
		}

		// Token: 0x0600353B RID: 13627 RVA: 0x00124320 File Offset: 0x00122520
		private void m0013e1()
		{
			if (this.f001f73 == null)
			{
			}
		}

		// Token: 0x0600353C RID: 13628 RVA: 0x0012432C File Offset: 0x0012252C
		internal override c00057a m0013c4()
		{
			return base.m0013c5(new c0005e3(this.f001f74)
			{
				f001f6e = null,
				f001f6f = null,
				f001f6d = false,
				f001f73 = null,
				f001f72 = null,
				f001f70 = this.f001f70,
				f001f71 = this.f001f71,
				f001f75 = this.f001f75
			});
		}

		// Token: 0x0400270A RID: 9994
		private bool f001f6d;

		// Token: 0x0400270B RID: 9995
		private c00057a f001f6e;

		// Token: 0x0400270C RID: 9996
		private c00057a f001f6f;

		// Token: 0x0400270D RID: 9997
		private string f001f70;

		// Token: 0x0400270E RID: 9998
		private Shape f001f71;

		// Token: 0x0400270F RID: 9999
		private c0005e3 f001f72;

		// Token: 0x04002710 RID: 10000
		private c0005e3 f001f73;

		// Token: 0x04002711 RID: 10001
		private readonly Paragraph f001f74;

		// Token: 0x04002712 RID: 10002
		private ListTrailingCharacter f001f75 = ListTrailingCharacter.Nothing;
	}
}
