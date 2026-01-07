using System;
using System.Collections;
using Aspose.Words.NS019;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x02000543 RID: 1347
	internal class c0005c5
	{
		// Token: 0x060033A2 RID: 13218 RVA: 0x0011C4D0 File Offset: 0x0011A6D0
		internal c0005c5(c0005c4 tableLayout)
		{
			this.f00014e = new c0005c6(tableLayout);
		}

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x060033A4 RID: 13220 RVA: 0x0011C4F0 File Offset: 0x0011A6F0
		internal int p00034e
		{
			get
			{
				return this.f00014e.p00034e;
			}
		}

		// Token: 0x060033A5 RID: 13221 RVA: 0x0011C500 File Offset: 0x0011A700
		internal c0005c7 m000f31(int p0)
		{
			return this.f00014e.m000f31(p0);
		}

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x060033A6 RID: 13222 RVA: 0x0011C510 File Offset: 0x0011A710
		internal int p000422
		{
			get
			{
				return this.f00014e.f001ad5;
			}
		}

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x060033A7 RID: 13223 RVA: 0x0011C520 File Offset: 0x0011A720
		internal int p000423
		{
			get
			{
				return this.f00014e.f001ad4;
			}
		}

		// Token: 0x060033A8 RID: 13224 RVA: 0x0011C530 File Offset: 0x0011A730
		internal void m000fd6()
		{
			c0005c5.m000fd8(this.f00014e);
			c0005c5.m000fd9(this.f00014e);
			c0005c5.m000fda(this, this.f00014e);
			c0005c5.m000fdb(this.f00014e);
		}

		// Token: 0x060033A9 RID: 13225 RVA: 0x0011C560 File Offset: 0x0011A760
		internal void m000fd7()
		{
			c0005c5.m000fd8(this.f00014e);
			c0005c5.m000fd9(this.f00014e);
			c0005c5.m000fda(this, this.f00014e);
		}

		// Token: 0x060033AA RID: 13226 RVA: 0x0011C584 File Offset: 0x0011A784
		private static void m000fd8(c0005c6 p0)
		{
			p0.f001ad6 = new ArrayList();
			bool flag = true;
			for (int i = 0; i < p0.p00034e; i++)
			{
				c0005c7 c0005c = p0.m000f31(i);
				c0005c9 c0005c2 = null;
				c0005c9 c0005c3 = null;
				for (int j = 0; j < p0.p000466; j++)
				{
					c0005c9 c0005c4 = p0.m000fe3(j, -i);
					if (c0005c4 != null && !c0005c4.f001adc)
					{
						c0005c.f001ad5 = Math.Max(c0005c.f001ad5, 20);
						c0005c.f001ad4 = Math.Max(c0005c.f001ad4, 20);
						if (1 >= c0005c4.f001138)
						{
							c0005c.f001ad5 = Math.Max(c0005c4.f001ad5, c0005c.f001ad5);
							if (c0005c4.f001ad4 > c0005c.f001ad4)
							{
								c0005c.f001ad4 = c0005c4.f001ad4;
								c0005c3 = c0005c4;
							}
							c000602 f001ad = c0005c4.f001ad2;
							if (f001ad.p0004a5 > 31680)
							{
								f001ad = c000602.m001086(31680);
							}
							if (0 > f001ad.p0004a5)
							{
								f001ad = c000602.p00049f;
							}
							switch (f001ad.p00000a)
							{
							case enum0001bb.f000922:
								p0.f00014c = true;
								if (0 < f001ad.p0004a5 && (!c0005c.f001ad2.p000106 || f001ad.p0004a5 > c0005c.f001ad2.p0004a5))
								{
									c0005c.f001ad2 = f001ad;
								}
								break;
							case enum0001bb.f000923:
								if (0 < f001ad.p0004a5 && c0005c.f001ad2.p00000a != enum0001bb.f000922)
								{
									int num = Math.Max(f001ad.p0004a5, Math.Max(c0005c4.f001add / 2, c0005c4.f0011c7) + Math.Max(c0005c4.f001ade / 2, c0005c4.f0011da));
									if (!c0005c.f001ad2.p000105 || num > c0005c.f001ad2.p0004a5 || (num == c0005c.f001ad2.p0004a5 && c0005c3 == c0005c4))
									{
										c0005c.f001ad2 = c000602.m001086(num);
										c0005c2 = c0005c4;
									}
								}
								break;
							}
						}
						else
						{
							p0.f001ad6.Add(c0005c4);
						}
					}
				}
				if (c0005c.f001ad2.p000105 && c0005c.f001ad2.p0004a5 < c0005c.f001ad4 && c0005c2 != c0005c3)
				{
					c0005c.f001ad2 = c000602.p00049f;
				}
				c0005c.f001ad4 = Math.Max(c0005c.f001ad4, c0005c.f001ad5);
				if (c0005c.f001ad2.p000105 && c0005c.f001ad2.p0004a5 > c0005c.f001ad4)
				{
					c0005c.f001ad4 = c0005c.f001ad2.p0004a5;
				}
				if (!c0005c.f001ad2.p000105 || 0 >= c0005c.f001ad2.p0004a5)
				{
					flag = false;
				}
			}
			if (flag)
			{
				for (int k = 0; k < p0.p00034e; k++)
				{
					c0005c7 c0005c5 = p0.m000f31(k);
					c0005c5.f001ad4 = Math.Max(c0005c5.f001ad4, c0005c5.f001ad2.p0004a3);
					c0005c5.f001ad4 = Math.Max(c0005c5.f001ad4, c0005c5.f001ad5);
				}
			}
		}

		// Token: 0x060033AB RID: 13227 RVA: 0x0011C890 File Offset: 0x0011AA90
		private static void m000fd9(c0005c6 p0)
		{
			int val = 0;
			c0005c5.m000fe1(p0);
			p0.f001ad6.Sort();
			for (int i = 0; i < p0.f001ad6.Count; i++)
			{
				c0005c9 c0005c = p0.f001ad6[i] as c0005c9;
				if (c0005c.f001ad2.p0004a5 == 0)
				{
					c0005c.f001ad2 = c000602.p00049f;
				}
				int f001adb = c0005c.f001adb;
				int num = f001adb + c0005c.f001138;
				int p;
				int num2;
				int num3;
				int num4;
				int num5;
				int p2;
				bool flag;
				bool p3;
				bool flag2;
				c0005c5.m000fe0(p0, c0005c, out p, out num2, out num3, out num4, out num5, out p2, out flag, out p3, out flag2);
				if (c0005c.f001ad2.p000106)
				{
					c0005c5.m000fdf(p0, c0005c, f001adb, num, num4, num2, p3, p2, ref val);
				}
				if (flag)
				{
					c0005c5.m000fdd(p0, f001adb, num, p, num3, num5);
				}
				else if (flag2)
				{
					c0005c5.m000fde(p0, f001adb, num, p, num2, num3, num5);
				}
				if (c0005c.f001ad2.p000106)
				{
					for (int j = f001adb; j < num; j++)
					{
						p0.m000f31(j).m000fe8();
					}
				}
				else if (num4 > num2)
				{
					int num6 = f001adb;
					while (num2 >= 0 && num6 < num)
					{
						c0005c7 c0005c2 = p0.m000f31(num6);
						int num7 = Math.Max(c0005c2.f001ad9, (int)((num2 != 0) ? ((float)num4 * (float)c0005c2.f001ad9 / (float)num2) : ((float)num4)));
						num2 -= c0005c2.f001ad9;
						num4 -= num7;
						c0005c2.f001ad9 = num7;
						num6++;
					}
				}
			}
			p0.f001ad4 = Math.Min(val, 31680);
		}

		// Token: 0x060033AC RID: 13228 RVA: 0x0011CA14 File Offset: 0x0011AC14
		private static void m000fda(c0005c5 p0, c0005c6 p1)
		{
			int f001ad = p1.f001ad4;
			p1.f001ad4 = (p1.f001ad5 = 0);
			int num = 0;
			int num2 = 0;
			bool flag = false;
			int num3 = 50;
			int num4 = 100 * num3;
			for (int i = 0; i < p1.p00034e; i++)
			{
				c0005c7 c0005c = p1.m000f31(i);
				p1.f001ad5 += c0005c.f001ad8;
				p1.f001ad4 += c0005c.f001ad9;
				if (flag)
				{
					if (c0005c.f001ada.p000106)
					{
						int num5 = Math.Min(c0005c.f001ada.p0004a5, num4);
						int val = (int)((double)c0005c.f001ad9 * 100.0 * (double)num3 / (double)Math.Max(num5, 1));
						num = Math.Max(val, num);
						num4 -= num5;
					}
					else
					{
						num2 += c0005c.f001ad9;
					}
				}
			}
			if (flag)
			{
				num2 = (int)((double)num2 * 100.0 * (double)num3 / (double)Math.Max(num4, 1));
				num2 = Math.Min(num2, 31680);
				num = Math.Min(num, 31680);
				p1.f001ad4 = Math.Max(p1.f001ad4, num2);
				p1.f001ad4 = Math.Max(p1.f001ad4, num);
			}
			p1.f001ad4 = Math.Max(p1.f001ad4, f001ad);
			int f001ad2 = p1.f001ad3;
			p1.f001ad5 += f001ad2;
			p1.f001ad4 += f001ad2;
			c000602 f001ad3 = p1.f001ad2;
			if (f001ad3.p000105 && f001ad3.p0004a5 > 0)
			{
				p1.f001ad5 = Math.Max(p1.f001ad5, f001ad3.p0004a5);
				p1.f001ad4 = p1.f001ad5;
			}
		}

		// Token: 0x060033AD RID: 13229 RVA: 0x0011CBD0 File Offset: 0x0011ADD0
		private static void m000fdb(c0005c6 p0)
		{
			int p = p0.m000fe5(p0.f001ad5, p0.f001ad4);
			c0005c5.m000fe2(p0, p0.f00014c, p);
			for (int i = 0; i < p0.p000466; i++)
			{
				for (int j = 0; j < p0.p00034e; j++)
				{
					c0005c9 c0005c = p0.m000fe3(i, -j);
					if (c0005c != null)
					{
						int f000a = Math.Min(c0005c5.m000fdc(p0, c0005c), 31680);
						c0005c.f000a46 = f000a;
					}
				}
			}
		}

		// Token: 0x060033AE RID: 13230 RVA: 0x0011CC48 File Offset: 0x0011AE48
		private static int m000fdc(c0005c6 p0, c0005c9 p1)
		{
			if (1 >= p1.f001138)
			{
				return p0.m000f31(p1.f001adb).f000a46;
			}
			int num = 0;
			for (int i = 0; i < p1.f001138; i++)
			{
				num += p0.m000f31(p1.f001adb + i).f000a46;
			}
			return num;
		}

		// Token: 0x060033AF RID: 13231 RVA: 0x0011CC9C File Offset: 0x0011AE9C
		private static void m000fdd(c0005c6 p0, int p1, int p2, int p3, int p4, int p5)
		{
			if (p4 > p3)
			{
				int num = p1;
				while (p5 > 0 && num < p2)
				{
					c0005c7 c0005c = p0.m000f31(num);
					int num2 = Math.Max(c0005c.f001ad8, p4 * c0005c.f001ad2.p0004a5 / p5);
					p5 -= c0005c.f001ad2.p0004a5;
					p4 -= num2;
					c0005c.f001ad8 = num2;
					num++;
				}
			}
		}

		// Token: 0x060033B0 RID: 13232 RVA: 0x0011CD04 File Offset: 0x0011AF04
		private static void m000fde(c0005c6 p0, int p1, int p2, int p3, int p4, int p5, int p6)
		{
			if (p5 > p3)
			{
				int num = p1;
				while (p4 >= 0 && num < p2)
				{
					c0005c7 c0005c = p0.m000f31(num);
					if (c0005c.f001ad2.p000105)
					{
						if (p6 > p5)
						{
							break;
						}
						int num2 = Math.Max(c0005c.f001ad8, c0005c.f001ad2.p0004a5);
						p6 -= c0005c.f001ad2.p0004a5;
						p3 -= c0005c.f001ad8;
						p4 -= c0005c.f001ad9;
						p5 -= num2;
						c0005c.f001ad8 = num2;
					}
					num++;
				}
				int num3 = p1;
				while (num3 < p2 && 0 <= p4 && p3 < p5)
				{
					c0005c7 c0005c = p0.m000f31(num3);
					if (!c0005c.f001ad2.p000105)
					{
						if (p5 < p6)
						{
							return;
						}
						int num2 = Math.Max(c0005c.f001ad8, (int)((p4 != 0) ? ((float)p5 * (float)c0005c.f001ad9 / (float)p4) : ((float)p5)));
						num2 = Math.Min(c0005c.f001ad8 + (p5 - p3), num2);
						p4 -= c0005c.f001ad9;
						p3 -= c0005c.f001ad8;
						p5 -= num2;
						c0005c.f001ad8 = num2;
					}
					num3++;
				}
			}
		}

		// Token: 0x060033B1 RID: 13233 RVA: 0x0011CE20 File Offset: 0x0011B020
		private static void m000fdf(c0005c6 p0, c0005c9 p1, int p2, int p3, int p4, int p5, bool p6, int p7, ref int p8)
		{
			if (p7 > p1.f001ad2.p0004a5 || p6)
			{
				p1.f001ad2 = c000602.p00049f;
				return;
			}
			int num = Math.Max(p5, p4);
			p8 = Math.Max(p8, (int)Math.Ceiling((double)((float)num * 100f * (float)c0005c5.f001ad1 / (float)p1.f001ad2.p0004a5)));
			int num2 = p1.f001ad2.p0004a5 - p7;
			int num3 = 0;
			for (int i = p2; i < p3; i++)
			{
				c0005c7 c0005c = p0.m000f31(i);
				if (!c0005c.f001ada.p000106)
				{
					num3 += c0005c.f001ad9;
				}
			}
			int num4 = p2;
			while (num4 < p3 && num3 > 0)
			{
				c0005c7 c0005c2 = p0.m000f31(num4);
				if (!c0005c2.f001ada.p000106)
				{
					int num5 = (int)((float)num2 * (float)c0005c2.f001ad9 / (float)num3);
					num3 -= c0005c2.f001ad9;
					num2 -= num5;
					if (num5 > 0)
					{
						c0005c2.f001ada = c000602.m001087(num5, enum0001bb.f000922);
					}
					else
					{
						c0005c2.f001ada = c000602.p00049f;
					}
				}
				num4++;
			}
		}

		// Token: 0x060033B2 RID: 13234 RVA: 0x0011CF30 File Offset: 0x0011B130
		private static void m000fe0(c0005c6 p0, c0005c9 p1, out int p2, out int p3, out int p4, out int p5, out int p6, out int p7, out bool p8, out bool p9, out bool p10)
		{
			p2 = 0;
			p3 = 0;
			p6 = 0;
			p7 = 0;
			p9 = true;
			p8 = true;
			p10 = false;
			int num = 0;
			p4 = p1.f001ad5 + num;
			p5 = p1.f001ad4 + num;
			int p00034e = p0.p00034e;
			int num2 = p1.f001adb;
			int num3 = p1.f001138;
			while (num2 < p00034e && num3 > 0)
			{
				c0005c7 c0005c = p0.m000f31(num2);
				switch (c0005c.f001ad2.p00000a)
				{
				case enum0001bb.f0000e3:
					p10 = true;
					goto IL_BD;
				case enum0001bb.f000922:
					p7 += c0005c.f001ad2.p0004a5;
					p8 = false;
					break;
				case enum0001bb.f000923:
					if (c0005c.f001ad2.p0004a5 <= 0)
					{
						goto IL_BD;
					}
					p6 += c0005c.f001ad2.p0004a5;
					p9 = false;
					break;
				default:
					goto IL_BD;
				}
				IL_F3:
				num3--;
				p2 += c0005c.f001ad8;
				p3 += c0005c.f001ad9;
				num2++;
				p4 -= num;
				p5 -= num;
				continue;
				IL_BD:
				if (!c0005c.f001ada.p000106)
				{
					c0005c.f001ada = c000602.p00049f;
					p9 = false;
				}
				else
				{
					p7 += c0005c.f001ada.p0004a5;
				}
				p8 = false;
				goto IL_F3;
			}
		}

		// Token: 0x060033B3 RID: 13235 RVA: 0x0011D06C File Offset: 0x0011B26C
		private static void m000fe1(c0005c6 p0)
		{
			int p00034e = p0.p00034e;
			for (int i = 0; i < p00034e; i++)
			{
				c0005c7 c0005c = p0.m000f31(i);
				c0005c.f001ada = c0005c.f001ad2;
				c0005c.f001ad8 = c0005c.f001ad5;
				c0005c.f001ad9 = c0005c.f001ad4;
			}
		}

		// Token: 0x060033B4 RID: 13236 RVA: 0x0011D0B8 File Offset: 0x0011B2B8
		internal static void m000fe2(c0005c6 p0, bool p1, int p2)
		{
			int num;
			int num2;
			int num3;
			int num4;
			int p3;
			int p4;
			int num5;
			int num6;
			c0005c5.m000107(p0, p2, out num, out num2, out num3, out num4, out p3, out p4, out num5, out num6);
			if (0 < num && 0 < num4)
			{
				c0005c5.m000108(p0, p2, ref num);
			}
			if (0 < num)
			{
				c0005c5.m000109(p0, ref num);
			}
			if (0 < num && 0 < num2)
			{
				c0005c5.m00010a(p0, ref num, p3, p4);
			}
			if (0 < num && p1 && 5000f > (float)num6)
			{
				c0005c5.m00010b(p0, ref num, ref num6);
			}
			if (0 < num && 0 < num3)
			{
				c0005c5.m00010c(p0, ref num, ref num5);
			}
			if (0 < num)
			{
				c0005c5.m00010d(p0, ref num);
			}
			if (0 > num)
			{
				c0005c5.m00010e(p0, ref num);
			}
			if (0 > num)
			{
				c0005c5.m00010f(p0, ref num);
			}
			if (0 > num)
			{
				c0005c5.m000110(p0, ref num);
			}
		}

		// Token: 0x060033B5 RID: 13237 RVA: 0x0011D16C File Offset: 0x0011B36C
		internal static void m000107(c0005c6 p0, int p1, out int p2, out int p3, out int p4, out int p5, out int p6, out int p7, out int p8, out int p9)
		{
			p2 = p1 - p0.f001ad3;
			p3 = 0;
			p4 = 0;
			p5 = 0;
			p6 = 0;
			p7 = 0;
			p8 = 0;
			p9 = 0;
			for (int i = 0; i < p0.p00034e; i++)
			{
				c0005c7 c0005c = p0.m000f31(i);
				c0005c.f001ad9 = Math.Max(c0005c.f001ad9, c0005c.f001ad8);
				c0005c.f000a46 = c0005c.f001ad8;
				p2 -= c0005c.f001ad8;
				switch (c0005c.f001ada.p00000a)
				{
				case enum0001bb.f0000e3:
					p3++;
					p6 += c0005c.f001ad8;
					p7 += c0005c.f001ad9;
					break;
				case enum0001bb.f000922:
					p5++;
					p9 += c0005c.f001ada.p0004a5;
					break;
				case enum0001bb.f000923:
					p4++;
					p8 += c0005c.f001ad9;
					break;
				}
			}
		}

		// Token: 0x060033B6 RID: 13238 RVA: 0x0011D25C File Offset: 0x0011B45C
		internal static void m000108(c0005c6 p0, int p1, ref int p2)
		{
			int num = p1 - p0.f001ad3;
			for (int i = 0; i < p0.p00034e; i++)
			{
				c0005c7 c0005c = p0.m000f31(i);
				if (c0005c.f001ada.p000106)
				{
					int num2 = Math.Max(c0005c.f001ad8, (int)(c0005c.f001ada.p0004a4 * (float)num / 100f));
					p2 += c0005c.f000a46 - num2;
					c0005c.f000a46 = num2;
				}
			}
		}

		// Token: 0x060033B7 RID: 13239 RVA: 0x0011D2D0 File Offset: 0x0011B4D0
		internal static void m000109(c0005c6 p0, ref int p1)
		{
			for (int i = 0; i < p0.p00034e; i++)
			{
				c0005c7 c0005c = p0.m000f31(i);
				if (c0005c.f001ada.p000105 && c0005c.f001ada.p0004a3 > c0005c.f000a46)
				{
					p1 += c0005c.f000a46 - c0005c.f001ada.p0004a3;
					c0005c.f000a46 = c0005c.f001ada.p0004a3;
				}
			}
		}

		// Token: 0x060033B8 RID: 13240 RVA: 0x0011D340 File Offset: 0x0011B540
		internal static void m00010a(c0005c6 p0, ref int p1, int p2, int p3)
		{
			p1 += p2;
			for (int i = 0; i < p0.p00034e; i++)
			{
				c0005c7 c0005c = p0.m000f31(i);
				if (c0005c.f001ada.p0004a0 && p3 != 0)
				{
					int num = Math.Max(c0005c.f000a46, p1 * c0005c.f001ad9 / p3);
					p1 -= num;
					p3 -= c0005c.f001ad4;
					c0005c.f000a46 = num;
				}
			}
		}

		// Token: 0x060033B9 RID: 13241 RVA: 0x0011D3AC File Offset: 0x0011B5AC
		internal static void m00010b(c0005c6 p0, ref int p1, ref int p2)
		{
			for (int i = 0; i < p0.p00034e; i++)
			{
				c0005c7 c0005c = p0.m000f31(i);
				if (c0005c.f001ada.p000106)
				{
					int num = p1 * c0005c.f001ada.p0004a5 / p2;
					p1 -= num;
					p2 -= c0005c.f001ada.p0004a5;
					c0005c.f000a46 += num;
					if (p1 == 0)
					{
						break;
					}
					if (p2 == 0)
					{
						return;
					}
				}
			}
		}

		// Token: 0x060033BA RID: 13242 RVA: 0x0011D420 File Offset: 0x0011B620
		internal static void m00010c(c0005c6 p0, ref int p1, ref int p2)
		{
			for (int i = 0; i < p0.p00034e; i++)
			{
				c0005c7 c0005c = p0.m000f31(i);
				if (c0005c.f001ada.p000105)
				{
					int num = p1 * c0005c.f001ad9 / p2;
					p1 -= num;
					p2 -= c0005c.f001ad9;
					c0005c.f000a46 += num;
				}
			}
		}

		// Token: 0x060033BB RID: 13243 RVA: 0x0011D480 File Offset: 0x0011B680
		internal static void m00010d(c0005c6 p0, ref int p1)
		{
			int num = p0.p00034e;
			int p2 = num;
			while (0 < p2--)
			{
				int num2 = p1 / num;
				p1 -= num2;
				num--;
				p0.m000f31(p2).f000a46 += num2;
			}
		}

		// Token: 0x060033BC RID: 13244 RVA: 0x0011D4C4 File Offset: 0x0011B6C4
		internal static void m00010e(c0005c6 p0, ref int p1)
		{
			int num = 0;
			for (int i = p0.p00034e - 1; i >= 0; i--)
			{
				c0005c7 c0005c = p0.m000f31(i);
				if (c0005c.f001ada.p0004a0)
				{
					num += c0005c.f000a46 - c0005c.f001ad8;
				}
			}
			int num2 = p0.p00034e - 1;
			while (num2 >= 0 && num > 0)
			{
				c0005c7 c0005c2 = p0.m000f31(num2);
				if (c0005c2.f001ada.p0004a0)
				{
					int num3 = c0005c2.f000a46 - c0005c2.f001ad8;
					int num4 = p1 * num3 / num;
					c0005c2.f000a46 += num4;
					p1 -= num4;
					num -= num3;
					if (p1 >= 0)
					{
						return;
					}
				}
				num2--;
			}
		}

		// Token: 0x060033BD RID: 13245 RVA: 0x0011D578 File Offset: 0x0011B778
		internal static void m00010f(c0005c6 p0, ref int p1)
		{
			int num = 0;
			for (int i = p0.p00034e - 1; i >= 0; i--)
			{
				c0005c7 c0005c = p0.m000f31(i);
				if (c0005c.f001ada.p000105)
				{
					num += c0005c.f000a46 - c0005c.f001ad8;
				}
			}
			int num2 = p0.p00034e - 1;
			while (num2 >= 0 && num > 0)
			{
				c0005c7 c0005c2 = p0.m000f31(num2);
				if (c0005c2.f001ada.p000105)
				{
					int num3 = c0005c2.f000a46 - c0005c2.f001ad8;
					int num4 = p1 * num3 / num;
					c0005c2.f000a46 += num4;
					p1 -= num4;
					num -= num3;
					if (p1 >= 0)
					{
						return;
					}
				}
				num2--;
			}
		}

		// Token: 0x060033BE RID: 13246 RVA: 0x0011D62C File Offset: 0x0011B82C
		internal static void m000110(c0005c6 p0, ref int p1)
		{
			int num = 0;
			for (int i = p0.p00034e - 1; i >= 0; i--)
			{
				c0005c7 c0005c = p0.m000f31(i);
				if (c0005c.f001ada.p000106)
				{
					num += c0005c.f000a46 - c0005c.f001ad8;
				}
			}
			int num2 = p0.p00034e - 1;
			while (num2 >= 0 && num > 0)
			{
				c0005c7 c0005c2 = p0.m000f31(num2);
				if (c0005c2.f001ada.p000106)
				{
					int num3 = c0005c2.f000a46 - c0005c2.f001ad8;
					int num4 = p1 * num3 / num;
					c0005c2.f000a46 += num4;
					p1 -= num4;
					num -= num3;
					if (p1 >= 0)
					{
						return;
					}
				}
				num2--;
			}
		}

		// Token: 0x040026B6 RID: 9910
		internal const int f001acf = 20;

		// Token: 0x040026B7 RID: 9911
		internal const int f001ad0 = 31680;

		// Token: 0x040026B8 RID: 9912
		private static readonly int f001ad1 = 50;

		// Token: 0x040026B9 RID: 9913
		internal c0005c6 f00014e;
	}
}
