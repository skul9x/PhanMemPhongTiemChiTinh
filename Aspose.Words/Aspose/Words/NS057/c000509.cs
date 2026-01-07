using System;

namespace Aspose.Words.NS057
{
	// Token: 0x02000491 RID: 1169
	internal class c000509
	{
		// Token: 0x06002A09 RID: 10761 RVA: 0x000EC698 File Offset: 0x000EA898
		public c000509() : this(c000509.f0017ed, false)
		{
		}

		// Token: 0x06002A0A RID: 10762 RVA: 0x000EC6A8 File Offset: 0x000EA8A8
		public c000509(int lvl) : this(lvl, false)
		{
		}

		// Token: 0x06002A0B RID: 10763 RVA: 0x000EC6B4 File Offset: 0x000EA8B4
		public c000509(int lvl, bool nowrap)
		{
			if (lvl == c000509.f0017ed)
			{
				lvl = 6;
			}
			else if (lvl < c000509.f0017ee || lvl > c000509.f0017eb)
			{
				throw new ArgumentOutOfRangeException("lvl");
			}
			this.f0017e8 = new c000504();
			this.f0017fe = new c000508(this.f0017e8);
			this.f0017fb = nowrap;
			this.m000d5d(enum000506.f00059c);
			this.m000963(lvl);
			this.m0000c3();
		}

		// Token: 0x06002A0D RID: 10765 RVA: 0x000EC798 File Offset: 0x000EA998
		public void m0000c3()
		{
			this.f0017fc = (this.f0017fb ? c000509.f0017f5 : c000509.f0017f3);
			this.f0017fd = 0;
			this.f0017e8.m0000c3();
			this.f0017fe.m0000c3();
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06002A0E RID: 10766 RVA: 0x000EC7D4 File Offset: 0x000EA9D4
		public int p000398
		{
			get
			{
				return this.f0017fe.p000398;
			}
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06002A0F RID: 10767 RVA: 0x000EC7E4 File Offset: 0x000EA9E4
		public int p000399
		{
			get
			{
				return this.f0017fe.p000399;
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06002A10 RID: 10768 RVA: 0x000EC7F4 File Offset: 0x000EA9F4
		public int p00039b
		{
			get
			{
				return this.f0017fd;
			}
		}

		// Token: 0x06002A11 RID: 10769 RVA: 0x000EC7FC File Offset: 0x000EA9FC
		public void m00019d()
		{
			this.f0017fc |= c000509.f0017f1;
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x000EC810 File Offset: 0x000EAA10
		public void m000d5c()
		{
			this.f0017fc |= (c000509.f0017f1 | c000509.f0017f2);
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06002A13 RID: 10771 RVA: 0x000EC82C File Offset: 0x000EAA2C
		public bool p00039c
		{
			get
			{
				return this.f0017fc == c000509.f0017f8 && this.f0017e8.p000397;
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06002A14 RID: 10772 RVA: 0x000EC848 File Offset: 0x000EAA48
		public bool p00039d
		{
			get
			{
				return this.f0017fe.m000d5b();
			}
		}

		// Token: 0x06002A15 RID: 10773 RVA: 0x000EC858 File Offset: 0x000EAA58
		public void m000d5a(byte[] p0)
		{
			this.m000d5a(p0, 0, p0.Length);
		}

		// Token: 0x06002A16 RID: 10774 RVA: 0x000EC868 File Offset: 0x000EAA68
		public void m000d5a(byte[] p0, int p1, int p2)
		{
			if ((this.f0017fc & c000509.f0017f2) != 0)
			{
				throw new InvalidOperationException("finish()/end() already called");
			}
			this.f0017fe.m000d5a(p0, p1, p2);
		}

		// Token: 0x06002A17 RID: 10775 RVA: 0x000EC894 File Offset: 0x000EAA94
		public void m000963(int p0)
		{
			if (p0 == c000509.f0017ed)
			{
				p0 = 6;
			}
			else if (p0 < c000509.f0017ee || p0 > c000509.f0017eb)
			{
				throw new ArgumentOutOfRangeException("lvl");
			}
			if (this.f0017fa != p0)
			{
				this.f0017fa = p0;
				this.f0017fe.m000963(p0);
			}
		}

		// Token: 0x06002A18 RID: 10776 RVA: 0x000EC8E8 File Offset: 0x000EAAE8
		public void m000d5d(enum000506 p0)
		{
			this.f0017fe.p00039a = p0;
		}

		// Token: 0x06002A19 RID: 10777 RVA: 0x000EC8F8 File Offset: 0x000EAAF8
		public int m0007a7(byte[] p0)
		{
			return this.m0007a7(p0, 0, p0.Length);
		}

		// Token: 0x06002A1A RID: 10778 RVA: 0x000EC908 File Offset: 0x000EAB08
		public int m0007a7(byte[] p0, int p1, int p2)
		{
			int num = p2;
			if (this.f0017fc == c000509.f0017f9)
			{
				throw new InvalidOperationException("Deflater closed");
			}
			if (this.f0017fc < c000509.f0017f5)
			{
				int num2 = c000509.f0017ef + 112 << 8;
				int num3 = this.f0017fa - 1 >> 1;
				if (num3 < 0 || num3 > 3)
				{
					num3 = 3;
				}
				num2 |= num3 << 6;
				if ((this.f0017fc & c000509.f0017f0) != 0)
				{
					num2 |= 32;
				}
				num2 += 31 - num2 % 31;
				this.f0017e8.m000d4a(num2);
				if ((this.f0017fc & c000509.f0017f0) != 0)
				{
					int p3 = this.f0017fe.p000398;
					this.f0017fe.m000d50();
					this.f0017e8.m000d4a(p3 >> 16);
					this.f0017e8.m000d4a(p3 & 65535);
				}
				this.f0017fc = (c000509.f0017f5 | (this.f0017fc & (c000509.f0017f1 | c000509.f0017f2)));
			}
			for (;;)
			{
				int num4 = this.f0017e8.m00019d(p0, p1, p2);
				p1 += num4;
				this.f0017fd += num4;
				p2 -= num4;
				if (p2 == 0 || this.f0017fc == c000509.f0017f8)
				{
					goto IL_21B;
				}
				if (!this.f0017fe.m0007a7((this.f0017fc & c000509.f0017f1) != 0, (this.f0017fc & c000509.f0017f2) != 0))
				{
					if (this.f0017fc == c000509.f0017f5)
					{
						break;
					}
					if (this.f0017fc == c000509.f0017f6)
					{
						if (this.f0017fa != c000509.f0017ee)
						{
							for (int i = 8 + (-this.f0017e8.p000396 & 7); i > 0; i -= 10)
							{
								this.f0017e8.m000d49(2, 10);
							}
						}
						this.f0017fc = c000509.f0017f5;
					}
					else if (this.f0017fc == c000509.f0017f7)
					{
						this.f0017e8.m000d48();
						if (!this.f0017fb)
						{
							int p4 = this.f0017fe.p000398;
							this.f0017e8.m000d4a(p4 >> 16);
							this.f0017e8.m000d4a(p4 & 65535);
						}
						this.f0017fc = c000509.f0017f8;
					}
				}
			}
			return num - p2;
			IL_21B:
			return num - p2;
		}

		// Token: 0x06002A1B RID: 10779 RVA: 0x000ECB34 File Offset: 0x000EAD34
		public void m000d56(byte[] p0)
		{
			this.m000d56(p0, 0, p0.Length);
		}

		// Token: 0x06002A1C RID: 10780 RVA: 0x000ECB44 File Offset: 0x000EAD44
		public void m000d56(byte[] p0, int p1, int p2)
		{
			if (this.f0017fc != c000509.f0017f3)
			{
				throw new InvalidOperationException();
			}
			this.f0017fc = c000509.f0017f4;
			this.f0017fe.m000d56(p0, p1, p2);
		}

		// Token: 0x040021C1 RID: 8641
		public static int f0017eb = 9;

		// Token: 0x040021C2 RID: 8642
		public static int f0017ec = 1;

		// Token: 0x040021C3 RID: 8643
		public static int f0017ed = -1;

		// Token: 0x040021C4 RID: 8644
		public static int f0017ee = 0;

		// Token: 0x040021C5 RID: 8645
		public static int f0017ef = 8;

		// Token: 0x040021C6 RID: 8646
		private static int f0017f0 = 1;

		// Token: 0x040021C7 RID: 8647
		private static int f0017f1 = 4;

		// Token: 0x040021C8 RID: 8648
		private static int f0017f2 = 8;

		// Token: 0x040021C9 RID: 8649
		private static int f0017f3 = 0;

		// Token: 0x040021CA RID: 8650
		private static int f0017f4 = 1;

		// Token: 0x040021CB RID: 8651
		private static int f0017f5 = 16;

		// Token: 0x040021CC RID: 8652
		private static int f0017f6 = 20;

		// Token: 0x040021CD RID: 8653
		private static int f0017f7 = 28;

		// Token: 0x040021CE RID: 8654
		private static int f0017f8 = 30;

		// Token: 0x040021CF RID: 8655
		private static int f0017f9 = 127;

		// Token: 0x040021D0 RID: 8656
		private int f0017fa;

		// Token: 0x040021D1 RID: 8657
		private bool f0017fb;

		// Token: 0x040021D2 RID: 8658
		private int f0017fc;

		// Token: 0x040021D3 RID: 8659
		private int f0017fd;

		// Token: 0x040021D4 RID: 8660
		private c000504 f0017e8;

		// Token: 0x040021D5 RID: 8661
		private c000508 f0017fe;
	}
}
