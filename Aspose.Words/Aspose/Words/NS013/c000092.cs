using System;
using System.Collections;

namespace Aspose.Words.NS013
{
	// Token: 0x020001AE RID: 430
	internal class c000092
	{
		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000F8D RID: 3981 RVA: 0x0003BD4C File Offset: 0x00039F4C
		public int p000057
		{
			get
			{
				return this.f0001e7[0];
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000F8E RID: 3982 RVA: 0x0003BD5C File Offset: 0x00039F5C
		// (set) Token: 0x06000F8F RID: 3983 RVA: 0x0003BD88 File Offset: 0x00039F88
		public int p000058
		{
			get
			{
				if (this.f0001e7.Count > 0)
				{
					return this.f0001e7[this.f0001e7.Count - 1];
				}
				return 0;
			}
			set
			{
				this.f0001e7[this.f0001e7.Count - 1] = value;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000F90 RID: 3984 RVA: 0x0003BDA4 File Offset: 0x00039FA4
		public int p000059
		{
			get
			{
				return this.f0001e7.Count;
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000F91 RID: 3985 RVA: 0x0003BDB4 File Offset: 0x00039FB4
		public int p00005a
		{
			get
			{
				return this.f0001e8.Count;
			}
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x0003BDC4 File Offset: 0x00039FC4
		public int m000063(int p0, int p1, object p2)
		{
			if (this.f0001e7.Count == 0)
			{
				this.f0001e7.Add(p0);
			}
			return this.m000063(p1, p2);
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x0003BDE8 File Offset: 0x00039FE8
		public int m000063(int p0, object p1)
		{
			this.f0001e7.Add(p0);
			return this.f0001e8.Add(p1);
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x0003BE04 File Offset: 0x0003A004
		public void m000063(int p0)
		{
			this.f0001e7.Add(p0);
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x0003BE14 File Offset: 0x0003A014
		public void m000070(int p0)
		{
			this.f0001e7.RemoveAt(p0);
			this.f0001e8.RemoveAt(p0);
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x0003BE30 File Offset: 0x0003A030
		public void m000064()
		{
			this.f0001e7.Clear();
			this.f0001e8.Clear();
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x0003BE48 File Offset: 0x0003A048
		public int m000189(int p0)
		{
			int num = this.m000191(p0, false);
			if (num < 0)
			{
				if (this.f0001e7.Count <= 1)
				{
					throw new InvalidOperationException(string.Intern("Cannot find an entry for the specified position in the PLCF."));
				}
				num = this.f0001e7.Count - 2;
			}
			return num;
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x0003BE94 File Offset: 0x0003A094
		public int m00018a(int p0)
		{
			return this.m000191(p0, true);
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x0003BEA0 File Offset: 0x0003A0A0
		public int m00018b(int p0)
		{
			return this.f0001e7.BinarySearch(p0);
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x0003BEB0 File Offset: 0x0003A0B0
		public int m00018c(int p0)
		{
			int num = this.m00018a(p0);
			if (num < 0)
			{
				throw new InvalidOperationException(string.Intern("Cannot find an entry for the specified position in the PLCF."));
			}
			return num;
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x0003BEDC File Offset: 0x0003A0DC
		public c000099 m00018d(int p0)
		{
			for (int i = 0; i < this.f0001e7.Count; i++)
			{
				if (this.f0001e7[i] >= p0)
				{
					return new c000099(i, this.f0001e7[i]);
				}
			}
			return new c000099(int.MaxValue, int.MaxValue);
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x0003BF30 File Offset: 0x0003A130
		public int m00018e(int p0)
		{
			return this.f0001e7[p0];
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x0003BF40 File Offset: 0x0003A140
		public void m00018f(int p0, int p1)
		{
			this.f0001e7[p0] = p1;
		}

		// Token: 0x06000F9E RID: 3998 RVA: 0x0003BF50 File Offset: 0x0003A150
		public object m000190(int p0)
		{
			return this.f0001e8[p0];
		}

		// Token: 0x06000F9F RID: 3999 RVA: 0x0003BF60 File Offset: 0x0003A160
		public override string ToString()
		{
			return this.f0001e7.ToString();
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x0003BF70 File Offset: 0x0003A170
		private int m000191(int p0, bool p1)
		{
			int i = 0;
			int num = this.f0001e7.Count - 1;
			num--;
			while (i <= num)
			{
				int num2 = i + num >> 1;
				int num3 = this.f0001e7[num2];
				int num4 = this.f0001e7[num2 + 1];
				if (p0 < num3)
				{
					num = num2 - 1;
				}
				else if (p0 >= num4)
				{
					i = num2 + 1;
				}
				else
				{
					if (p0 == num3)
					{
						return num2;
					}
					if (!p1)
					{
						return num2;
					}
					return ~i;
				}
			}
			return ~i;
		}

		// Token: 0x04000EC9 RID: 3785
		private readonly c000091 f0001e7 = new c000091();

		// Token: 0x04000ECA RID: 3786
		private readonly ArrayList f0001e8 = new ArrayList();
	}
}
