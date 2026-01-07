using System;
using System.Globalization;
using Aspose.Words.NS013;
using Aspose.Words.NS014;

namespace Aspose.Words.NS023
{
	// Token: 0x020002A9 RID: 681
	internal class c000181
	{
		// Token: 0x06001758 RID: 5976 RVA: 0x00066260 File Offset: 0x00064460
		internal c000181(string value)
		{
			this.f00075a = value;
			if (value != string.Empty)
			{
				int num = value.Length - 1;
				while (num >= 0 && (value[num] < '0' || value[num] > '9'))
				{
					num--;
				}
				string s = value.Substring(0, num + 1);
				this.f00075d = double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out this.f00075b);
				this.f00075c = value.Substring(num + 1, value.Length - num - 1);
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06001759 RID: 5977 RVA: 0x000662FC File Offset: 0x000644FC
		internal bool p000102
		{
			get
			{
				return this.f00075d && this.p000108;
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x0600175A RID: 5978 RVA: 0x00066310 File Offset: 0x00064510
		internal bool p000103
		{
			get
			{
				return this.f00075d && (this.f00075c == "fd" || this.p000108);
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x0600175B RID: 5979 RVA: 0x00066338 File Offset: 0x00064538
		internal bool p000104
		{
			get
			{
				return this.f00075d && (this.f00075c == "in" || this.f00075c == "pt" || this.f00075c == "mm" || this.p000108 || this.p000107);
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x0600175C RID: 5980 RVA: 0x00066398 File Offset: 0x00064598
		internal bool p000105
		{
			get
			{
				return this.f00075d && (this.f00075c == "f" || this.p000108);
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x0600175D RID: 5981 RVA: 0x000663C0 File Offset: 0x000645C0
		internal bool p000106
		{
			get
			{
				return this.f00075d && (this.f00075c == "%" || this.p000107);
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x0600175E RID: 5982 RVA: 0x000663E8 File Offset: 0x000645E8
		private bool p000107
		{
			get
			{
				return this.f00075b == 0.0 && this.p000108;
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x0600175F RID: 5983 RVA: 0x00066404 File Offset: 0x00064604
		private bool p000108
		{
			get
			{
				return this.f00075c == string.Empty;
			}
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x00066418 File Offset: 0x00064618
		internal int m0004e5()
		{
			return c0001c3.m00065f(this.m0004e6() * 12700.0);
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x00066430 File Offset: 0x00064630
		internal double m0004e6()
		{
			string a;
			if ((a = this.f00075c) != null)
			{
				if (a == "")
				{
					return this.f00075b;
				}
				if (a == "pt")
				{
					return this.f00075b;
				}
				if (a == "in")
				{
					return c00026e.m0007fb(this.f00075b);
				}
				if (a == "mm")
				{
					return c00026e.m0007fd(this.f00075b);
				}
			}
			return 0.0;
		}

		// Token: 0x06001762 RID: 5986 RVA: 0x000664AC File Offset: 0x000646AC
		internal c000182 m0004e7()
		{
			c000182 result;
			result.f00075e = false;
			result.f00075f = (int)Math.Round(this.m0004e6());
			return result;
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x000664D8 File Offset: 0x000646D8
		internal int m0004e8()
		{
			string a;
			if ((a = this.f00075c) != null)
			{
				if (a == "fd")
				{
					return c0001c3.m00065f(this.f00075b);
				}
				if (a == "")
				{
					return c0001c3.m00065f(this.f00075b * 65536.0);
				}
			}
			return 0;
		}

		// Token: 0x06001764 RID: 5988 RVA: 0x00066530 File Offset: 0x00064730
		internal int m0004e9()
		{
			if (this.p000106)
			{
				return c0001c3.m00065f(this.f00075b);
			}
			return 0;
		}

		// Token: 0x06001765 RID: 5989 RVA: 0x00066548 File Offset: 0x00064748
		internal int m0004ea()
		{
			if (!this.p000105)
			{
				return 0;
			}
			if (this.p000102)
			{
				return c0001c3.m00065f(this.f00075b * 65536.0);
			}
			return c0001c3.m00065f(this.f00075b);
		}

		// Token: 0x04001690 RID: 5776
		private readonly string f00075a;

		// Token: 0x04001691 RID: 5777
		private readonly double f00075b;

		// Token: 0x04001692 RID: 5778
		private readonly string f00075c = "";

		// Token: 0x04001693 RID: 5779
		private readonly bool f00075d;
	}
}
