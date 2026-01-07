using System;
using Aspose.Words.NS012;

namespace Aspose.Words.NS046
{
	// Token: 0x020003F4 RID: 1012
	internal class c00039c : i00039d
	{
		// Token: 0x06002443 RID: 9283 RVA: 0x000C4530 File Offset: 0x000C2730
		internal c00039c(c000395 context)
		{
			this.f000129 = context;
			this.f001ee8 = c000379.m000a66("\\rtf");
			this.f001ee9 = new c000378(context);
			this.f0013a0 = -1;
		}

		// Token: 0x06002444 RID: 9284 RVA: 0x000C4564 File Offset: 0x000C2764
		internal c00039c(c000395 context, c00039c previousState, c00039e destinationInfo)
		{
			this.f000129 = context;
			this.f001ee7 = previousState;
			this.f0013a0 = previousState.p00060c;
			if (c00039c.m001347(destinationInfo))
			{
				this.f001ee8 = destinationInfo;
				this.f001ee9 = this.f001ee7.p00060a.m000a4f(this.f001ee8);
				return;
			}
			this.f001ee8 = this.f001ee7.p000276;
			this.f001ee9 = this.f001ee7.p00060a;
		}

		// Token: 0x06002445 RID: 9285 RVA: 0x000C45E0 File Offset: 0x000C27E0
		private static bool m001347(c00039e p0)
		{
			if (p0 == null)
			{
				return false;
			}
			switch (p0.p00000a)
			{
			case enum00039f.f001434:
			case enum00039f.f001435:
				return false;
			default:
				return true;
			}
		}

		// Token: 0x06002446 RID: 9286 RVA: 0x000C4610 File Offset: 0x000C2810
		internal void m001348()
		{
			this.f0013a0 = this.f000129.p000017.p000290;
			this.p00017e.p0000a1 = this.f000129.m001340(this.f0013a0);
		}

		// Token: 0x06002447 RID: 9287 RVA: 0x000C4644 File Offset: 0x000C2844
		internal c0001fe m001349()
		{
			c0001fe c0001fe = (c0001fe)this.p00017e.Clone();
			Style style = this.p00001f.Styles.m000c6f(this.p00017e.p0002ee, 10);
			c0001fe.m0006f0(style.p00017e, 50);
			return c0001fe;
		}

		// Token: 0x06002448 RID: 9288 RVA: 0x000C4690 File Offset: 0x000C2890
		internal c0001fe m00134a()
		{
			c0001fe c0001fe = (c0001fe)this.p00017e.Clone();
			Style style = this.p00001f.Styles.m000c6f(this.p00017e.p0002ee, 10);
			c0001fe.m0006f0(style.p00017e, 50);
			Style style2 = this.p00001f.Styles.m000c6f(this.p00017d.p0002ee, 0);
			c0001fe.m0006f0(style2.p00017e, 50);
			return c0001fe;
		}

		// Token: 0x06002449 RID: 9289 RVA: 0x000C4708 File Offset: 0x000C2908
		internal c00028a m00134b()
		{
			Style style = this.p00001f.Styles.m000c6f(this.p00017d.p0002ee, 0);
			c00028a c00028a = (c00028a)this.p00017d.Clone();
			c00028a.m0006f0(style.p00017d, 1000);
			return c00028a;
		}

		// Token: 0x0600244A RID: 9290 RVA: 0x000C4758 File Offset: 0x000C2958
		internal c0001fe m00134c()
		{
			if (this.f000adb != null)
			{
				return this.f000adb;
			}
			if (this.f001ee7 == null)
			{
				return null;
			}
			return this.f001ee7.m00134c();
		}

		// Token: 0x0600244B RID: 9291 RVA: 0x000C4780 File Offset: 0x000C2980
		internal c00028a m00134d()
		{
			if (this.f000ada != null)
			{
				return this.f000ada;
			}
			if (this.f001ee7 == null)
			{
				return null;
			}
			return this.f001ee7.m00134d();
		}

		// Token: 0x0600244C RID: 9292 RVA: 0x000C47A8 File Offset: 0x000C29A8
		internal c0001e0 m00134e()
		{
			if (this.f0006b1 != null)
			{
				return this.f0006b1;
			}
			if (this.f001ee7 == null)
			{
				return null;
			}
			return this.f001ee7.m00134e();
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x0600244D RID: 9293 RVA: 0x000C47D0 File Offset: 0x000C29D0
		internal c00039e p000276
		{
			get
			{
				return this.f001ee8;
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x0600244E RID: 9294 RVA: 0x000C47D8 File Offset: 0x000C29D8
		internal c00036c p00060a
		{
			get
			{
				return this.f001ee9;
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x0600244F RID: 9295 RVA: 0x000C47E0 File Offset: 0x000C29E0
		public c0001fe p00017e
		{
			get
			{
				if (this.f000adb == null)
				{
					c0001fe c0001fe = this.m00134c();
					if (c0001fe != null)
					{
						this.f000adb = (c0001fe)c0001fe.Clone();
						this.f000adb.m000071(265);
					}
					else
					{
						this.f000adb = new c0001fe();
						this.f000adb.SetAttr(190, 24);
						this.f000adb.SetAttr(350, 24);
					}
				}
				return this.f000adb;
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06002450 RID: 9296 RVA: 0x000C4864 File Offset: 0x000C2A64
		public c00028a p00017d
		{
			get
			{
				if (this.f000ada == null)
				{
					c00028a c00028a = this.m00134d();
					this.f000ada = ((c00028a != null) ? ((c00028a)c00028a.Clone()) : new c00028a());
				}
				return this.f000ada;
			}
		}

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06002451 RID: 9297 RVA: 0x000C48A4 File Offset: 0x000C2AA4
		internal c0001e0 p0000ae
		{
			get
			{
				if (this.f0006b1 == null)
				{
					c0001e0 c0001e = this.m00134e();
					this.f0006b1 = ((c0001e != null) ? ((c0001e0)c0001e.Clone()) : new c0001e0());
				}
				return this.f0006b1;
			}
		}

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06002452 RID: 9298 RVA: 0x000C48E4 File Offset: 0x000C2AE4
		internal bool p00060b
		{
			get
			{
				return this.f001ee7 == null || this.f001ee8 != this.f001ee7.p000276;
			}
		}

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06002453 RID: 9299 RVA: 0x000C4908 File Offset: 0x000C2B08
		// (set) Token: 0x06002454 RID: 9300 RVA: 0x000C4910 File Offset: 0x000C2B10
		internal int p00060c
		{
			get
			{
				return this.f0013a0;
			}
			set
			{
				this.f0013a0 = value;
			}
		}

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06002455 RID: 9301 RVA: 0x000C491C File Offset: 0x000C2B1C
		// (set) Token: 0x06002456 RID: 9302 RVA: 0x000C4924 File Offset: 0x000C2B24
		internal int p00060d
		{
			get
			{
				return this.f001eea;
			}
			set
			{
				this.f001eea = value;
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06002457 RID: 9303 RVA: 0x000C4930 File Offset: 0x000C2B30
		private Document p00001f
		{
			get
			{
				return this.f000129.p00001f;
			}
		}

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06002458 RID: 9304 RVA: 0x000C4940 File Offset: 0x000C2B40
		internal c00039c p00027c
		{
			get
			{
				return this.f001ee7;
			}
		}

		// Token: 0x04001E56 RID: 7766
		private readonly c000395 f000129;

		// Token: 0x04001E57 RID: 7767
		private readonly c00039c f001ee7;

		// Token: 0x04001E58 RID: 7768
		private readonly c00039e f001ee8;

		// Token: 0x04001E59 RID: 7769
		private readonly c00036c f001ee9;

		// Token: 0x04001E5A RID: 7770
		private c0001fe f000adb;

		// Token: 0x04001E5B RID: 7771
		private c00028a f000ada;

		// Token: 0x04001E5C RID: 7772
		private c0001e0 f0006b1;

		// Token: 0x04001E5D RID: 7773
		private int f0013a0;

		// Token: 0x04001E5E RID: 7774
		private int f001eea;
	}
}
