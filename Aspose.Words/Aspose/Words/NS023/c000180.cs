using System;
using System.Collections;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS014;

namespace Aspose.Words.NS023
{
	// Token: 0x020002A7 RID: 679
	internal class c000180
	{
		// Token: 0x0600174D RID: 5965 RVA: 0x00065D74 File Offset: 0x00063F74
		internal c000180(string path)
		{
			this.m0004dd(path);
			this.f000754 = new c0002a2[this.f000752.Count];
			for (int i = 0; i < this.f000752.Count; i++)
			{
				this.f000754[i] = (c0002a2)this.f000752[i];
			}
			this.f000755 = new c0002a3[this.f000753.Count / 2];
			for (int j = 0; j < this.f000753.Count / 2; j++)
			{
				this.f000755[j].f000cdc = (c000182)this.f000753[2 * j];
				this.f000755[j].f000cdd = (c000182)this.f000753[2 * j + 1];
			}
		}

		// Token: 0x0600174E RID: 5966 RVA: 0x00065E78 File Offset: 0x00064078
		private void m0004dd(string p0)
		{
			c000180.enum000211 @enum = c000180.enum000211.f000ad7;
			foreach (char c in p0)
			{
				if (char.IsDigit(c) || c == '-')
				{
					switch (@enum)
					{
					case c000180.enum000211.f000ad6:
						@enum = c000180.enum000211.f000ad9;
						break;
					case c000180.enum000211.f000ad7:
						this.m0004de();
						@enum = c000180.enum000211.f000ad9;
						break;
					}
					this.f00012d.Append(c);
				}
				else if (char.IsLower(c))
				{
					switch (@enum)
					{
					case c000180.enum000211.f000ad6:
						this.m0004e3();
						break;
					case c000180.enum000211.f000ad7:
						if (c000180.m0004e0(this.f00012d.ToString()))
						{
							this.m0004de();
						}
						break;
					case c000180.enum000211.f000ad8:
					case c000180.enum000211.f000ad9:
						this.m0004e3();
						break;
					}
					@enum = c000180.enum000211.f000ad7;
					this.f00012d.Append(c);
				}
				else if (c == ',')
				{
					switch (@enum)
					{
					case c000180.enum000211.f000ad7:
						this.m0004de();
						break;
					}
					this.m0004e3();
					@enum = c000180.enum000211.f000ad6;
				}
				else if (c == '@')
				{
					switch (@enum)
					{
					case c000180.enum000211.f000ad7:
						this.m0004de();
						break;
					case c000180.enum000211.f000ad8:
					case c000180.enum000211.f000ad9:
						this.m0004e3();
						break;
					}
					@enum = c000180.enum000211.f000ad8;
					this.f00012d.Append(c);
				}
			}
			this.m0004de();
		}

		// Token: 0x0600174F RID: 5967 RVA: 0x00065FC4 File Offset: 0x000641C4
		private void m0004de()
		{
			if (this.f000752.Count > 0)
			{
				c0002a2 c0002a = (c0002a2)this.f000752[this.f000752.Count - 1];
				c0002a.f000cdb = c000180.m0004df(c0002a, this.f000756 / 2);
				this.f000752[this.f000752.Count - 1] = c0002a;
			}
			string p = this.f00012d.ToString();
			this.f00012d.Length = 0;
			c0002a2 c0002a2 = new c0002a2(c000180.m0004e1(p), 0);
			this.f000752.Add(c0002a2);
			this.f000757 = c000180.m0004e2(p);
			this.f000756 = 0;
		}

		// Token: 0x06001750 RID: 5968 RVA: 0x0006607C File Offset: 0x0006427C
		private static int m0004df(c0002a2 p0, int p1)
		{
			enum000186 f000cda = p0.f000cda;
			if (f000cda == enum000186.f000793)
			{
				return 1;
			}
			int num = p0.m00089e();
			if (num <= 0)
			{
				return 0;
			}
			return p1 / num;
		}

		// Token: 0x06001751 RID: 5969 RVA: 0x000660A8 File Offset: 0x000642A8
		private static bool m0004e0(string p0)
		{
			return c000180.m0004e1(p0) != enum000186.f00078f;
		}

		// Token: 0x06001752 RID: 5970 RVA: 0x000660B8 File Offset: 0x000642B8
		private static enum000186 m0004e1(string p0)
		{
			if (p0 != null)
			{
				if (p0 == "r")
				{
					return enum000186.f000790;
				}
				if (p0 == "v")
				{
					return enum000186.f000791;
				}
				if (p0 == "t")
				{
					return enum000186.f000792;
				}
			}
			return c000185.m000535(p0);
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x00066100 File Offset: 0x00064300
		private static bool m0004e2(string p0)
		{
			return p0 != null && (p0 == "r" || p0 == "v" || p0 == "t");
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x0006613C File Offset: 0x0006433C
		private void m0004e3()
		{
			string p = this.f00012d.ToString();
			this.f00012d.Length = 0;
			c000182 c = c000180.m0004e4(p);
			bool flag = c0001c3.m00063f((long)this.f000756);
			if (this.f000757)
			{
				if (flag)
				{
					c.f00075f += this.f000759;
				}
				else
				{
					c.f00075f += this.f000758;
				}
			}
			else if (flag)
			{
				this.f000759 = c.f00075f;
			}
			else
			{
				this.f000758 = c.f00075f;
			}
			this.f000753.Add(c);
			this.f000756++;
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x000661EC File Offset: 0x000643EC
		internal static c000182 m0004e4(string p0)
		{
			c000182 result;
			result.f00075f = 0;
			result.f00075e = false;
			if (p0 != "")
			{
				if (p0.StartsWith("@"))
				{
					result.f00075e = true;
					p0 = p0.TrimStart(new char[]
					{
						'@'
					});
				}
				result.f00075f = c000239.m00076c(p0);
			}
			return result;
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x06001756 RID: 5974 RVA: 0x00066250 File Offset: 0x00064450
		internal c0002a2[] p000100
		{
			get
			{
				return this.f000754;
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06001757 RID: 5975 RVA: 0x00066258 File Offset: 0x00064458
		internal c0002a3[] p000101
		{
			get
			{
				return this.f000755;
			}
		}

		// Token: 0x04001682 RID: 5762
		private readonly StringBuilder f00012d = new StringBuilder();

		// Token: 0x04001683 RID: 5763
		private readonly ArrayList f000752 = new ArrayList();

		// Token: 0x04001684 RID: 5764
		private readonly ArrayList f000753 = new ArrayList();

		// Token: 0x04001685 RID: 5765
		private readonly c0002a2[] f000754;

		// Token: 0x04001686 RID: 5766
		private readonly c0002a3[] f000755;

		// Token: 0x04001687 RID: 5767
		private int f000756;

		// Token: 0x04001688 RID: 5768
		private bool f000757;

		// Token: 0x04001689 RID: 5769
		private int f000758;

		// Token: 0x0400168A RID: 5770
		private int f000759;

		// Token: 0x020002A8 RID: 680
		private enum enum000211
		{
			// Token: 0x0400168C RID: 5772
			f000ad6,
			// Token: 0x0400168D RID: 5773
			f000ad7,
			// Token: 0x0400168E RID: 5774
			f000ad8,
			// Token: 0x0400168F RID: 5775
			f000ad9
		}
	}
}
