using System;
using System.Text;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.NS055
{
	// Token: 0x0200045C RID: 1116
	internal class c0004d5
	{
		// Token: 0x0600281D RID: 10269 RVA: 0x000DE3E4 File Offset: 0x000DC5E4
		internal c0004d5()
		{
		}

		// Token: 0x0600281E RID: 10270 RVA: 0x000DE418 File Offset: 0x000DC618
		internal c0004d5(string address, string subAddress, string screenTip, string target)
		{
			this.p00037e = address;
			this.p00037f = subAddress;
			this.p000380 = screenTip;
			this.p000138 = target;
		}

		// Token: 0x0600281F RID: 10271 RVA: 0x000DE474 File Offset: 0x000DC674
		internal static c0004d5 m000171(string p0)
		{
			c0004d5 c0004d = new c0004d5();
			c0004d6 c0004d2 = new c0004d6(p0);
			if (!c0004d2.m000ca3())
			{
				return c0004d;
			}
			if (!c0004d2.p000382)
			{
				c0004d.p00037e = c00007f.m00013a(c0004d2.m000ca4());
				c0004d2.m000ca3();
			}
			while (!c0004d2.p000381)
			{
				if (c0004d2.p000382)
				{
					switch (c0004d2.m000ca6())
					{
					case 'l':
						c0004d.p00037f = c00007f.m000138(c0004d2.m000ca5());
						break;
					case 'n':
						c0004d.p000138 = "_blank";
						break;
					case 'o':
						c0004d.p000380 = c00007f.m000138(c0004d2.m000ca5());
						break;
					case 't':
						c0004d.p000138 = c00007f.m000138(c0004d2.m000ca5());
						break;
					}
				}
				if (!c0004d2.p000381)
				{
					c0004d2.m000ca3();
				}
			}
			return c0004d;
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x000DE560 File Offset: 0x000DC760
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(" HYPERLINK ");
			if (c0001c3.m00064e(this.p00037e))
			{
				stringBuilder.AppendFormat("{0} ", c00007f.m00013b(this.p00037e));
			}
			if (c0001c3.m00064e(this.p00037f))
			{
				stringBuilder.AppendFormat("\\l {0} ", c00007f.m000139(this.p00037f));
			}
			if (c0001c3.m00064e(this.p000380))
			{
				stringBuilder.AppendFormat("\\o {0} ", c00007f.m000139(this.p000380));
			}
			if (c0001c3.m00064e(this.p000138))
			{
				stringBuilder.AppendFormat("\\t {0} ", c00007f.m000139(this.p000138));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06002821 RID: 10273 RVA: 0x000DE618 File Offset: 0x000DC818
		// (set) Token: 0x06002822 RID: 10274 RVA: 0x000DE620 File Offset: 0x000DC820
		internal string p00037e
		{
			get
			{
				return this.f001745;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f001745 = value;
			}
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06002823 RID: 10275 RVA: 0x000DE634 File Offset: 0x000DC834
		// (set) Token: 0x06002824 RID: 10276 RVA: 0x000DE63C File Offset: 0x000DC83C
		internal string p00037f
		{
			get
			{
				return this.f001746;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f001746 = value;
			}
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06002825 RID: 10277 RVA: 0x000DE650 File Offset: 0x000DC850
		// (set) Token: 0x06002826 RID: 10278 RVA: 0x000DE658 File Offset: 0x000DC858
		internal string p000380
		{
			get
			{
				return this.f001747;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f001747 = value;
			}
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06002827 RID: 10279 RVA: 0x000DE66C File Offset: 0x000DC86C
		// (set) Token: 0x06002828 RID: 10280 RVA: 0x000DE674 File Offset: 0x000DC874
		internal string p000138
		{
			get
			{
				return this.f00094a;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f00094a = value;
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06002829 RID: 10281 RVA: 0x000DE688 File Offset: 0x000DC888
		internal string p000364
		{
			get
			{
				return c0001c4.m00066b(this.p00037e, this.p00037f);
			}
		}

		// Token: 0x040020D4 RID: 8404
		private string f001745 = string.Empty;

		// Token: 0x040020D5 RID: 8405
		private string f001746 = string.Empty;

		// Token: 0x040020D6 RID: 8406
		private string f001747 = string.Empty;

		// Token: 0x040020D7 RID: 8407
		private string f00094a = string.Empty;
	}
}
