using System;
using System.Collections;

namespace Aspose.Words.NS067
{
	// Token: 0x02000524 RID: 1316
	internal class c0005a4
	{
		// Token: 0x060031F9 RID: 12793 RVA: 0x00117928 File Offset: 0x00115B28
		internal void m00006f(c0005d8 p0, c00057a p1)
		{
			c000588 p2 = this.m000f9c(p0);
			c0005bb c0005bb = this.m000f9d(p2);
			c0005bb.m00006f(p0.f001a3b, p1);
		}

		// Token: 0x060031FA RID: 12794 RVA: 0x00117954 File Offset: 0x00115B54
		internal void m00006f(c000588 p0, c00057a p1, c00057a p2)
		{
			c0005bb c0005bb = this.m000f9d(p0);
			c0005bb.m00006f(p1, p2);
		}

		// Token: 0x060031FB RID: 12795 RVA: 0x00117974 File Offset: 0x00115B74
		private c000588 m000f9c(c0005d8 p0)
		{
			if (StoryType.MainText == p0.f001aeb)
			{
				return this.p000434;
			}
			if (p0.f001aec != null)
			{
				return p0.f001aec.p00065f.get_p000013(p0.f001aeb);
			}
			throw new ArgumentException(string.Intern("Need to specify story master when inserting into story other than main text."), "position");
		}

		// Token: 0x060031FC RID: 12796 RVA: 0x001179CC File Offset: 0x00115BCC
		private c0005bb m000f9d(c000588 p0)
		{
			if (this.f001a96 == null)
			{
				this.f001a96 = new Hashtable();
			}
			c0005bb c0005bb = this.f001a96[p0] as c0005bb;
			if (c0005bb == null)
			{
				this.f001a96.Add(p0, c0005bb = new c0005bb(p0));
			}
			return c0005bb;
		}

		// Token: 0x060031FD RID: 12797 RVA: 0x00117A18 File Offset: 0x00115C18
		internal void m000071(c00057a p0)
		{
			this.m000f9d(p0.p0003f8).m000071(p0);
		}

		// Token: 0x060031FE RID: 12798 RVA: 0x00117A2C File Offset: 0x00115C2C
		internal void m000f9e()
		{
			if (!this.p000433)
			{
				return;
			}
			foreach (object obj in this.f001a96)
			{
				c0005bb c0005bb = ((DictionaryEntry)obj).Value as c0005bb;
				if (c0005bb != null)
				{
					c0005bb.m000f9e();
				}
			}
			this.f001a96 = null;
		}

		// Token: 0x060031FF RID: 12799 RVA: 0x00117AA4 File Offset: 0x00115CA4
		internal bool m000f46()
		{
			if (this.p000433)
			{
				this.m000f9e();
			}
			return this.p000434.m000f46();
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06003200 RID: 12800 RVA: 0x00117AC0 File Offset: 0x00115CC0
		internal bool p000433
		{
			get
			{
				return null != this.f001a96;
			}
		}

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06003201 RID: 12801 RVA: 0x00117AD0 File Offset: 0x00115CD0
		internal c0005a5 p000434
		{
			get
			{
				if (this.f001a97 == null)
				{
					this.f001a97 = new c0005a5(new c0005ab(this));
				}
				return this.f001a97;
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06003202 RID: 12802 RVA: 0x00117AF4 File Offset: 0x00115CF4
		internal int p00001b
		{
			get
			{
				return this.p000434.p000407.p000047;
			}
		}

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06003203 RID: 12803 RVA: 0x00117B08 File Offset: 0x00115D08
		// (set) Token: 0x06003204 RID: 12804 RVA: 0x00117B24 File Offset: 0x00115D24
		internal c000589 p000252
		{
			get
			{
				if (this.f000faa == null)
				{
					this.f000faa = new c000589();
				}
				return this.f000faa;
			}
			set
			{
				this.f000faa = value;
			}
		}

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x06003205 RID: 12805 RVA: 0x00117B30 File Offset: 0x00115D30
		// (set) Token: 0x06003206 RID: 12806 RVA: 0x00117B4C File Offset: 0x00115D4C
		internal c000591 p000253
		{
			get
			{
				if (this.f000fa9 == null)
				{
					this.f000fa9 = new c000591();
				}
				return this.f000fa9;
			}
			set
			{
				this.f000fa9 = value;
			}
		}

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x06003207 RID: 12807 RVA: 0x00117B58 File Offset: 0x00115D58
		internal int p000435
		{
			get
			{
				if (this.f001a97 != null)
				{
					return this.f001a97.f001a98.Count;
				}
				return 0;
			}
		}

		// Token: 0x04002652 RID: 9810
		private Hashtable f001a96;

		// Token: 0x04002653 RID: 9811
		private c0005a5 f001a97;

		// Token: 0x04002654 RID: 9812
		private c000589 f000faa;

		// Token: 0x04002655 RID: 9813
		private c000591 f000fa9;
	}
}
