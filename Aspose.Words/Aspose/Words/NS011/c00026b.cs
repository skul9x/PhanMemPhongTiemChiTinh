using System;
using Aspose.Words.NS014;

namespace Aspose.Words.NS011
{
	// Token: 0x02000126 RID: 294
	internal class c00026b
	{
		// Token: 0x06000BC8 RID: 3016 RVA: 0x000311E4 File Offset: 0x0002F3E4
		private c00026b()
		{
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x000311EC File Offset: 0x0002F3EC
		internal static void m0007eb(c0001be p0)
		{
			enum00023e enum00023e = enum00023e.f000b5f;
			object obj = p0.m0006ed(324);
			if (obj != null)
			{
				enum00023e = (enum00023e)obj;
				p0.m000071(324);
			}
			c0002a3[] array = (c0002a3[])p0.m0006ed(325);
			if (array == null || array.Length == 0)
			{
				return;
			}
			c0002a2[] array2 = (c0002a2[])p0.m0006ed(326);
			if (array2 != null && array2.Length > 0)
			{
				return;
			}
			switch (enum00023e)
			{
			case enum00023e.f000a4f:
				array2 = c00026b.m0007ec(array);
				break;
			case enum00023e.f000b5f:
				array2 = new c0002a2[]
				{
					new c0002a2(enum000186.f000792, 0),
					new c0002a2(enum000186.f000790, array.Length - 1),
					new c0002a2(enum000186.f000793, 1),
					new c0002a2(enum000186.f000794, 0)
				};
				break;
			case enum00023e.f000b60:
			{
				array2 = new c0002a2[3];
				array2[0] = new c0002a2(enum000186.f000792, 0);
				int segmentCount = (array.Length - 1) / 3;
				array2[1] = new c0002a2(enum000186.f000791, segmentCount);
				array2[2] = new c0002a2(enum000186.f000794, 0);
				break;
			}
			case enum00023e.f000b61:
			{
				array2 = new c0002a2[4];
				array2[0] = new c0002a2(enum000186.f000792, 0);
				int segmentCount2 = (array.Length - 1) / 3;
				array2[1] = new c0002a2(enum000186.f000791, segmentCount2);
				array2[2] = new c0002a2(enum000186.f000793, 1);
				array2[3] = new c0002a2(enum000186.f000794, 0);
				break;
			}
			default:
				array2 = c00026b.m0007ec(array);
				break;
			}
			p0.SetAttr(326, array2);
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x00031398 File Offset: 0x0002F598
		private static c0002a2[] m0007ec(c0002a3[] p0)
		{
			return new c0002a2[]
			{
				new c0002a2(enum000186.f000792, 0),
				new c0002a2(enum000186.f000790, p0.Length - 1),
				new c0002a2(enum000186.f000794, 0)
			};
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x000313EC File Offset: 0x0002F5EC
		internal static c0002a2 m0007ed(int p0)
		{
			c0002a2 result = default(c0002a2);
			int num = (p0 & 57344) >> 13;
			if (num == 5 || num == 6)
			{
				num = (p0 & 65280) >> 8;
				result.f000cda = (enum000186)num;
				result.f000cdb = (p0 & 255);
			}
			else
			{
				result.f000cda = (enum000186)num;
				result.f000cdb = (p0 & 8191);
			}
			return result;
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x00031450 File Offset: 0x0002F650
		internal static int m0007ee(c0002a2 p0)
		{
			int num;
			if (p0.f000cda >= enum000186.f000795)
			{
				num = p0.f000cdb;
				num |= (int)((int)p0.f000cda << 8);
			}
			else
			{
				num = p0.f000cdb;
				num |= (int)((int)p0.f000cda << 13);
			}
			return num;
		}

		// Token: 0x0400091F RID: 2335
		private const int f000bcc = 5;

		// Token: 0x04000920 RID: 2336
		private const int f000bcd = 6;
	}
}
