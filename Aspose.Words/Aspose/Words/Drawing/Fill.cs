using System;
using System.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS014;

namespace Aspose.Words.Drawing
{
	// Token: 0x0200002B RID: 43
	public class Fill
	{
		// Token: 0x060002BC RID: 700 RVA: 0x00008010 File Offset: 0x00006210
		internal Fill(i00019a parent)
		{
			this.f000a4c = parent;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00008020 File Offset: 0x00006220
		internal void m000bf9(byte[] p0)
		{
			this.m0006a2(4111, p0);
			this.p0002db = enum0001a9.f0008eb;
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060002BE RID: 702 RVA: 0x00008038 File Offset: 0x00006238
		// (set) Token: 0x060002BF RID: 703 RVA: 0x0000804C File Offset: 0x0000624C
		internal enum0001a9 p0002db
		{
			get
			{
				return (enum0001a9)this.m0006a1(384);
			}
			set
			{
				this.m0006a2(384, value);
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x00008060 File Offset: 0x00006260
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x00008074 File Offset: 0x00006274
		public Color Color
		{
			get
			{
				return (Color)this.m0006a1(385);
			}
			set
			{
				this.m0006a2(385, value);
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x00008088 File Offset: 0x00006288
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x0000809C File Offset: 0x0000629C
		internal Color p0002dc
		{
			get
			{
				return (Color)this.m0006a1(387);
			}
			set
			{
				this.m0006a2(387, value);
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x000080B0 File Offset: 0x000062B0
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x000080C8 File Offset: 0x000062C8
		public double Opacity
		{
			get
			{
				return c00026e.m000811((int)this.m0006a1(386));
			}
			set
			{
				this.m000bfa(value, 386);
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x000080D8 File Offset: 0x000062D8
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x000080F0 File Offset: 0x000062F0
		internal double p0002dd
		{
			get
			{
				return c00026e.m000811((int)this.m0006a1(388));
			}
			set
			{
				this.m000bfa(value, 388);
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00008100 File Offset: 0x00006300
		private void m000bfa(double p0, int p1)
		{
			if (p0 < 0.0 || p0 > 1.0)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			this.m0006a2(p1, c00026e.m000812(p0));
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x00008138 File Offset: 0x00006338
		// (set) Token: 0x060002CA RID: 714 RVA: 0x00008164 File Offset: 0x00006364
		internal double p0002de
		{
			get
			{
				int num = (int)this.m0006a1(396);
				return (double)num / 100.0;
			}
			set
			{
				if (value < -1.0 || value > 1.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				int num = (int)(value * 100.0);
				this.m0006a2(396, num);
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060002CB RID: 715 RVA: 0x000081B4 File Offset: 0x000063B4
		// (set) Token: 0x060002CC RID: 716 RVA: 0x000081CC File Offset: 0x000063CC
		internal double p0002df
		{
			get
			{
				return c00026e.m000811((int)this.m0006a1(397));
			}
			set
			{
				if (value < 0.0 || value > 1.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m0006a2(397, c00026e.m000812(value));
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060002CD RID: 717 RVA: 0x00008208 File Offset: 0x00006408
		// (set) Token: 0x060002CE RID: 718 RVA: 0x00008220 File Offset: 0x00006420
		internal double p0002e0
		{
			get
			{
				return c00026e.m000811((int)this.m0006a1(398));
			}
			set
			{
				if (value < 0.0 || value > 1.0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m0006a2(398, c00026e.m000812(value));
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060002CF RID: 719 RVA: 0x0000825C File Offset: 0x0000645C
		internal c0002a4[] p0002e1
		{
			get
			{
				return (c0002a4[])this.m0006a1(407);
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x00008270 File Offset: 0x00006470
		// (set) Token: 0x060002D1 RID: 721 RVA: 0x00008288 File Offset: 0x00006488
		internal double p0002e2
		{
			get
			{
				return c00026e.m000811((int)this.m0006a1(395));
			}
			set
			{
				this.m0006a2(395, c00026e.m000812(value));
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x000082A0 File Offset: 0x000064A0
		// (set) Token: 0x060002D3 RID: 723 RVA: 0x000082B4 File Offset: 0x000064B4
		public bool On
		{
			get
			{
				return (bool)this.m0006a1(443);
			}
			set
			{
				this.m0006a2(443, value);
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x000082C8 File Offset: 0x000064C8
		public byte[] ImageBytes
		{
			get
			{
				return (byte[])this.m0006a1(4111);
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x000082DC File Offset: 0x000064DC
		private object m0006a1(int p0)
		{
			return this.f000a4c.m000557(p0);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x000082EC File Offset: 0x000064EC
		private void m0006a2(int p0, object p1)
		{
			this.f000a4c.m000558(p0, p1);
		}

		// Token: 0x04000154 RID: 340
		private readonly i00019a f000a4c;
	}
}
