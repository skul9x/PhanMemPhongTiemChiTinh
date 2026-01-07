using System;
using System.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x02000503 RID: 1283
	internal abstract class c00057a : c00057e
	{
		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06002EF1 RID: 12017 RVA: 0x0010F378 File Offset: 0x0010D578
		internal override enum000580 p0003e7
		{
			get
			{
				return enum000580.f001a37;
			}
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06002EF2 RID: 12018
		internal abstract c00058a p000238 { get; }

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06002EF3 RID: 12019 RVA: 0x0010F37C File Offset: 0x0010D57C
		// (set) Token: 0x06002EF4 RID: 12020 RVA: 0x0010F384 File Offset: 0x0010D584
		internal int p00028d
		{
			get
			{
				return this.f0013ec;
			}
			set
			{
				this.f0013ec = value;
			}
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06002EF5 RID: 12021 RVA: 0x0010F390 File Offset: 0x0010D590
		internal virtual string p00007c
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06002EF6 RID: 12022 RVA: 0x0010F394 File Offset: 0x0010D594
		internal virtual int p00001b
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x06002EF7 RID: 12023 RVA: 0x0010F398 File Offset: 0x0010D598
		internal override int p000193
		{
			get
			{
				return this.m000c31();
			}
		}

		// Token: 0x06002EF8 RID: 12024 RVA: 0x0010F3A0 File Offset: 0x0010D5A0
		internal int m000c31()
		{
			c0002ca p = this.p0003f8.p000407;
			p.m0008f8(this);
			return p.p00005b;
		}

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x06002EF9 RID: 12025 RVA: 0x0010F3C8 File Offset: 0x0010D5C8
		// (set) Token: 0x06002EFA RID: 12026 RVA: 0x0010F3F8 File Offset: 0x0010D5F8
		internal virtual enum00058b p000409
		{
			get
			{
				if (this.f001f3b == enum00058b.f0000e3)
				{
					this.f001f3b = this.p000238.p000409;
				}
				return this.f001f3b;
			}
			set
			{
				this.f001f3b = value;
			}
		}

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x06002EFB RID: 12027 RVA: 0x0010F404 File Offset: 0x0010D604
		internal virtual enum00058c p00065a
		{
			get
			{
				return enum00058c.f0000e3;
			}
		}

		// Token: 0x06002EFC RID: 12028 RVA: 0x0010F408 File Offset: 0x0010D608
		internal virtual void m0013b9(enum00059e p0)
		{
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x06002EFD RID: 12029 RVA: 0x0010F40C File Offset: 0x0010D60C
		// (set) Token: 0x06002EFE RID: 12030 RVA: 0x0010F410 File Offset: 0x0010D610
		internal virtual c00057a p00065b
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06002EFF RID: 12031 RVA: 0x0010F414 File Offset: 0x0010D614
		// (set) Token: 0x06002F00 RID: 12032 RVA: 0x0010F41C File Offset: 0x0010D61C
		internal virtual c00057a p00065c
		{
			get
			{
				return this.f001f3c;
			}
			set
			{
				this.f001f3c = value;
			}
		}

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x06002F01 RID: 12033 RVA: 0x0010F428 File Offset: 0x0010D628
		// (set) Token: 0x06002F02 RID: 12034 RVA: 0x0010F43C File Offset: 0x0010D63C
		internal virtual StoryType p000403
		{
			get
			{
				throw new InvalidOperationException(string.Intern("This instance cannot have associated inline stories."));
			}
			set
			{
			}
		}

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06002F03 RID: 12035 RVA: 0x0010F440 File Offset: 0x0010D640
		internal bool p00065d
		{
			get
			{
				return null != this.p000212;
			}
		}

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06002F04 RID: 12036 RVA: 0x0010F450 File Offset: 0x0010D650
		internal bool p00065e
		{
			get
			{
				return null != this.p0003f8;
			}
		}

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x06002F05 RID: 12037 RVA: 0x0010F460 File Offset: 0x0010D660
		// (set) Token: 0x06002F06 RID: 12038 RVA: 0x0010F464 File Offset: 0x0010D664
		internal virtual c00058d p00065f
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06002F07 RID: 12039 RVA: 0x0010F468 File Offset: 0x0010D668
		// (set) Token: 0x06002F08 RID: 12040 RVA: 0x0010F46C File Offset: 0x0010D66C
		internal virtual TabLeader p000240
		{
			get
			{
				return TabLeader.None;
			}
			set
			{
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06002F09 RID: 12041 RVA: 0x0010F470 File Offset: 0x0010D670
		// (set) Token: 0x06002F0A RID: 12042 RVA: 0x0010F480 File Offset: 0x0010D680
		internal new c00057a p00020b
		{
			get
			{
				return base.p00020b as c00057a;
			}
			set
			{
				base.p00020b = value;
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06002F0B RID: 12043 RVA: 0x0010F48C File Offset: 0x0010D68C
		// (set) Token: 0x06002F0C RID: 12044 RVA: 0x0010F49C File Offset: 0x0010D69C
		internal new c00057a p0003e8
		{
			get
			{
				return base.p0003e8 as c00057a;
			}
			set
			{
				base.p0003e8 = value;
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06002F0D RID: 12045 RVA: 0x0010F4A8 File Offset: 0x0010D6A8
		// (set) Token: 0x06002F0E RID: 12046 RVA: 0x0010F4B8 File Offset: 0x0010D6B8
		internal c0005a0 p000288
		{
			get
			{
				return this.f001a2f as c0005a0;
			}
			set
			{
				this.f001a2f = value;
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06002F0F RID: 12047 RVA: 0x0010F4C4 File Offset: 0x0010D6C4
		// (set) Token: 0x06002F10 RID: 12048 RVA: 0x0010F4D4 File Offset: 0x0010D6D4
		internal c00059f p000212
		{
			get
			{
				return this.f000a35 as c00059f;
			}
			set
			{
				this.f000a35 = value;
			}
		}

		// Token: 0x06002F11 RID: 12049 RVA: 0x0010F4E0 File Offset: 0x0010D6E0
		internal override void m000071()
		{
			this.m0013ba();
			this.m0013bc();
			this.m000f7a();
			base.m000071();
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06002F12 RID: 12050 RVA: 0x0010F4FC File Offset: 0x0010D6FC
		internal c00057a p000660
		{
			get
			{
				return this.m000f29() as c00057a;
			}
		}

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x06002F13 RID: 12051 RVA: 0x0010F50C File Offset: 0x0010D70C
		internal c00057a p000661
		{
			get
			{
				return this.m000f2a() as c00057a;
			}
		}

		// Token: 0x06002F14 RID: 12052 RVA: 0x0010F51C File Offset: 0x0010D71C
		internal override c00057e m000f29()
		{
			if (this.p0003e8 == null || this.p0003e8.p000288 != this.p000288)
			{
				return null;
			}
			return this.p0003e8;
		}

		// Token: 0x06002F15 RID: 12053 RVA: 0x0010F544 File Offset: 0x0010D744
		internal override c00057e m000f2a()
		{
			if (this.p00020b == null || this.p00020b.p000288 != this.p000288)
			{
				return null;
			}
			return this.p00020b;
		}

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x06002F16 RID: 12054 RVA: 0x0010F56C File Offset: 0x0010D76C
		internal override bool p0003f4
		{
			get
			{
				return null == this.p0003e8;
			}
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06002F17 RID: 12055 RVA: 0x0010F578 File Offset: 0x0010D778
		internal override bool p0003f5
		{
			get
			{
				return null == this.p00020b;
			}
		}

		// Token: 0x06002F18 RID: 12056 RVA: 0x0010F584 File Offset: 0x0010D784
		internal override void m000f36()
		{
			this.p0003f6 = null;
			this.m000f35(c00057e.enum00057f.f001a34);
			if (this.p000288 != null)
			{
				this.p000288.m000f36();
			}
			this.m000f7a();
		}

		// Token: 0x06002F19 RID: 12057 RVA: 0x0010F5B0 File Offset: 0x0010D7B0
		internal void m0013ba()
		{
			if (this.p000409 == enum00058b.f001a6f)
			{
				return;
			}
			if (this.p000288 != null && this.p000288.p00028b && this.p000288.f001a2f.f001a2f.p0003e9 && this.p000288.f001a2f.f001a2f.f001a2f.p00020b != null)
			{
				this.p000288.f001a2f.f001a2f.f001a2f.p00020b.m000f36();
			}
		}

		// Token: 0x06002F1A RID: 12058 RVA: 0x0010F634 File Offset: 0x0010D834
		internal void m0013bb()
		{
			if (this.p000288 != null && (10754 == this.p000238 || this.p000238.p0001f0) && this.p000288.p00020b != null)
			{
				this.p000288.p00020b.m000f36();
			}
		}

		// Token: 0x06002F1B RID: 12059 RVA: 0x0010F690 File Offset: 0x0010D890
		internal void m0013bc()
		{
			if (this.p000288 != null && !this.p000288.p0003f7 && this.p000288.p00020b != null && !this.p000288.p00020b.p0003f7)
			{
				this.p000288.p00020b.m000f36();
			}
		}

		// Token: 0x06002F1C RID: 12060 RVA: 0x0010F6E4 File Offset: 0x0010D8E4
		internal void m000f7a()
		{
			if (this.p000212 != null && enum000582.f000f2e == this.p000212.f000a35.p0003fa)
			{
				this.p000212.m000f7a();
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06002F1D RID: 12061 RVA: 0x0010F70C File Offset: 0x0010D90C
		// (set) Token: 0x06002F1E RID: 12062 RVA: 0x0010F714 File Offset: 0x0010D914
		internal virtual c000590 p00022b
		{
			get
			{
				return this.f000f98;
			}
			set
			{
				if (value != this.f000f98)
				{
					this.p000239 = (this.p0000e9 = int.MinValue);
					this.f000f98 = value;
					this.m000f36();
				}
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06002F1F RID: 12063 RVA: 0x0010F74C File Offset: 0x0010D94C
		// (set) Token: 0x06002F20 RID: 12064 RVA: 0x0010F75C File Offset: 0x0010D95C
		internal virtual c00058e p000662
		{
			get
			{
				return (c00058e)this.p000665[0];
			}
			set
			{
				this.p000665[0] = value;
			}
		}

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06002F21 RID: 12065 RVA: 0x0010F768 File Offset: 0x0010D968
		// (set) Token: 0x06002F22 RID: 12066 RVA: 0x0010F790 File Offset: 0x0010D990
		internal virtual c00057b p000180
		{
			get
			{
				c00057b c00057b = this.p000665[1] as c00057b;
				if (c00057b == null)
				{
					c00057b = c00057b.m000f62(null);
				}
				return c00057b;
			}
			set
			{
				this.p000665[1] = value;
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06002F23 RID: 12067 RVA: 0x0010F79C File Offset: 0x0010D99C
		// (set) Token: 0x06002F24 RID: 12068 RVA: 0x0010F7AC File Offset: 0x0010D9AC
		internal virtual c00057c p00017f
		{
			get
			{
				return (c00057c)this.p000665[1];
			}
			set
			{
				this.p000665[1] = value;
			}
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06002F25 RID: 12069 RVA: 0x0010F7B8 File Offset: 0x0010D9B8
		// (set) Token: 0x06002F26 RID: 12070 RVA: 0x0010F7C8 File Offset: 0x0010D9C8
		internal virtual c000579 p0000ba
		{
			get
			{
				return (c000579)this.p000665[2];
			}
			set
			{
				this.p000665[2] = value;
			}
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06002F27 RID: 12071 RVA: 0x0010F7D4 File Offset: 0x0010D9D4
		// (set) Token: 0x06002F28 RID: 12072 RVA: 0x0010F7E4 File Offset: 0x0010D9E4
		internal virtual c0005aa p000663
		{
			get
			{
				return (c0005aa)this.p000665[1];
			}
			set
			{
				this.p000665[1] = value;
			}
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06002F29 RID: 12073 RVA: 0x0010F7F0 File Offset: 0x0010D9F0
		// (set) Token: 0x06002F2A RID: 12074 RVA: 0x0010F800 File Offset: 0x0010DA00
		internal virtual c00058f p000664
		{
			get
			{
				return (c00058f)this.p000665[2];
			}
			set
			{
				this.p000665[2] = value;
			}
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x06002F2B RID: 12075 RVA: 0x0010F80C File Offset: 0x0010DA0C
		// (set) Token: 0x06002F2C RID: 12076 RVA: 0x0010F81C File Offset: 0x0010DA1C
		internal virtual c000578 p00027b
		{
			get
			{
				return (c000578)this.f001f3a;
			}
			set
			{
				this.f001f3a = value;
				this.m000f36();
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x06002F2D RID: 12077 RVA: 0x0010F82C File Offset: 0x0010DA2C
		// (set) Token: 0x06002F2E RID: 12078 RVA: 0x0010F850 File Offset: 0x0010DA50
		internal c000592[] p000665
		{
			get
			{
				if (this.f001f3a == null)
				{
					this.f001f3a = new c000592[3];
				}
				return (c000592[])this.f001f3a;
			}
			set
			{
				this.f001f3a = value;
			}
		}

		// Token: 0x06002F2F RID: 12079 RVA: 0x0010F85C File Offset: 0x0010DA5C
		internal void m0013bd()
		{
		}

		// Token: 0x06002F30 RID: 12080 RVA: 0x0010F860 File Offset: 0x0010DA60
		internal virtual c00057a m000634(int p0, c0002ca p1)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06002F31 RID: 12081 RVA: 0x0010F868 File Offset: 0x0010DA68
		internal void m0013be(c00057a p0, c0002ca p1)
		{
			c0002ca c0002ca = (this.p000212 == null || p1 != null) ? p1 : this.p0003f8.p000407;
			if (!c0002ca.m0008f8(this))
			{
				throw new InvalidOperationException();
			}
			c0002ca.p00001b -= p0.p00001b;
			c0002ca.Insert(p0, p0.p00001b);
			p0.p00022b = this.p00022b;
			p0.p00065c = this.p00065c;
			p0.p00028d = this.p00028d;
			p0.p0003ed = this.p0003ed;
			p0.p0003ee = this.p0003ee;
			p0.p00023a = this.p00023a;
			p0.p00023b = this.p00023b;
			p0.p0003f8 = this.p0003f8;
			this.p000239 = (this.p0000e9 = int.MinValue);
			this.p0003ed = int.MinValue;
			if (this.p000212 != null)
			{
				bool p0003eb = base.p0003eb;
				p0.p000212 = this.p000212;
				p0.p0003e8 = this;
				p0.p00020b = this.p00020b;
				if (p0.p00020b != null)
				{
					p0.p00020b.p0003e8 = p0;
				}
				this.p00020b = p0;
				if (p0003eb)
				{
					this.p000212.p00041f = p0;
				}
				this.p000288.m000f41(p0);
			}
		}

		// Token: 0x06002F32 RID: 12082 RVA: 0x0010F9A4 File Offset: 0x0010DBA4
		internal override bool m000909()
		{
			return false;
		}

		// Token: 0x06002F33 RID: 12083 RVA: 0x0010F9A8 File Offset: 0x0010DBA8
		internal void m0013bf()
		{
			this.p000239 = (this.p0000e9 = int.MinValue);
			c0002ca p = this.p0003f8.p000407;
			p.m0008f8(this.p0003e8);
			p.Remove();
			p.m0008f5();
			p.p00001b += this.p0003e8.p00001b;
			this.p00023b = this.p0003e8.p00023b;
			if (this.p0003e8.p0003ea)
			{
				this.p0003e8.p000288.p0003fc = this;
			}
			if (this.p0003e8.p0003ec)
			{
				this.p0003e8.p000212.p000420 = this;
			}
			this.p0003e8.p000288 = null;
			this.p0003e8.p000212 = null;
			this.p0003e8 = this.p0003e8.p0003e8;
			this.p0003e8.p00020b = this;
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06002F34 RID: 12084 RVA: 0x0010FA8C File Offset: 0x0010DC8C
		internal override int p0003ee
		{
			get
			{
				if (-2147483648 == base.p0003ee)
				{
					base.p0003ee = this.p000288.p00023e - this.p000288.p000428;
				}
				return base.p0003ee;
			}
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x06002F35 RID: 12085 RVA: 0x0010FAC0 File Offset: 0x0010DCC0
		// (set) Token: 0x06002F36 RID: 12086 RVA: 0x0010FAF4 File Offset: 0x0010DCF4
		internal override int p0000e9
		{
			get
			{
				if (-2147483648 == base.p0000e9)
				{
					base.p0000e9 = this.p000239 + this.m0013c1(true) + this.m0013c1(false);
				}
				return base.p0000e9;
			}
			set
			{
				base.p0000e9 = value;
			}
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06002F37 RID: 12087 RVA: 0x0010FB00 File Offset: 0x0010DD00
		// (set) Token: 0x06002F38 RID: 12088 RVA: 0x0010FB28 File Offset: 0x0010DD28
		internal override int p0000b3
		{
			get
			{
				if (-2147483648 == base.p0000b3)
				{
					base.p0000b3 = this.p000288.p000308;
				}
				return base.p0000b3;
			}
			set
			{
				base.p0000b3 = value;
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06002F39 RID: 12089 RVA: 0x0010FB34 File Offset: 0x0010DD34
		internal virtual int p000666
		{
			get
			{
				return this.p0003ed + this.m0013c1(true);
			}
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06002F3A RID: 12090 RVA: 0x0010FB44 File Offset: 0x0010DD44
		internal virtual int p000667
		{
			get
			{
				return this.p000288.p00023e - this.p00022b.p000690.f0007c4.f001a7c - this.p00022b.p000690.f0007c4.p000417 + this.p00022b.p000692;
			}
		}

		// Token: 0x06002F3B RID: 12091 RVA: 0x0010FB94 File Offset: 0x0010DD94
		internal virtual int m000f63(int p0)
		{
			return this.p000239 + this.m0013c0(p0);
		}

		// Token: 0x06002F3C RID: 12092 RVA: 0x0010FBA4 File Offset: 0x0010DDA4
		internal virtual int m000fed(int p0)
		{
			return 0;
		}

		// Token: 0x06002F3D RID: 12093 RVA: 0x0010FBA8 File Offset: 0x0010DDA8
		internal int m0013c0(int p0)
		{
			int num = 0;
			if (p0 == 0)
			{
				num += this.m0013c1(true);
			}
			if (p0 >= this.p00001b - 1)
			{
				num += this.m0013c1(false);
			}
			return num;
		}

		// Token: 0x06002F3E RID: 12094 RVA: 0x0010FBDC File Offset: 0x0010DDDC
		internal int m0013c1(bool p0)
		{
			if (this.p00023a && p0)
			{
				return this.p00022b.p0005b3.p0000e9;
			}
			if (this.p00023b && !p0)
			{
				return this.p00022b.p0005b3.p0000e9;
			}
			return 0;
		}

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x06002F3F RID: 12095 RVA: 0x0010FC18 File Offset: 0x0010DE18
		internal Rectangle p000668
		{
			get
			{
				return new Rectangle(this.p000666, this.p0003ee + this.p00022b.p0005b3.p0000e9, this.p000239, this.p000288.p000308 - 2 * this.p00022b.p0005b3.p0000e9);
			}
		}

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x06002F40 RID: 12096 RVA: 0x0010FC6C File Offset: 0x0010DE6C
		internal int p00023e
		{
			get
			{
				return this.p000288.p00023e + ((this.p00022b == null) ? 0 : this.p00022b.p000692);
			}
		}

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06002F41 RID: 12097 RVA: 0x0010FC90 File Offset: 0x0010DE90
		internal override int p000308
		{
			get
			{
				return this.p00022b.p000691.p000416;
			}
		}

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06002F42 RID: 12098 RVA: 0x0010FCA4 File Offset: 0x0010DEA4
		// (set) Token: 0x06002F43 RID: 12099 RVA: 0x0010FCF4 File Offset: 0x0010DEF4
		internal virtual int p000239
		{
			get
			{
				if (-2147483648 == this.f001f39)
				{
					this.f001f39 = c000603.m00109a(this.p00022b.p000690.f0007c4.m000559(this.p00007c).Width);
				}
				return this.f001f39;
			}
			set
			{
				this.f001f39 = value;
			}
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06002F44 RID: 12100 RVA: 0x0010FD00 File Offset: 0x0010DF00
		internal virtual int p000460
		{
			get
			{
				return Math.Max(0, this.p00022b.p000691.f001a7c + this.p00022b.p000691.p000417 + this.p00066b - this.p00022b.p000250);
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x06002F45 RID: 12101 RVA: 0x0010FD3C File Offset: 0x0010DF3C
		internal virtual int p000461
		{
			get
			{
				if (this.p000409 == enum00058b.f001a6f)
				{
					return 0;
				}
				return Math.Max(0, this.p00022b.p000691.f001a7d + this.p00066b + this.p00022b.p000250);
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x06002F46 RID: 12102 RVA: 0x0010FD78 File Offset: 0x0010DF78
		internal int p000669
		{
			get
			{
				return Math.Max(0, this.p00022b.p000691.f001a7c + this.p00022b.p000691.p000417 + this.p00066b);
			}
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06002F47 RID: 12103 RVA: 0x0010FDA8 File Offset: 0x0010DFA8
		internal int p00066a
		{
			get
			{
				if (this.p000409 == enum00058b.f001a6f)
				{
					return 0;
				}
				return Math.Max(0, this.p00022b.p000691.f001a7d + this.p00066b);
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06002F48 RID: 12104 RVA: 0x0010FDD8 File Offset: 0x0010DFD8
		internal int p00066b
		{
			get
			{
				if (!this.p000238.p00040e)
				{
					return 0;
				}
				return this.p00022b.p0005b3.p0000e9;
			}
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06002F49 RID: 12105 RVA: 0x0010FE08 File Offset: 0x0010E008
		// (set) Token: 0x06002F4A RID: 12106 RVA: 0x0010FE10 File Offset: 0x0010E010
		internal bool p00023a
		{
			get
			{
				return this.f001f36;
			}
			set
			{
				this.p0000e9 = int.MinValue;
				this.f001f36 = value;
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06002F4B RID: 12107 RVA: 0x0010FE24 File Offset: 0x0010E024
		// (set) Token: 0x06002F4C RID: 12108 RVA: 0x0010FE2C File Offset: 0x0010E02C
		internal bool p00023b
		{
			get
			{
				return this.f001f37;
			}
			set
			{
				this.p0000e9 = int.MinValue;
				this.f001f37 = value;
			}
		}

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06002F4D RID: 12109 RVA: 0x0010FE40 File Offset: 0x0010E040
		// (set) Token: 0x06002F4E RID: 12110 RVA: 0x0010FE60 File Offset: 0x0010E060
		internal bool p00066c
		{
			get
			{
				return (this.p000288 != null && this.p000288.p00042b) || this.f001f38;
			}
			set
			{
				this.f001f38 = value;
			}
		}

		// Token: 0x06002F4F RID: 12111 RVA: 0x0010FE6C File Offset: 0x0010E06C
		internal virtual void m0013c2(int p0)
		{
		}

		// Token: 0x06002F50 RID: 12112 RVA: 0x0010FE70 File Offset: 0x0010E070
		internal virtual void m0013c3()
		{
			this.p00023a = false;
			this.p00023b = false;
			this.p00066c = false;
		}

		// Token: 0x06002F51 RID: 12113
		internal abstract c00057a m0013c4();

		// Token: 0x06002F52 RID: 12114 RVA: 0x0010FE88 File Offset: 0x0010E088
		internal c00057a m0013c5(c00057a p0)
		{
			p0.p00022b = this.p00022b;
			p0.p000665 = this.p000665;
			p0.p00028d = this.p00028d;
			return p0;
		}

		// Token: 0x04002555 RID: 9557
		private bool f001f36;

		// Token: 0x04002556 RID: 9558
		private bool f001f37;

		// Token: 0x04002557 RID: 9559
		private bool f001f38;

		// Token: 0x04002558 RID: 9560
		protected int f001f39;

		// Token: 0x04002559 RID: 9561
		private c000590 f000f98;

		// Token: 0x0400255A RID: 9562
		private object f001f3a;

		// Token: 0x0400255B RID: 9563
		private enum00058b f001f3b;

		// Token: 0x0400255C RID: 9564
		private c00057a f001f3c;

		// Token: 0x0400255D RID: 9565
		private int f0013ec;
	}
}
