using System;

namespace Aspose.Words.NS057
{
	// Token: 0x02000490 RID: 1168
	internal class c000508 : c000507
	{
		// Token: 0x060029F4 RID: 10740 RVA: 0x000EB814 File Offset: 0x000E9A14
		public c000508(c000504 pending)
		{
			this.f0017e8 = pending;
			this.f0017e9 = new c000515(pending);
			this.f0017ea = new c000502();
			this.f0017dd = new byte[65536];
			this.f0017d5 = new short[32768];
			this.f0017d6 = new short[32768];
			this.f0017da = (this.f0017db = 1);
		}

		// Token: 0x060029F6 RID: 10742 RVA: 0x000EB894 File Offset: 0x000E9A94
		public void m0000c3()
		{
			this.f0017e9.m0000c3();
			this.f0017ea.m0000c3();
			this.f0017da = (this.f0017db = 1);
			this.f0017dc = 0;
			this.f0017e5 = 0;
			this.f0017d9 = false;
			this.f0017d8 = 2;
			for (int i = 0; i < 32768; i++)
			{
				this.f0017d5[i] = 0;
			}
			for (int j = 0; j < 32768; j++)
			{
				this.f0017d6[j] = 0;
			}
		}

		// Token: 0x060029F7 RID: 10743 RVA: 0x000EB918 File Offset: 0x000E9B18
		public void m000d50()
		{
			this.f0017ea.m0000c3();
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x060029F8 RID: 10744 RVA: 0x000EB928 File Offset: 0x000E9B28
		public int p000398
		{
			get
			{
				return (int)this.f0017ea.p000158;
			}
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x060029F9 RID: 10745 RVA: 0x000EB938 File Offset: 0x000E9B38
		public int p000399
		{
			get
			{
				return this.f0017e5;
			}
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x060029FA RID: 10746 RVA: 0x000EB940 File Offset: 0x000E9B40
		// (set) Token: 0x060029FB RID: 10747 RVA: 0x000EB948 File Offset: 0x000E9B48
		public enum000506 p00039a
		{
			get
			{
				return this.f0017de;
			}
			set
			{
				this.f0017de = value;
			}
		}

		// Token: 0x060029FC RID: 10748 RVA: 0x000EB954 File Offset: 0x000E9B54
		public void m000963(int p0)
		{
			this.f0017e2 = c000507.f0017ce[p0];
			this.f0017e0 = c000507.f0017cf[p0];
			this.f0017e1 = c000507.f0017d0[p0];
			this.f0017df = c000507.f0017d1[p0];
			if (c000507.f0017d2[p0] != this.f0017e3)
			{
				switch (this.f0017e3)
				{
				case 0:
					if (this.f0017db > this.f0017da)
					{
						this.f0017e9.m000d7a(this.f0017dd, this.f0017da, this.f0017db - this.f0017da, false);
						this.f0017da = this.f0017db;
					}
					this.m000d51();
					break;
				case 1:
					if (this.f0017db > this.f0017da)
					{
						this.f0017e9.m000d7b(this.f0017dd, this.f0017da, this.f0017db - this.f0017da, false);
						this.f0017da = this.f0017db;
					}
					break;
				case 2:
					if (this.f0017d9)
					{
						this.f0017e9.m000d7d((int)(this.f0017dd[this.f0017db - 1] & byte.MaxValue));
					}
					if (this.f0017db > this.f0017da)
					{
						this.f0017e9.m000d7b(this.f0017dd, this.f0017da, this.f0017db - this.f0017da, false);
						this.f0017da = this.f0017db;
					}
					this.f0017d9 = false;
					this.f0017d8 = 2;
					break;
				}
				this.f0017e3 = c000507.f0017d2[p0];
			}
		}

		// Token: 0x060029FD RID: 10749 RVA: 0x000EBAD8 File Offset: 0x000E9CD8
		private void m000d51()
		{
			this.f0017d4 = ((int)this.f0017dd[this.f0017db] << 5 ^ (int)this.f0017dd[this.f0017db + 1]);
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x000EBB00 File Offset: 0x000E9D00
		private int m000d52()
		{
			int num = (this.f0017d4 << 5 ^ (int)this.f0017dd[this.f0017db + 2]) & 32767;
			short num2 = this.f0017d6[this.f0017db & 32767] = this.f0017d5[num];
			this.f0017d5[num] = (short)this.f0017db;
			this.f0017d4 = num;
			return (int)num2 & 65535;
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x000EBB68 File Offset: 0x000E9D68
		private void m000d53()
		{
			Array.Copy(this.f0017dd, 32768, this.f0017dd, 0, 32768);
			this.f0017d7 -= 32768;
			this.f0017db -= 32768;
			this.f0017da -= 32768;
			for (int i = 0; i < 32768; i++)
			{
				int num = (int)this.f0017d5[i] & 65535;
				this.f0017d5[i] = (short)((num >= 32768) ? (num - 32768) : 0);
			}
			for (int j = 0; j < 32768; j++)
			{
				int num2 = (int)this.f0017d6[j] & 65535;
				this.f0017d6[j] = (short)((num2 >= 32768) ? (num2 - 32768) : 0);
			}
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x000EBC3C File Offset: 0x000E9E3C
		public void m000d54()
		{
			if (this.f0017db >= 65274)
			{
				this.m000d53();
			}
			while (this.f0017dc < 262 && this.f0017e6 < this.f0017e7)
			{
				int num = 65536 - this.f0017dc - this.f0017db;
				if (num > this.f0017e7 - this.f0017e6)
				{
					num = this.f0017e7 - this.f0017e6;
				}
				Array.Copy(this.f0017e4, this.f0017e6, this.f0017dd, this.f0017db + this.f0017dc, num);
				this.f0017ea.m000024(this.f0017e4, this.f0017e6, num);
				this.f0017e6 += num;
				this.f0017e5 += num;
				this.f0017dc += num;
			}
			if (this.f0017dc >= 3)
			{
				this.m000d51();
			}
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x000EBD2C File Offset: 0x000E9F2C
		private bool m000d55(int p0)
		{
			int num = this.f0017df;
			int num2 = this.f0017e1;
			short[] array = this.f0017d6;
			int num3 = this.f0017db;
			int num4 = this.f0017db + this.f0017d8;
			int num5 = Math.Max(this.f0017d8, 2);
			int num6 = Math.Max(this.f0017db - 32506, 0);
			int num7 = this.f0017db + 258 - 1;
			byte b = this.f0017dd[num4 - 1];
			byte b2 = this.f0017dd[num4];
			if (num5 >= this.f0017e2)
			{
				num >>= 2;
			}
			if (num2 > this.f0017dc)
			{
				num2 = this.f0017dc;
			}
			do
			{
				if (this.f0017dd[p0 + num5] == b2 && this.f0017dd[p0 + num5 - 1] == b && this.f0017dd[p0] == this.f0017dd[num3] && this.f0017dd[p0 + 1] == this.f0017dd[num3 + 1])
				{
					int num8 = p0 + 2;
					num3 += 2;
					while (this.f0017dd[++num3] == this.f0017dd[++num8] && this.f0017dd[++num3] == this.f0017dd[++num8] && this.f0017dd[++num3] == this.f0017dd[++num8] && this.f0017dd[++num3] == this.f0017dd[++num8] && this.f0017dd[++num3] == this.f0017dd[++num8] && this.f0017dd[++num3] == this.f0017dd[++num8] && this.f0017dd[++num3] == this.f0017dd[++num8] && this.f0017dd[++num3] == this.f0017dd[++num8] && num3 < num7)
					{
					}
					if (num3 > num4)
					{
						this.f0017d7 = p0;
						num4 = num3;
						num5 = num3 - this.f0017db;
						if (num5 >= num2)
						{
							break;
						}
						b = this.f0017dd[num4 - 1];
						b2 = this.f0017dd[num4];
					}
					num3 = this.f0017db;
				}
			}
			while ((p0 = ((int)array[p0 & 32767] & 65535)) > num6 && --num != 0);
			this.f0017d8 = Math.Min(num5, this.f0017dc);
			return this.f0017d8 >= 3;
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x000EBF9C File Offset: 0x000EA19C
		public void m000d56(byte[] p0, int p1, int p2)
		{
			this.f0017ea.m000024(p0, p1, p2);
			if (p2 < 3)
			{
				return;
			}
			if (p2 > 32506)
			{
				p1 += p2 - 32506;
				p2 = 32506;
			}
			Array.Copy(p0, p1, this.f0017dd, this.f0017db, p2);
			this.m000d51();
			p2--;
			while (--p2 > 0)
			{
				this.m000d52();
				this.f0017db++;
			}
			this.f0017db += 2;
			this.f0017da = this.f0017db;
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x000EC030 File Offset: 0x000EA230
		private bool m000d57(bool p0, bool p1)
		{
			if (!p0 && this.f0017dc == 0)
			{
				return false;
			}
			this.f0017db += this.f0017dc;
			this.f0017dc = 0;
			int num = this.f0017db - this.f0017da;
			if (num >= c000507.f0017cd || (this.f0017da < 32768 && num >= 32506) || p0)
			{
				bool flag = p1;
				if (num > c000507.f0017cd)
				{
					num = c000507.f0017cd;
					flag = false;
				}
				this.f0017e9.m000d7a(this.f0017dd, this.f0017da, num, flag);
				this.f0017da += num;
				return !flag;
			}
			return true;
		}

		// Token: 0x06002A04 RID: 10756 RVA: 0x000EC0D4 File Offset: 0x000EA2D4
		private bool m000d58(bool p0, bool p1)
		{
			if (this.f0017dc < 262 && !p0)
			{
				return false;
			}
			while (this.f0017dc >= 262 || p0)
			{
				if (this.f0017dc == 0)
				{
					this.f0017e9.m000d7b(this.f0017dd, this.f0017da, this.f0017db - this.f0017da, p1);
					this.f0017da = this.f0017db;
					return false;
				}
				if (this.f0017db > 65274)
				{
					this.m000d53();
				}
				int num;
				if (this.f0017dc >= 3 && (num = this.m000d52()) != 0 && this.f0017de != enum000506.f0017b7 && this.f0017db - num <= 32506 && this.m000d55(num))
				{
					if (this.f0017e9.m000d7e(this.f0017db - this.f0017d7, this.f0017d8))
					{
						bool p2 = p1 && this.f0017dc == 0;
						this.f0017e9.m000d7b(this.f0017dd, this.f0017da, this.f0017db - this.f0017da, p2);
						this.f0017da = this.f0017db;
					}
					this.f0017dc -= this.f0017d8;
					if (this.f0017d8 <= this.f0017e0 && this.f0017dc >= 3)
					{
						while (--this.f0017d8 > 0)
						{
							this.f0017db++;
							this.m000d52();
						}
						this.f0017db++;
					}
					else
					{
						this.f0017db += this.f0017d8;
						if (this.f0017dc >= 2)
						{
							this.m000d51();
						}
					}
					this.f0017d8 = 2;
				}
				else
				{
					this.f0017e9.m000d7d((int)(this.f0017dd[this.f0017db] & byte.MaxValue));
					this.f0017db++;
					this.f0017dc--;
					if (this.f0017e9.m000d7c())
					{
						bool flag = p1 && this.f0017dc == 0;
						this.f0017e9.m000d7b(this.f0017dd, this.f0017da, this.f0017db - this.f0017da, flag);
						this.f0017da = this.f0017db;
						return !flag;
					}
				}
			}
			return true;
		}

		// Token: 0x06002A05 RID: 10757 RVA: 0x000EC324 File Offset: 0x000EA524
		private bool m000d59(bool p0, bool p1)
		{
			if (this.f0017dc < 262 && !p0)
			{
				return false;
			}
			while (this.f0017dc >= 262 || p0)
			{
				if (this.f0017dc == 0)
				{
					if (this.f0017d9)
					{
						this.f0017e9.m000d7d((int)(this.f0017dd[this.f0017db - 1] & byte.MaxValue));
					}
					this.f0017d9 = false;
					this.f0017e9.m000d7b(this.f0017dd, this.f0017da, this.f0017db - this.f0017da, p1);
					this.f0017da = this.f0017db;
					return false;
				}
				if (this.f0017db >= 65274)
				{
					this.m000d53();
				}
				int num = this.f0017d7;
				int num2 = this.f0017d8;
				if (this.f0017dc >= 3)
				{
					int num3 = this.m000d52();
					if (this.f0017de != enum000506.f0017b7 && num3 != 0 && this.f0017db - num3 <= 32506 && this.m000d55(num3) && this.f0017d8 <= 5 && (this.f0017de == enum000506.f0017b6 || (this.f0017d8 == 3 && this.f0017db - this.f0017d7 > c000508.f0017d3)))
					{
						this.f0017d8 = 2;
					}
				}
				if (num2 >= 3 && this.f0017d8 <= num2)
				{
					this.f0017e9.m000d7e(this.f0017db - 1 - num, num2);
					num2 -= 2;
					do
					{
						this.f0017db++;
						this.f0017dc--;
						if (this.f0017dc >= 3)
						{
							this.m000d52();
						}
					}
					while (--num2 > 0);
					this.f0017db++;
					this.f0017dc--;
					this.f0017d9 = false;
					this.f0017d8 = 2;
				}
				else
				{
					if (this.f0017d9)
					{
						this.f0017e9.m000d7d((int)(this.f0017dd[this.f0017db - 1] & byte.MaxValue));
					}
					this.f0017d9 = true;
					this.f0017db++;
					this.f0017dc--;
				}
				if (this.f0017e9.m000d7c())
				{
					int num4 = this.f0017db - this.f0017da;
					if (this.f0017d9)
					{
						num4--;
					}
					bool flag = p1 && this.f0017dc == 0 && !this.f0017d9;
					this.f0017e9.m000d7b(this.f0017dd, this.f0017da, num4, flag);
					this.f0017da += num4;
					return !flag;
				}
			}
			return true;
		}

		// Token: 0x06002A06 RID: 10758 RVA: 0x000EC5A0 File Offset: 0x000EA7A0
		public bool m0007a7(bool p0, bool p1)
		{
			for (;;)
			{
				this.m000d54();
				bool p2 = p0 && this.f0017e6 == this.f0017e7;
				bool flag;
				switch (this.f0017e3)
				{
				case 0:
					flag = this.m000d57(p2, p1);
					goto IL_69;
				case 1:
					flag = this.m000d58(p2, p1);
					goto IL_69;
				case 2:
					flag = this.m000d59(p2, p1);
					goto IL_69;
				}
				break;
				IL_69:
				if (!this.f0017e8.p000397 || !flag)
				{
					return flag;
				}
			}
			throw new InvalidOperationException(string.Intern("unknown comprFunc"));
		}

		// Token: 0x06002A07 RID: 10759 RVA: 0x000EC62C File Offset: 0x000EA82C
		public void m000d5a(byte[] p0, int p1, int p2)
		{
			if (this.f0017e6 < this.f0017e7)
			{
				throw new InvalidOperationException(string.Intern("Old input was not completely processed"));
			}
			int num = p1 + p2;
			if (0 > p1 || p1 > num || num > p0.Length)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.f0017e4 = p0;
			this.f0017e6 = p1;
			this.f0017e7 = num;
		}

		// Token: 0x06002A08 RID: 10760 RVA: 0x000EC688 File Offset: 0x000EA888
		public bool m000d5b()
		{
			return this.f0017e7 == this.f0017e6;
		}

		// Token: 0x040021A9 RID: 8617
		private static int f0017d3 = 4096;

		// Token: 0x040021AA RID: 8618
		private int f0017d4;

		// Token: 0x040021AB RID: 8619
		private short[] f0017d5;

		// Token: 0x040021AC RID: 8620
		private short[] f0017d6;

		// Token: 0x040021AD RID: 8621
		private int f0017d7;

		// Token: 0x040021AE RID: 8622
		private int f0017d8;

		// Token: 0x040021AF RID: 8623
		private bool f0017d9;

		// Token: 0x040021B0 RID: 8624
		private int f0017da;

		// Token: 0x040021B1 RID: 8625
		private int f0017db;

		// Token: 0x040021B2 RID: 8626
		private int f0017dc;

		// Token: 0x040021B3 RID: 8627
		private byte[] f0017dd;

		// Token: 0x040021B4 RID: 8628
		private enum000506 f0017de;

		// Token: 0x040021B5 RID: 8629
		private int f0017df;

		// Token: 0x040021B6 RID: 8630
		private int f0017e0;

		// Token: 0x040021B7 RID: 8631
		private int f0017e1;

		// Token: 0x040021B8 RID: 8632
		private int f0017e2;

		// Token: 0x040021B9 RID: 8633
		private int f0017e3;

		// Token: 0x040021BA RID: 8634
		private byte[] f0017e4;

		// Token: 0x040021BB RID: 8635
		private int f0017e5;

		// Token: 0x040021BC RID: 8636
		private int f0017e6;

		// Token: 0x040021BD RID: 8637
		private int f0017e7;

		// Token: 0x040021BE RID: 8638
		private c000504 f0017e8;

		// Token: 0x040021BF RID: 8639
		private c000515 f0017e9;

		// Token: 0x040021C0 RID: 8640
		private c000502 f0017ea;
	}
}
