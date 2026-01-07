using System;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.NS055
{
	// Token: 0x02000459 RID: 1113
	internal class c0004d2 : c000212
	{
		// Token: 0x060027DC RID: 10204 RVA: 0x000DDC54 File Offset: 0x000DBE54
		static c0004d2()
		{
			c0004d2.f00173f.m000063(21000, false);
			c0004d2.f00173f.m000063(21010, false);
			c0004d2.f00173f.m000063(21020, false);
			c0004d2.f00173f.m000063(21030, 20);
			c0004d2.f00173f.m000063(21040, true);
			c0004d2.f00173f.m000063(21050, 0);
			c0004d2.f00173f.m000063(21060, null);
			c0004d2.f00173f.m000063(21070, 0);
			c0004d2.f00173f.m000063(21080, true);
			c0004d2.f00173f.m000063(21090, "");
			c0004d2.f00173f.m000063(21100, "");
			c0004d2.f00173f.m000063(21110, "");
			c0004d2.f00173f.m000063(21112, false);
			c0004d2.f00173f.m000063(21120, "");
			c0004d2.f00173f.m000063(21130, "");
			c0004d2.f00173f.m000063(21132, false);
			c0004d2.f00173f.m000063(21140, "");
			c0004d2.f00173f.m000063(21150, "");
			c0004d2.f00173f.m000063(21160, 0);
			c0004d2.f00173f.m000063(21170, TextFormFieldType.RegularText);
		}

		// Token: 0x060027DE RID: 10206 RVA: 0x000DDE0C File Offset: 0x000DC00C
		protected override c000212 GetDefaults()
		{
			return c0004d2.f00173f;
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x060027DF RID: 10207 RVA: 0x000DDE14 File Offset: 0x000DC014
		// (set) Token: 0x060027E0 RID: 10208 RVA: 0x000DDE28 File Offset: 0x000DC028
		internal string p0000a1
		{
			get
			{
				return (string)base.m0006a1(21120);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.SetAttr(21120, c0004d2.m000c9e(value, 20));
			}
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x060027E1 RID: 10209 RVA: 0x000DDE48 File Offset: 0x000DC048
		// (set) Token: 0x060027E2 RID: 10210 RVA: 0x000DDE5C File Offset: 0x000DC05C
		internal bool p000365
		{
			get
			{
				return (bool)base.m0006a1(21080);
			}
			set
			{
				this.SetAttr(21080, value);
			}
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x060027E3 RID: 10211 RVA: 0x000DDE70 File Offset: 0x000DC070
		// (set) Token: 0x060027E4 RID: 10212 RVA: 0x000DDE84 File Offset: 0x000DC084
		internal bool p000366
		{
			get
			{
				return (bool)base.m0006a1(21000);
			}
			set
			{
				this.SetAttr(21000, value);
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x060027E5 RID: 10213 RVA: 0x000DDE98 File Offset: 0x000DC098
		// (set) Token: 0x060027E6 RID: 10214 RVA: 0x000DDEAC File Offset: 0x000DC0AC
		internal string p000367
		{
			get
			{
				return (string)base.m0006a1(21090);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.SetAttr(21090, value);
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x060027E7 RID: 10215 RVA: 0x000DDEC8 File Offset: 0x000DC0C8
		// (set) Token: 0x060027E8 RID: 10216 RVA: 0x000DDEDC File Offset: 0x000DC0DC
		internal string p000368
		{
			get
			{
				return (string)base.m0006a1(21100);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.SetAttr(21100, value);
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x060027E9 RID: 10217 RVA: 0x000DDEF8 File Offset: 0x000DC0F8
		// (set) Token: 0x060027EA RID: 10218 RVA: 0x000DDF0C File Offset: 0x000DC10C
		internal bool p000369
		{
			get
			{
				return (bool)base.m0006a1(21112);
			}
			set
			{
				this.SetAttr(21112, value);
			}
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x060027EB RID: 10219 RVA: 0x000DDF20 File Offset: 0x000DC120
		// (set) Token: 0x060027EC RID: 10220 RVA: 0x000DDF34 File Offset: 0x000DC134
		internal string p00036a
		{
			get
			{
				return (string)base.m0006a1(21110);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.SetAttr(21110, c0004d2.m000c9e(value, 255));
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x060027ED RID: 10221 RVA: 0x000DDF58 File Offset: 0x000DC158
		// (set) Token: 0x060027EE RID: 10222 RVA: 0x000DDF6C File Offset: 0x000DC16C
		internal bool p00036b
		{
			get
			{
				return (bool)base.m0006a1(21132);
			}
			set
			{
				this.SetAttr(21132, value);
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x060027EF RID: 10223 RVA: 0x000DDF80 File Offset: 0x000DC180
		// (set) Token: 0x060027F0 RID: 10224 RVA: 0x000DDF94 File Offset: 0x000DC194
		internal string p00036c
		{
			get
			{
				return (string)base.m0006a1(21130);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.SetAttr(21130, c0004d2.m000c9e(value, 138));
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x060027F1 RID: 10225 RVA: 0x000DDFB8 File Offset: 0x000DC1B8
		// (set) Token: 0x060027F2 RID: 10226 RVA: 0x000DDFCC File Offset: 0x000DC1CC
		internal int p00036d
		{
			get
			{
				return (int)base.m0006a1(21160);
			}
			set
			{
				this.SetAttr(21160, value);
			}
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x060027F3 RID: 10227 RVA: 0x000DDFE0 File Offset: 0x000DC1E0
		// (set) Token: 0x060027F4 RID: 10228 RVA: 0x000DDFF4 File Offset: 0x000DC1F4
		internal TextFormFieldType p00036e
		{
			get
			{
				return (TextFormFieldType)base.m0006a1(21170);
			}
			set
			{
				this.SetAttr(21170, value);
			}
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x060027F5 RID: 10229 RVA: 0x000DE008 File Offset: 0x000DC208
		// (set) Token: 0x060027F6 RID: 10230 RVA: 0x000DE01C File Offset: 0x000DC21C
		internal string p00036f
		{
			get
			{
				return (string)base.m0006a1(21140);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.SetAttr(21140, c0004d2.m000c9e(value, 255));
			}
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x060027F7 RID: 10231 RVA: 0x000DE040 File Offset: 0x000DC240
		// (set) Token: 0x060027F8 RID: 10232 RVA: 0x000DE054 File Offset: 0x000DC254
		internal string p000370
		{
			get
			{
				return (string)base.m0006a1(21150);
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.SetAttr(21150, c0004d2.m000c9e(value, 64));
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x060027F9 RID: 10233 RVA: 0x000DE074 File Offset: 0x000DC274
		// (set) Token: 0x060027FA RID: 10234 RVA: 0x000DE088 File Offset: 0x000DC288
		internal bool p000371
		{
			get
			{
				return (bool)base.m0006a1(21040);
			}
			set
			{
				this.SetAttr(21040, value);
			}
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x060027FB RID: 10235 RVA: 0x000DE09C File Offset: 0x000DC29C
		// (set) Token: 0x060027FC RID: 10236 RVA: 0x000DE0B0 File Offset: 0x000DC2B0
		internal int p000372
		{
			get
			{
				return (int)base.m0006a1(21030);
			}
			set
			{
				this.SetAttr(21030, value);
			}
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x060027FD RID: 10237 RVA: 0x000DE0C4 File Offset: 0x000DC2C4
		// (set) Token: 0x060027FE RID: 10238 RVA: 0x000DE0D8 File Offset: 0x000DC2D8
		internal bool p000373
		{
			get
			{
				return (bool)base.m0006a1(21020);
			}
			set
			{
				this.SetAttr(21020, value);
			}
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x060027FF RID: 10239 RVA: 0x000DE0EC File Offset: 0x000DC2EC
		// (set) Token: 0x06002800 RID: 10240 RVA: 0x000DE100 File Offset: 0x000DC300
		internal bool p000374
		{
			get
			{
				return (bool)base.m0006a1(21010);
			}
			set
			{
				this.SetAttr(21010, value);
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06002801 RID: 10241 RVA: 0x000DE114 File Offset: 0x000DC314
		internal bool p000375
		{
			get
			{
				return base.m000066(21010);
			}
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06002802 RID: 10242 RVA: 0x000DE124 File Offset: 0x000DC324
		// (set) Token: 0x06002803 RID: 10243 RVA: 0x000DE138 File Offset: 0x000DC338
		internal int p000376
		{
			get
			{
				return (int)base.m0006a1(21050);
			}
			set
			{
				this.SetAttr(21050, value);
			}
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06002804 RID: 10244 RVA: 0x000DE14C File Offset: 0x000DC34C
		// (set) Token: 0x06002805 RID: 10245 RVA: 0x000DE160 File Offset: 0x000DC360
		internal int p000377
		{
			get
			{
				return (int)base.m0006a1(21070);
			}
			set
			{
				this.SetAttr(21070, value);
			}
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06002806 RID: 10246 RVA: 0x000DE174 File Offset: 0x000DC374
		internal bool p000378
		{
			get
			{
				return base.m000066(21070);
			}
		}

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06002807 RID: 10247 RVA: 0x000DE184 File Offset: 0x000DC384
		internal DropDownItemCollection p000379
		{
			get
			{
				DropDownItemCollection dropDownItemCollection = (DropDownItemCollection)base.m0006a1(21060);
				if (dropDownItemCollection == null)
				{
					dropDownItemCollection = new DropDownItemCollection();
					this.SetAttr(21060, dropDownItemCollection);
				}
				return dropDownItemCollection;
			}
		}

		// Token: 0x06002808 RID: 10248 RVA: 0x000DE1B8 File Offset: 0x000DC3B8
		private static string m000c9e(string p0, int p1)
		{
			if (p0.Length > p1)
			{
				return p0.Substring(0, p1);
			}
			return p0;
		}

		// Token: 0x040020C6 RID: 8390
		private const int f00173a = 20;

		// Token: 0x040020C7 RID: 8391
		private const int f00173b = 255;

		// Token: 0x040020C8 RID: 8392
		private const int f00173c = 64;

		// Token: 0x040020C9 RID: 8393
		private const int f00173d = 138;

		// Token: 0x040020CA RID: 8394
		private const int f00173e = 255;

		// Token: 0x040020CB RID: 8395
		private static readonly c0004d2 f00173f = new c0004d2();
	}
}
