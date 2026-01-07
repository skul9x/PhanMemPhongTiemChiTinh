using System;
using System.Drawing;

namespace Aspose.Words.NS070
{
	// Token: 0x0200058F RID: 1423
	internal class c000607
	{
		// Token: 0x060036CF RID: 14031 RVA: 0x001281A4 File Offset: 0x001263A4
		internal void m0010aa()
		{
			this.f001b34 = enum000609.f0000e3;
			bool flag = false;
			bool flag2;
			if (this.p00021d.m000bcf(this.p00021f, out flag2))
			{
				this.f001b34 |= enum000609.f0007d2;
				this.f001b34 |= enum000609.f000098;
				flag = flag2;
			}
			if (this.p00021f.m000bcf(this.p00021e, out flag2))
			{
				this.f001b34 |= enum000609.f000098;
				this.f001b34 |= enum000609.f0007d3;
				flag = flag2;
			}
			if (this.p00021e.m000bcf(this.p000220, out flag2))
			{
				this.f001b34 |= enum000609.f0007d3;
				this.f001b34 |= enum000609.f0007d4;
				flag = flag2;
			}
			if (this.p000220.m000bcf(this.p00021d, out flag2))
			{
				this.f001b34 |= enum000609.f0007d4;
				this.f001b34 |= enum000609.f0007d2;
				flag = flag2;
			}
			if (this.f001b34 != enum000609.f0000e3)
			{
				this.f001b33 = (flag ? enum000608.f001b36 : enum000608.f001b35);
				return;
			}
			if (this.p00021d.m000bcc(this.p00021e))
			{
				this.f001b33 = enum000608.f001b37;
				return;
			}
			if (this.p00021f.m000bcc(this.p000220))
			{
				this.f001b33 = enum000608.f001b38;
				return;
			}
			this.f001b33 = enum000608.f0000e3;
		}

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x060036D0 RID: 14032 RVA: 0x001282DC File Offset: 0x001264DC
		// (set) Token: 0x060036D1 RID: 14033 RVA: 0x001282E4 File Offset: 0x001264E4
		internal PointF p0004b5
		{
			get
			{
				return this.f001b2e;
			}
			set
			{
				this.f001b2e = value;
			}
		}

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x060036D2 RID: 14034 RVA: 0x001282F0 File Offset: 0x001264F0
		internal bool p0004b6
		{
			get
			{
				return this.f001b2f == null;
			}
		}

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x060036D3 RID: 14035 RVA: 0x001282FC File Offset: 0x001264FC
		internal bool p0004b7
		{
			get
			{
				return this.f001b30 == null;
			}
		}

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x060036D4 RID: 14036 RVA: 0x00128308 File Offset: 0x00126508
		internal bool p0004b8
		{
			get
			{
				return this.f001b31 == null;
			}
		}

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x060036D5 RID: 14037 RVA: 0x00128314 File Offset: 0x00126514
		internal bool p0004b9
		{
			get
			{
				return this.f001b32 == null;
			}
		}

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x060036D6 RID: 14038 RVA: 0x00128320 File Offset: 0x00126520
		// (set) Token: 0x060036D7 RID: 14039 RVA: 0x00128338 File Offset: 0x00126538
		internal Border p00021d
		{
			get
			{
				if (this.p0004b6)
				{
					return Border.f0014c8;
				}
				return this.f000f5b;
			}
			set
			{
				this.f000f5b = value;
			}
		}

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x060036D8 RID: 14040 RVA: 0x00128344 File Offset: 0x00126544
		internal Border p00021e
		{
			get
			{
				if (this.p0004b7)
				{
					return Border.f0014c8;
				}
				return this.f001b30.p00021d;
			}
		}

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x060036D9 RID: 14041 RVA: 0x00128360 File Offset: 0x00126560
		// (set) Token: 0x060036DA RID: 14042 RVA: 0x00128378 File Offset: 0x00126578
		internal Border p00021f
		{
			get
			{
				if (this.p0004b8)
				{
					return Border.f0014c8;
				}
				return this.f000f5d;
			}
			set
			{
				this.f000f5d = value;
			}
		}

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x060036DB RID: 14043 RVA: 0x00128384 File Offset: 0x00126584
		internal Border p000220
		{
			get
			{
				if (this.p0004b9)
				{
					return Border.f0014c8;
				}
				return this.f001b32.p00021f;
			}
		}

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x060036DC RID: 14044 RVA: 0x001283A0 File Offset: 0x001265A0
		// (set) Token: 0x060036DD RID: 14045 RVA: 0x001283A8 File Offset: 0x001265A8
		internal c000607 p0004ba
		{
			get
			{
				return this.f001b2f;
			}
			set
			{
				this.f001b2f = value;
			}
		}

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x060036DE RID: 14046 RVA: 0x001283B4 File Offset: 0x001265B4
		// (set) Token: 0x060036DF RID: 14047 RVA: 0x001283BC File Offset: 0x001265BC
		internal c000607 p0004bb
		{
			get
			{
				return this.f001b30;
			}
			set
			{
				this.f001b30 = value;
			}
		}

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x060036E0 RID: 14048 RVA: 0x001283C8 File Offset: 0x001265C8
		// (set) Token: 0x060036E1 RID: 14049 RVA: 0x001283D0 File Offset: 0x001265D0
		internal c000607 p0004bc
		{
			get
			{
				return this.f001b31;
			}
			set
			{
				this.f001b31 = value;
			}
		}

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x060036E2 RID: 14050 RVA: 0x001283DC File Offset: 0x001265DC
		// (set) Token: 0x060036E3 RID: 14051 RVA: 0x001283E4 File Offset: 0x001265E4
		internal c000607 p0004bd
		{
			get
			{
				return this.f001b32;
			}
			set
			{
				this.f001b32 = value;
			}
		}

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x060036E4 RID: 14052 RVA: 0x001283F0 File Offset: 0x001265F0
		internal bool p0004be
		{
			get
			{
				return this.f001b33 == enum000608.f001b36;
			}
		}

		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x060036E5 RID: 14053 RVA: 0x001283FC File Offset: 0x001265FC
		internal bool p0004bf
		{
			get
			{
				return this.f001b33 == enum000608.f001b37;
			}
		}

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x060036E6 RID: 14054 RVA: 0x00128408 File Offset: 0x00126608
		internal bool p0004c0
		{
			get
			{
				return this.f001b33 == enum000608.f001b38;
			}
		}

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x060036E7 RID: 14055 RVA: 0x00128414 File Offset: 0x00126614
		internal bool p0004c1
		{
			get
			{
				return this.f001b33 == enum000608.f001b35 || this.f001b33 == enum000608.f001b36;
			}
		}

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x060036E8 RID: 14056 RVA: 0x0012842C File Offset: 0x0012662C
		internal int p0004c2
		{
			get
			{
				if (!this.p0004c1)
				{
					return 0;
				}
				int num = 0;
				if (this.p0004c3)
				{
					num++;
				}
				if (this.p0004c4)
				{
					num++;
				}
				if (this.p0004c5)
				{
					num++;
				}
				if (this.p0004c6)
				{
					num++;
				}
				return num;
			}
		}

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x060036E9 RID: 14057 RVA: 0x00128478 File Offset: 0x00126678
		internal bool p0004c3
		{
			get
			{
				return (this.f001b34 & enum000609.f0007d2) != enum000609.f0000e3;
			}
		}

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x060036EA RID: 14058 RVA: 0x00128488 File Offset: 0x00126688
		internal bool p0004c4
		{
			get
			{
				return (this.f001b34 & enum000609.f0007d3) != enum000609.f0000e3;
			}
		}

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x060036EB RID: 14059 RVA: 0x00128498 File Offset: 0x00126698
		internal bool p0004c5
		{
			get
			{
				return (this.f001b34 & enum000609.f000098) != enum000609.f0000e3;
			}
		}

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x060036EC RID: 14060 RVA: 0x001284A8 File Offset: 0x001266A8
		internal bool p0004c6
		{
			get
			{
				return (this.f001b34 & enum000609.f0007d4) != enum000609.f0000e3;
			}
		}

		// Token: 0x040027CA RID: 10186
		private PointF f001b2e;

		// Token: 0x040027CB RID: 10187
		private Border f000f5b;

		// Token: 0x040027CC RID: 10188
		private Border f000f5d;

		// Token: 0x040027CD RID: 10189
		private c000607 f001b2f;

		// Token: 0x040027CE RID: 10190
		private c000607 f001b30;

		// Token: 0x040027CF RID: 10191
		private c000607 f001b31;

		// Token: 0x040027D0 RID: 10192
		private c000607 f001b32;

		// Token: 0x040027D1 RID: 10193
		private enum000608 f001b33;

		// Token: 0x040027D2 RID: 10194
		private enum000609 f001b34;
	}
}
