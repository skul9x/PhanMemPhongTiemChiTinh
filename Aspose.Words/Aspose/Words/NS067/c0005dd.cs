using System;

namespace Aspose.Words.NS067
{
	// Token: 0x0200055B RID: 1371
	internal class c0005dd
	{
		// Token: 0x060034EE RID: 13550 RVA: 0x00122484 File Offset: 0x00120684
		private c0005dd()
		{
		}

		// Token: 0x060034EF RID: 13551 RVA: 0x0012248C File Offset: 0x0012068C
		internal static void m00103a(c0005a6 p0, c000585 p1)
		{
			if (!p0.p0003f7)
			{
				return;
			}
			c0005dd.m001041(p0);
			if (p0.p00003f)
			{
				p0.p0003f7 = false;
				return;
			}
			c0005d4 c0005d = c0005dd.m001044(p0, p1);
			if (c0005d.p000480)
			{
				c0005d.p0003ee = int.MinValue;
				c0005d.p0000b3 = int.MinValue;
				c0005d = c0005dd.m00103c(c0005d, new c0005de());
			}
			bool flag = c0005d != null && !c0005d.p00047e;
			if (flag && c0005dd.m00103b(p0, p1))
			{
				flag = false;
			}
			if (c0005d == null || c0005d.p00047e || flag)
			{
				p0.p0003f7 = false;
				if (c0005d != null)
				{
					c000585 p0003e = c0005d.p000212.p0003e8;
					if (p0003e != null && !p0003e.p0003fd && (p0003e.p00022b.p000443 == SectionStart.EvenPage || p0003e.p00022b.p000443 == SectionStart.OddPage))
					{
						p0003e.p000436.m000f36();
					}
				}
			}
		}

		// Token: 0x060034F0 RID: 13552 RVA: 0x00122560 File Offset: 0x00120760
		private static bool m00103b(c0005a6 p0, c000585 p1)
		{
			while ((p1 = p1.p0003e8) != null && p1.p000436 == p0)
			{
				if (p1.p0003fd)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060034F1 RID: 13553 RVA: 0x00122584 File Offset: 0x00120784
		internal static c0005d4 m00103c(c0005d4 p0, c0005de p1)
		{
			c0005d4 c0005d = p0;
			for (;;)
			{
				c0005d = c0005df.m000f52(c0005d);
				if (c0005d == null || c0005dd.m00103d(c0005d))
				{
					break;
				}
				c0005d = c0005d.p0003e8;
			}
			if (c0005d == null)
			{
				return null;
			}
			p0 = p1.m001045(c0005d.f000a2e);
			c0005d4 c0005d2 = p0.m001021(true);
			if (c0005d2 != null && c0005d2.p000212 != p0.p000212 && c0005d2.p000288 == p0.p000288)
			{
				c0005dd.m001040(c0005d2);
			}
			c0005dd.m00103f(p0);
			return p0;
		}

		// Token: 0x060034F2 RID: 13554 RVA: 0x001225F8 File Offset: 0x001207F8
		internal static bool m00103d(c0005d4 p0)
		{
			if (p0.p000474)
			{
				return true;
			}
			if (!c0005dd.m00103e(p0))
			{
				return false;
			}
			while ((p0 = p0.p0003e8) != null)
			{
				p0.p0003f7 = false;
				if (p0.p000474)
				{
					break;
				}
			}
			return true;
		}

		// Token: 0x060034F3 RID: 13555 RVA: 0x0012262C File Offset: 0x0012082C
		internal static bool m00103e(c0005d4 p0)
		{
			if (p0.p00003f)
			{
				return false;
			}
			if (enum000580.f000f32 != p0.p0003fc.p0003e7)
			{
				return false;
			}
			c0005a0 c0005a = (c0005a0)p0.p0003fc;
			c00057a p00042f = c0005a.p00042f;
			return p00042f.p0003f4 || p00042f.p000238.p00040c;
		}

		// Token: 0x060034F4 RID: 13556 RVA: 0x00122680 File Offset: 0x00120880
		internal static void m00103f(c0005d4 p0)
		{
			if (!p0.p00047e || !p0.p000479)
			{
				return;
			}
			if (p0.p000212.p0003ec)
			{
				return;
			}
			c000585 p0003e = p0.p000212.p0003e8;
			if (!p0003e.p000679)
			{
				return;
			}
			int num = p0.p000288.p000307 - p0.p000174;
			c000584 p0003fb = p0003e.p000614.p0003fb;
			if (!p0003e.p000614.p0003f7)
			{
				int num2 = (enum000580.f000f32 == p0003fb.p0003e7) ? p0003fb.p0003ef : ((c0005ce)p0003fb).p000472;
				if (num2 > num)
				{
					return;
				}
			}
			c0005d4[] array = c0005dd.m001042(p0);
			p0003fb.m000f2d(array[0]);
		}

		// Token: 0x060034F5 RID: 13557 RVA: 0x00122724 File Offset: 0x00120924
		internal static void m001040(c0005d4 p0)
		{
			if (p0.p0003f7)
			{
				return;
			}
			bool flag = false;
			if (p0.p00047d && p0.p0003ee != 0)
			{
				flag = true;
			}
			if (p0.p00047e && p0.p000174 != p0.p000288.p000307)
			{
				flag = true;
			}
			if (!flag && !p0.p00047d)
			{
				c0005d4 c0005d = p0.m001022(true);
				if (c0005d.p000174 != p0.p0003ee)
				{
					flag = true;
				}
			}
			if (flag)
			{
				p0.m000f36();
			}
		}

		// Token: 0x060034F6 RID: 13558 RVA: 0x00122798 File Offset: 0x00120998
		private static void m001041(c0005a6 p0)
		{
			if (p0.p00003f)
			{
				p0.p000017 = new c0005a7(null);
				p0.p000017.p0003ed = 0;
				p0.p000017.p0003ee = 0;
				p0.p00043c = new c0005a7(null);
				p0.p00043c.p0003ed = 0;
				p0.p00043c.p0003ee = 0;
				return;
			}
			if (p0.p000017 == null)
			{
				c0005ad c0005ad = c0005ba.m000fc1(p0, true);
				if (c0005ad != null)
				{
					while (c0005ad.m000f46())
					{
					}
					p0.p000017 = new c0005a7(c0005ad.p0003fb);
					p0.p000017.p0003ed = p0.p000017.f001a9c.p0003ed;
					p0.p000017.p0003ee = p0.p000017.f001a9c.p0003ee;
				}
				else
				{
					p0.p000017 = new c0005a7(null);
					p0.p000017.p0003ed = 0;
					p0.p000017.p0003ee = 0;
				}
			}
			if (!p0.p00043b && p0.p000017.f001a9c.p0003f7)
			{
				while (p0.p000017.f001a9c.f000a35.m000f4c(enum000582.f000f2a).m000f46())
				{
				}
			}
			if (p0.p00043c == null)
			{
				c0005ad c0005ad2 = c0005ba.m000fc1(p0, false);
				if (c0005ad2 != null)
				{
					while (c0005ad2.m000f46())
					{
					}
					p0.p00043c = new c0005a7(c0005ad2.p0003fb);
					p0.p00043c.p0003ed = p0.p00043c.f001a9c.p0003ed;
					p0.p00043c.p0003ee = p0.p00043c.f001a9c.p0003ee;
				}
				else
				{
					p0.p00043c = new c0005a7(null);
					p0.p00043c.p0003ed = 0;
					p0.p00043c.p0003ee = 0;
				}
			}
			if (!p0.p00043d && p0.p00043c.f001a9c.p0003f7)
			{
				while (p0.p00043c.f001a9c.f000a35.m000f4c(enum000582.f000f2a).m000f46())
				{
				}
			}
		}

		// Token: 0x060034F7 RID: 13559 RVA: 0x0012297C File Offset: 0x00120B7C
		internal static c0005d4[] m001042(c0005d4 p0)
		{
			c000585 p0003e = p0.p000212.p0003e8;
			c0005d4[] array = c0005e1.m00105b(p0003e.p000614);
			for (int i = 0; i < array.Length; i++)
			{
				array[i].p000212 = p0003e;
				array[i].p000288 = p0.p000288;
				if (i > 0)
				{
					array[i].p00020b = array[i - 1];
				}
				if (i < array.Length - 1)
				{
					array[i].p0003e8 = array[i + 1];
				}
			}
			array[array.Length - 1].p0003e8 = p0003e.p000614;
			p0003e.p000614.p00020b = array[array.Length - 1];
			p0.p000288.p0003fc = array[array.Length - 1];
			p0003e.p000614 = array[0];
			p0003e.p000436 = array[0].p000288;
			return array;
		}

		// Token: 0x060034F8 RID: 13560 RVA: 0x00122A3C File Offset: 0x00120C3C
		internal static int[] m001043(c0005d4 p0)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060034F9 RID: 13561 RVA: 0x00122A44 File Offset: 0x00120C44
		internal static c0005d4 m001044(c0005a6 p0, c000585 p1)
		{
			c0005d4 result;
			if (p1 == p0.p00043e.p000212)
			{
				result = p0.p00043e;
			}
			else
			{
				result = p1.p000614;
			}
			return result;
		}
	}
}
