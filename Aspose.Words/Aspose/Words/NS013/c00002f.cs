using System;
using System.Collections;
using System.Diagnostics;
using System.Reflection;

namespace Aspose.Words.NS013
{
	// Token: 0x020001AC RID: 428
	[DebuggerStepThrough]
	[DefaultMember("Item")]
	internal class c00002f : ICloneable
	{
		// Token: 0x06000F47 RID: 3911 RVA: 0x0003AF08 File Offset: 0x00039108
		public c00002f()
		{
			this.f000050 = new int[16];
			this.f000051 = new object[16];
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x0003AF2C File Offset: 0x0003912C
		public c00002f(int initialCapacity)
		{
			if (initialCapacity < 0)
			{
				throw new ArgumentOutOfRangeException("initialCapacity");
			}
			this.f000050 = new int[initialCapacity];
			this.f000051 = new object[initialCapacity];
		}

		// Token: 0x06000F49 RID: 3913 RVA: 0x0003AF5C File Offset: 0x0003915C
		public void m000063(int p0, object p1)
		{
			int num = c00026d.m000191(this.f000050, 0, this.f000052, p0);
			if (num >= 0)
			{
				throw new ArgumentException("duplicate");
			}
			this.m00006f(~num, p0, p1);
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000F4A RID: 3914 RVA: 0x0003AF98 File Offset: 0x00039198
		// (set) Token: 0x06000F4B RID: 3915 RVA: 0x0003AFA4 File Offset: 0x000391A4
		public int p000012
		{
			get
			{
				return this.f000050.Length;
			}
			set
			{
				if (value != this.f000050.Length)
				{
					if (value < this.f000052)
					{
						throw new ArgumentOutOfRangeException("value");
					}
					if (value > 0)
					{
						int[] destinationArray = new int[value];
						object[] destinationArray2 = new object[value];
						if (this.f000052 > 0)
						{
							Array.Copy(this.f000050, 0, destinationArray, 0, this.f000052);
							Array.Copy(this.f000051, 0, destinationArray2, 0, this.f000052);
						}
						this.f000050 = destinationArray;
						this.f000051 = destinationArray2;
						return;
					}
					this.f000050 = new int[16];
					this.f000051 = new object[16];
				}
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000F4C RID: 3916 RVA: 0x0003B040 File Offset: 0x00039240
		public int p000006
		{
			get
			{
				return this.f000052;
			}
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x0003B048 File Offset: 0x00039248
		public void m000064()
		{
			this.f000052 = 0;
			this.f000050 = new int[16];
			this.f000051 = new object[16];
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x0003B06C File Offset: 0x0003926C
		public c00002f m000065()
		{
			c00002f c00002f = (c00002f)base.MemberwiseClone();
			c00002f.f000052 = 0;
			c00002f.f000050 = new int[this.f000050.Length];
			c00002f.f000051 = new object[this.f000051.Length];
			return c00002f;
		}

		// Token: 0x06000F4F RID: 3919 RVA: 0x0003B0B4 File Offset: 0x000392B4
		public bool m000066(int p0)
		{
			return this.m00006d(p0) >= 0;
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x0003B0C4 File Offset: 0x000392C4
		public bool m000067(int p0)
		{
			return this.m00006d(p0) >= 0;
		}

		// Token: 0x06000F51 RID: 3921 RVA: 0x0003B0D4 File Offset: 0x000392D4
		public bool m000068(object p0)
		{
			return this.m00006e(p0) >= 0;
		}

		// Token: 0x06000F52 RID: 3922 RVA: 0x0003B0E4 File Offset: 0x000392E4
		public void m000069(Array p0, int p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("array");
			}
			if (p0.Rank != 1)
			{
				throw new ArgumentException("array");
			}
			if (p1 < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (p0.Length - p1 < this.p000006)
			{
				throw new ArgumentException("index");
			}
			for (int i = 0; i < this.p000006; i++)
			{
				DictionaryEntry dictionaryEntry = new DictionaryEntry(this.f000050[i], this.f000051[i]);
				p0.SetValue(dictionaryEntry, i + p1);
			}
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x0003B17C File Offset: 0x0003937C
		private void m00006a(int p0)
		{
			int num = (this.f000050.Length == 0) ? 16 : (this.f000050.Length * 2);
			if (num < p0)
			{
				num = p0;
			}
			this.p000012 = num;
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x0003B1B0 File Offset: 0x000393B0
		public object m00006b(int p0)
		{
			if (p0 < 0 || p0 >= this.f000052)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return this.f000051[p0];
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x0003B1D4 File Offset: 0x000393D4
		public int m00006c(int p0)
		{
			if (p0 < 0 || p0 >= this.f000052)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return this.f000050[p0];
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000F56 RID: 3926 RVA: 0x0003B1F8 File Offset: 0x000393F8
		// (set) Token: 0x06000F57 RID: 3927 RVA: 0x0003B21C File Offset: 0x0003941C
		public object p000013
		{
			get
			{
				int num = this.m00006d(p0);
				if (num >= 0)
				{
					return this.f000051[num];
				}
				return null;
			}
			set
			{
				int num = c00026d.m000191(this.f000050, 0, this.f000052, p0);
				if (num >= 0)
				{
					this.f000051[num] = value;
					return;
				}
				this.m00006f(~num, p0, value);
			}
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x0003B258 File Offset: 0x00039458
		public int m00006d(int p0)
		{
			int num = c00026d.m000191(this.f000050, 0, this.f000052, p0);
			if (num < 0)
			{
				return -1;
			}
			return num;
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x0003B280 File Offset: 0x00039480
		public int m00006e(object p0)
		{
			return Array.IndexOf<object>(this.f000051, p0, 0, this.f000052);
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x0003B298 File Offset: 0x00039498
		private void m00006f(int p0, int p1, object p2)
		{
			if (this.f000052 == this.f000050.Length)
			{
				this.m00006a(this.f000052 + 1);
			}
			if (p0 < this.f000052)
			{
				Array.Copy(this.f000050, p0, this.f000050, p0 + 1, this.f000052 - p0);
				Array.Copy(this.f000051, p0, this.f000051, p0 + 1, this.f000052 - p0);
			}
			this.f000050[p0] = p1;
			this.f000051[p0] = p2;
			this.f000052++;
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x0003B328 File Offset: 0x00039528
		public void m000070(int p0)
		{
			if (p0 < 0 || p0 >= this.f000052)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.f000052--;
			if (p0 < this.f000052)
			{
				Array.Copy(this.f000050, p0 + 1, this.f000050, p0, this.f000052 - p0);
				Array.Copy(this.f000051, p0 + 1, this.f000051, p0, this.f000052 - p0);
			}
			this.f000050[this.f000052] = 0;
			this.f000051[this.f000052] = null;
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x0003B3BC File Offset: 0x000395BC
		public void m000071(int p0)
		{
			int num = this.m00006d(p0);
			if (num >= 0)
			{
				this.m000070(num);
			}
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x0003B3DC File Offset: 0x000395DC
		public void m000072(int p0, object p1)
		{
			if (p0 < 0 || p0 >= this.f000052)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.f000051[p0] = p1;
		}

		// Token: 0x06000F5E RID: 3934 RVA: 0x0003B400 File Offset: 0x00039600
		public void m000073()
		{
			this.p000012 = this.f000052;
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x0003B410 File Offset: 0x00039610
		public object Clone()
		{
			return new c00002f(this.p000012)
			{
				f000050 = (this.f000050.Clone() as int[]),
				f000051 = (this.f000051.Clone() as object[]),
				f000052 = this.f000052
			};
		}

		// Token: 0x04000EC2 RID: 3778
		private const int f00004f = 16;

		// Token: 0x04000EC3 RID: 3779
		private int[] f000050;

		// Token: 0x04000EC4 RID: 3780
		private object[] f000051;

		// Token: 0x04000EC5 RID: 3781
		private int f000052;
	}
}
