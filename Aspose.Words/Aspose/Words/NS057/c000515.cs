using System;

namespace Aspose.Words.NS057
{
	// Token: 0x0200049B RID: 1179
	internal class c000515
	{
		// Token: 0x06002A96 RID: 10902 RVA: 0x000EF1AC File Offset: 0x000ED3AC
		static c000515()
		{
			int i = 0;
			while (i < 144)
			{
				c000515.f00185e[i] = c000515.m000d75(48 + i << 8);
				c000515.f00185f[i++] = 8;
			}
			while (i < 256)
			{
				c000515.f00185e[i] = c000515.m000d75(256 + i << 7);
				c000515.f00185f[i++] = 9;
			}
			while (i < 280)
			{
				c000515.f00185e[i] = c000515.m000d75(-256 + i << 9);
				c000515.f00185f[i++] = 7;
			}
			while (i < c000515.f00184e)
			{
				c000515.f00185e[i] = c000515.m000d75(-88 + i << 8);
				c000515.f00185f[i++] = 8;
			}
			c000515.f001860 = new short[c000515.f00184f];
			c000515.f001861 = new byte[c000515.f00184f];
			for (i = 0; i < c000515.f00184f; i++)
			{
				c000515.f001860[i] = c000515.m000d75(i << 11);
				c000515.f001861[i] = 5;
			}
		}

		// Token: 0x06002A97 RID: 10903 RVA: 0x000EF338 File Offset: 0x000ED538
		public c000515(c000504 pending)
		{
			this.f0017e8 = pending;
			this.f001857 = new c000515.c000516(this, c000515.f00184e, 257, 15);
			this.f001858 = new c000515.c000516(this, c000515.f00184f, 1, 15);
			this.f001859 = new c000515.c000516(this, c000515.f001850, 4, 7);
			this.f00185a = new short[c000515.f00184d];
			this.f00185b = new byte[c000515.f00184d];
		}

		// Token: 0x06002A98 RID: 10904 RVA: 0x000EF3B4 File Offset: 0x000ED5B4
		public static short m000d75(int p0)
		{
			return (short)((int)c000515.f001856[p0 & 15] << 12 | (int)c000515.f001856[p0 >> 4 & 15] << 8 | (int)c000515.f001856[p0 >> 8 & 15] << 4 | (int)c000515.f001856[p0 >> 12]);
		}

		// Token: 0x06002A99 RID: 10905 RVA: 0x000EF3F0 File Offset: 0x000ED5F0
		public void m0000c3()
		{
			this.f00185c = 0;
			this.f00185d = 0;
			this.f001857.m0000c3();
			this.f001858.m0000c3();
			this.f001859.m0000c3();
		}

		// Token: 0x06002A9A RID: 10906 RVA: 0x000EF424 File Offset: 0x000ED624
		private int m000d76(int p0)
		{
			if (p0 == 255)
			{
				return 285;
			}
			int num = 257;
			while (p0 >= 8)
			{
				num += 4;
				p0 >>= 1;
			}
			return num + p0;
		}

		// Token: 0x06002A9B RID: 10907 RVA: 0x000EF458 File Offset: 0x000ED658
		private int m000d77(int p0)
		{
			int num = 0;
			while (p0 >= 4)
			{
				num += 2;
				p0 >>= 1;
			}
			return num + p0;
		}

		// Token: 0x06002A9C RID: 10908 RVA: 0x000EF47C File Offset: 0x000ED67C
		public void m000d78(int p0)
		{
			this.f001859.m000d82();
			this.f001857.m000d82();
			this.f001858.m000d82();
			this.f0017e8.m000d49(this.f001857.f001864 - 257, 5);
			this.f0017e8.m000d49(this.f001858.f001864 - 1, 5);
			this.f0017e8.m000d49(p0 - 4, 4);
			for (int i = 0; i < p0; i++)
			{
				this.f0017e8.m000d49((int)this.f001859.f0001d7[c000515.f001855[i]], 3);
			}
			this.f001857.m000d86(this.f001859);
			this.f001858.m000d86(this.f001859);
		}

		// Token: 0x06002A9D RID: 10909 RVA: 0x000EF53C File Offset: 0x000ED73C
		public void m000d79()
		{
			for (int i = 0; i < this.f00185c; i++)
			{
				int num = (int)(this.f00185b[i] & byte.MaxValue);
				int num2 = (int)this.f00185a[i];
				if (num2-- != 0)
				{
					int num3 = this.m000d76(num);
					this.f001857.m000d7f(num3);
					int num4 = (num3 - 261) / 4;
					if (num4 > 0 && num4 <= 5)
					{
						this.f0017e8.m000d49(num & (1 << num4) - 1, num4);
					}
					int num5 = this.m000d77(num2);
					this.f001858.m000d7f(num5);
					num4 = num5 / 2 - 1;
					if (num4 > 0)
					{
						this.f0017e8.m000d49(num2 & (1 << num4) - 1, num4);
					}
				}
				else
				{
					this.f001857.m000d7f(num);
				}
			}
			this.f001857.m000d7f(c000515.f001854);
		}

		// Token: 0x06002A9E RID: 10910 RVA: 0x000EF61C File Offset: 0x000ED81C
		public void m000d7a(byte[] p0, int p1, int p2, bool p3)
		{
			this.f0017e8.m000d49(p3 ? 1 : 0, 3);
			this.f0017e8.m000d48();
			this.f0017e8.m000d45(p2);
			this.f0017e8.m000d45(~p2);
			this.f0017e8.m000d47(p0, p1, p2);
			this.m0000c3();
		}

		// Token: 0x06002A9F RID: 10911 RVA: 0x000EF678 File Offset: 0x000ED878
		public void m000d7b(byte[] p0, int p1, int p2, bool p3)
		{
			short[] f = this.f001857.f001862;
			int num = c000515.f001854;
			f[num] += 1;
			this.f001857.m000d73();
			this.f001858.m000d73();
			this.f001857.m000d85(this.f001859);
			this.f001858.m000d85(this.f001859);
			this.f001859.m000d73();
			int num2 = 4;
			for (int i = 18; i > num2; i--)
			{
				if (this.f001859.f0001d7[c000515.f001855[i]] > 0)
				{
					num2 = i + 1;
				}
			}
			int num3 = 14 + num2 * 3 + this.f001859.m000d84() + this.f001857.m000d84() + this.f001858.m000d84() + this.f00185d;
			int num4 = this.f00185d;
			for (int j = 0; j < c000515.f00184e; j++)
			{
				num4 += (int)(this.f001857.f001862[j] * (short)c000515.f00185f[j]);
			}
			for (int k = 0; k < c000515.f00184f; k++)
			{
				num4 += (int)(this.f001858.f001862[k] * (short)c000515.f001861[k]);
			}
			if (num3 >= num4)
			{
				num3 = num4;
			}
			if (p1 >= 0 && p2 + 4 < num3 >> 3)
			{
				this.m000d7a(p0, p1, p2, p3);
				return;
			}
			if (num3 == num4)
			{
				this.f0017e8.m000d49(2 + (p3 ? 1 : 0), 3);
				this.f001857.m000d81(c000515.f00185e, c000515.f00185f);
				this.f001858.m000d81(c000515.f001860, c000515.f001861);
				this.m000d79();
				this.m0000c3();
				return;
			}
			this.f0017e8.m000d49(4 + (p3 ? 1 : 0), 3);
			this.m000d78(num2);
			this.m000d79();
			this.m0000c3();
		}

		// Token: 0x06002AA0 RID: 10912 RVA: 0x000EF83C File Offset: 0x000EDA3C
		public bool m000d7c()
		{
			return this.f00185c >= c000515.f00184d;
		}

		// Token: 0x06002AA1 RID: 10913 RVA: 0x000EF850 File Offset: 0x000EDA50
		public bool m000d7d(int p0)
		{
			this.f00185a[this.f00185c] = 0;
			this.f00185b[this.f00185c++] = (byte)p0;
			short[] f = this.f001857.f001862;
			f[p0] += 1;
			return this.m000d7c();
		}

		// Token: 0x06002AA2 RID: 10914 RVA: 0x000EF8A4 File Offset: 0x000EDAA4
		public bool m000d7e(int p0, int p1)
		{
			this.f00185a[this.f00185c] = (short)p0;
			this.f00185b[this.f00185c++] = (byte)(p1 - 3);
			int num = this.m000d76(p1 - 3);
			short[] f = this.f001857.f001862;
			int num2 = num;
			f[num2] += 1;
			if (num >= 265 && num < 285)
			{
				this.f00185d += (num - 261) / 4;
			}
			int num3 = this.m000d77(p0 - 1);
			short[] f2 = this.f001858.f001862;
			int num4 = num3;
			f2[num4] += 1;
			if (num3 >= 4)
			{
				this.f00185d += num3 / 2 - 1;
			}
			return this.m000d7c();
		}

		// Token: 0x0400223D RID: 8765
		private static int f00184d = 16384;

		// Token: 0x0400223E RID: 8766
		private static int f00184e = 286;

		// Token: 0x0400223F RID: 8767
		private static int f00184f = 30;

		// Token: 0x04002240 RID: 8768
		private static int f001850 = 19;

		// Token: 0x04002241 RID: 8769
		private static int f001851 = 16;

		// Token: 0x04002242 RID: 8770
		private static int f001852 = 17;

		// Token: 0x04002243 RID: 8771
		private static int f001853 = 18;

		// Token: 0x04002244 RID: 8772
		private static int f001854 = 256;

		// Token: 0x04002245 RID: 8773
		private static int[] f001855 = new int[]
		{
			16,
			17,
			18,
			0,
			8,
			7,
			9,
			6,
			10,
			5,
			11,
			4,
			12,
			3,
			13,
			2,
			14,
			1,
			15
		};

		// Token: 0x04002246 RID: 8774
		private static byte[] f001856 = new byte[]
		{
			0,
			8,
			4,
			12,
			2,
			10,
			6,
			14,
			1,
			9,
			5,
			13,
			3,
			11,
			7,
			15
		};

		// Token: 0x04002247 RID: 8775
		public c000504 f0017e8;

		// Token: 0x04002248 RID: 8776
		private c000515.c000516 f001857;

		// Token: 0x04002249 RID: 8777
		private c000515.c000516 f001858;

		// Token: 0x0400224A RID: 8778
		private c000515.c000516 f001859;

		// Token: 0x0400224B RID: 8779
		private short[] f00185a;

		// Token: 0x0400224C RID: 8780
		private byte[] f00185b;

		// Token: 0x0400224D RID: 8781
		private int f00185c;

		// Token: 0x0400224E RID: 8782
		private int f00185d;

		// Token: 0x0400224F RID: 8783
		private static short[] f00185e = new short[c000515.f00184e];

		// Token: 0x04002250 RID: 8784
		private static byte[] f00185f = new byte[c000515.f00184e];

		// Token: 0x04002251 RID: 8785
		private static short[] f001860;

		// Token: 0x04002252 RID: 8786
		private static byte[] f001861;

		// Token: 0x0200049C RID: 1180
		internal class c000516
		{
			// Token: 0x06002AA3 RID: 10915 RVA: 0x000EF960 File Offset: 0x000EDB60
			public c000516(c000515 dh, int elems, int minCodes, int maxLength)
			{
				this.f001868 = dh;
				this.f001863 = minCodes;
				this.f001867 = maxLength;
				this.f001862 = new short[elems];
				this.f001866 = new int[maxLength];
			}

			// Token: 0x06002AA4 RID: 10916 RVA: 0x000EF998 File Offset: 0x000EDB98
			public void m0000c3()
			{
				for (int i = 0; i < this.f001862.Length; i++)
				{
					this.f001862[i] = 0;
				}
				this.f001865 = null;
				this.f0001d7 = null;
			}

			// Token: 0x06002AA5 RID: 10917 RVA: 0x000EF9D0 File Offset: 0x000EDBD0
			public void m000d7f(int p0)
			{
				this.f001868.f0017e8.m000d49((int)this.f001865[p0] & 65535, (int)this.f0001d7[p0]);
			}

			// Token: 0x06002AA6 RID: 10918 RVA: 0x000EF9F8 File Offset: 0x000EDBF8
			public void m000d80()
			{
				bool flag = true;
				for (int i = 0; i < this.f001862.Length; i++)
				{
					if (this.f001862[i] != 0)
					{
						flag = false;
					}
				}
				if (!flag)
				{
					throw new InvalidOperationException();
				}
			}

			// Token: 0x06002AA7 RID: 10919 RVA: 0x000EFA30 File Offset: 0x000EDC30
			public void m000d81(short[] p0, byte[] p1)
			{
				this.f001865 = p0;
				this.f0001d7 = p1;
			}

			// Token: 0x06002AA8 RID: 10920 RVA: 0x000EFA40 File Offset: 0x000EDC40
			public void m000d82()
			{
				int num = this.f001862.Length;
				int[] array = new int[this.f001867];
				int num2 = 0;
				this.f001865 = new short[this.f001862.Length];
				for (int i = 0; i < this.f001867; i++)
				{
					array[i] = num2;
					num2 += this.f001866[i] << 15 - i;
				}
				for (int j = 0; j < this.f001864; j++)
				{
					int num3 = (int)this.f0001d7[j];
					if (num3 > 0)
					{
						this.f001865[j] = c000515.m000d75(array[num3 - 1]);
						array[num3 - 1] += 1 << 16 - num3;
					}
				}
			}

			// Token: 0x06002AA9 RID: 10921 RVA: 0x000EFAEC File Offset: 0x000EDCEC
			private void m000d83(int[] p0)
			{
				this.f0001d7 = new byte[this.f001862.Length];
				int num = p0.Length / 2;
				int num2 = (num + 1) / 2;
				int num3 = 0;
				for (int i = 0; i < this.f001867; i++)
				{
					this.f001866[i] = 0;
				}
				int[] array = new int[num];
				array[num - 1] = 0;
				for (int j = num - 1; j >= 0; j--)
				{
					if (p0[2 * j + 1] != -1)
					{
						int num4 = array[j] + 1;
						if (num4 > this.f001867)
						{
							num4 = this.f001867;
							num3++;
						}
						array[p0[2 * j]] = (array[p0[2 * j + 1]] = num4);
					}
					else
					{
						int num5 = array[j];
						this.f001866[num5 - 1]++;
						this.f0001d7[p0[2 * j]] = (byte)array[j];
					}
				}
				if (num3 == 0)
				{
					return;
				}
				int num6 = this.f001867 - 1;
				for (;;)
				{
					if (this.f001866[--num6] != 0)
					{
						do
						{
							this.f001866[num6]--;
							this.f001866[++num6]++;
							num3 -= 1 << this.f001867 - 1 - num6;
						}
						while (num3 > 0 && num6 < this.f001867 - 1);
						if (num3 <= 0)
						{
							break;
						}
					}
				}
				this.f001866[this.f001867 - 1] += num3;
				this.f001866[this.f001867 - 2] -= num3;
				int num7 = 2 * num2;
				for (int num8 = this.f001867; num8 != 0; num8--)
				{
					int k = this.f001866[num8 - 1];
					while (k > 0)
					{
						int num9 = 2 * p0[num7++];
						if (p0[num9 + 1] == -1)
						{
							this.f0001d7[p0[num9]] = (byte)num8;
							k--;
						}
					}
				}
			}

			// Token: 0x06002AAA RID: 10922 RVA: 0x000EFCC8 File Offset: 0x000EDEC8
			public void m000d73()
			{
				int num = this.f001862.Length;
				int[] array = new int[num];
				int i = 0;
				int num2 = 0;
				for (int j = 0; j < num; j++)
				{
					int num3 = (int)this.f001862[j];
					if (num3 != 0)
					{
						int num4 = i++;
						int num5;
						while (num4 > 0 && (int)this.f001862[array[num5 = (num4 - 1) / 2]] > num3)
						{
							array[num4] = array[num5];
							num4 = num5;
						}
						array[num4] = j;
						num2 = j;
					}
				}
				while (i < 2)
				{
					int num6 = (num2 < 2) ? (++num2) : 0;
					array[i++] = num6;
				}
				this.f001864 = Math.Max(num2 + 1, this.f001863);
				int num7 = i;
				int[] array2 = new int[4 * i - 2];
				int[] array3 = new int[2 * i - 1];
				int num8 = num7;
				for (int k = 0; k < i; k++)
				{
					int num9 = array[k];
					array2[2 * k] = num9;
					array2[2 * k + 1] = -1;
					array3[k] = (int)this.f001862[num9] << 8;
					array[k] = k;
				}
				do
				{
					int num10 = array[0];
					int num11 = array[--i];
					int num12 = 0;
					int l;
					for (l = 1; l < i; l = l * 2 + 1)
					{
						if (l + 1 < i && array3[array[l]] > array3[array[l + 1]])
						{
							l++;
						}
						array[num12] = array[l];
						num12 = l;
					}
					int num13 = array3[num11];
					while ((l = num12) > 0 && array3[array[num12 = (l - 1) / 2]] > num13)
					{
						array[l] = array[num12];
					}
					array[l] = num11;
					int num14 = array[0];
					num11 = num8++;
					array2[2 * num11] = num10;
					array2[2 * num11 + 1] = num14;
					int num15 = Math.Min(array3[num10] & 255, array3[num14] & 255);
					num13 = (array3[num11] = array3[num10] + array3[num14] - num15 + 1);
					num12 = 0;
					for (l = 1; l < i; l = num12 * 2 + 1)
					{
						if (l + 1 < i && array3[array[l]] > array3[array[l + 1]])
						{
							l++;
						}
						array[num12] = array[l];
						num12 = l;
					}
					while ((l = num12) > 0 && array3[array[num12 = (l - 1) / 2]] > num13)
					{
						array[l] = array[num12];
					}
					array[l] = num11;
				}
				while (i > 1);
				if (array[0] != array2.Length / 2 - 1)
				{
					throw new InvalidOperationException(string.Intern("Weird!"));
				}
				this.m000d83(array2);
			}

			// Token: 0x06002AAB RID: 10923 RVA: 0x000EFF40 File Offset: 0x000EE140
			public int m000d84()
			{
				int num = 0;
				for (int i = 0; i < this.f001862.Length; i++)
				{
					num += (int)(this.f001862[i] * (short)this.f0001d7[i]);
				}
				return num;
			}

			// Token: 0x06002AAC RID: 10924 RVA: 0x000EFF78 File Offset: 0x000EE178
			public void m000d85(c000515.c000516 p0)
			{
				int num = -1;
				int i = 0;
				while (i < this.f001864)
				{
					int num2 = 1;
					int num3 = (int)this.f0001d7[i];
					int num4;
					int num5;
					if (num3 == 0)
					{
						num4 = 138;
						num5 = 3;
					}
					else
					{
						num4 = 6;
						num5 = 3;
						if (num != num3)
						{
							short[] array = p0.f001862;
							int num6 = num3;
							array[num6] += 1;
							num2 = 0;
						}
					}
					num = num3;
					i++;
					while (i < this.f001864 && num == (int)this.f0001d7[i])
					{
						i++;
						if (++num2 >= num4)
						{
							break;
						}
					}
					if (num2 < num5)
					{
						short[] array2 = p0.f001862;
						int num7 = num;
						array2[num7] += (short)num2;
					}
					else if (num != 0)
					{
						short[] array3 = p0.f001862;
						int f = c000515.f001851;
						array3[f] += 1;
					}
					else if (num2 <= 10)
					{
						short[] array4 = p0.f001862;
						int f2 = c000515.f001852;
						array4[f2] += 1;
					}
					else
					{
						short[] array5 = p0.f001862;
						int f3 = c000515.f001853;
						array5[f3] += 1;
					}
				}
			}

			// Token: 0x06002AAD RID: 10925 RVA: 0x000F0064 File Offset: 0x000EE264
			public void m000d86(c000515.c000516 p0)
			{
				int num = -1;
				int i = 0;
				while (i < this.f001864)
				{
					int num2 = 1;
					int num3 = (int)this.f0001d7[i];
					int num4;
					int num5;
					if (num3 == 0)
					{
						num4 = 138;
						num5 = 3;
					}
					else
					{
						num4 = 6;
						num5 = 3;
						if (num != num3)
						{
							p0.m000d7f(num3);
							num2 = 0;
						}
					}
					num = num3;
					i++;
					while (i < this.f001864 && num == (int)this.f0001d7[i])
					{
						i++;
						if (++num2 >= num4)
						{
							break;
						}
					}
					if (num2 < num5)
					{
						while (num2-- > 0)
						{
							p0.m000d7f(num);
						}
					}
					else if (num != 0)
					{
						p0.m000d7f(c000515.f001851);
						this.f001868.f0017e8.m000d49(num2 - 3, 2);
					}
					else if (num2 <= 10)
					{
						p0.m000d7f(c000515.f001852);
						this.f001868.f0017e8.m000d49(num2 - 3, 3);
					}
					else
					{
						p0.m000d7f(c000515.f001853);
						this.f001868.f0017e8.m000d49(num2 - 11, 7);
					}
				}
			}

			// Token: 0x04002253 RID: 8787
			public short[] f001862;

			// Token: 0x04002254 RID: 8788
			public byte[] f0001d7;

			// Token: 0x04002255 RID: 8789
			public int f001863;

			// Token: 0x04002256 RID: 8790
			public int f001864;

			// Token: 0x04002257 RID: 8791
			private short[] f001865;

			// Token: 0x04002258 RID: 8792
			private int[] f001866;

			// Token: 0x04002259 RID: 8793
			private int f001867;

			// Token: 0x0400225A RID: 8794
			private c000515 f001868;
		}
	}
}
