using System;
using System.Collections.Generic;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS034;
using Aspose.Words.NS037;

namespace Aspose.Words.NS015
{
	// Token: 0x0200023C RID: 572
	internal class c000163
	{
		// Token: 0x06001394 RID: 5012 RVA: 0x0004F888 File Offset: 0x0004DA88
		private c000163()
		{
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x0004F890 File Offset: 0x0004DA90
		internal static void m00001a(c0000d6 p0, bool p1)
		{
			c0000dc p00008b = p0.p00008b;
			string p0001e = p00008b.p0001e3;
			c00015a c00015a = c000163.m00048c(p00008b.m00087e("family", null));
			c000163.m000389(p0, c00015a);
			c000163.m00048b(c00015a);
			while (p00008b.m000238(p0001e))
			{
				string p0001e2;
				switch (p0001e2 = p00008b.p0001e3)
				{
				case "text-properties":
				{
					c000156 c = (c000156)c00015a;
					c0001fe c0001fe = c000129.m00001a(p0, (c000156)c00015a);
					if (c0001fe.p000006 > 0)
					{
						c.p00017e = c0001fe;
						continue;
					}
					continue;
				}
				case "paragraph-properties":
					c00012a.m00001a(p0, (c00015e)c00015a);
					continue;
				case "section-properties":
					c000128.m00001a(p0, (c000164)c00015a);
					continue;
				case "table-properties":
					c00012f.m0003a5(p0, (c000160)c00015a);
					continue;
				case "table-column-properties":
					c00012f.m0003a8(p0, (c000169)c00015a);
					continue;
				case "table-row-properties":
					c00012f.m0003a6(p0, (c00016a)c00015a);
					continue;
				case "table-cell-properties":
					c00012f.m0003a7(p0, (c000168)c00015a);
					continue;
				case "graphic-properties":
					c000130.m00001a(p0, (c000166)c00015a);
					continue;
				case "ruby-properties":
					c00012e.m00001a(p0, (c000162)c00015a);
					continue;
				case "drawing-page-properties":
					c00012c.m00001a(p0, (c000167)c00015a);
					continue;
				case "chart-properties":
					c00012d.m00001a(p0, (c000148)c00015a);
					continue;
				}
				p00008b.m00087d();
			}
			p0.p00008c.m000063(c00015a, p0.p000091, p1);
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x0004FAB4 File Offset: 0x0004DCB4
		private static void m00048b(c00015a p0)
		{
			if (c0001c3.m00064e(p0.p0000a1))
			{
				string p = c000159.m00046e(p0.p0000a1);
				StyleIdentifier styleIdentifier = c0001b3.m0005e2(p);
				if (p0 is c00015e && !c0001c3.m00064e(p0.p0000d6) && p0.p0000a1 != "Standard" && p0.p0000a1 != "No_20_List" && (styleIdentifier < StyleIdentifier.Heading1 || styleIdentifier > StyleIdentifier.Heading9))
				{
					p0.p0000d6 = "Standard";
				}
			}
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x0004FB30 File Offset: 0x0004DD30
		private static c00015a m00048c(string p0)
		{
			if (p0 != null)
			{
				if (c000341.f00128a == null)
				{
					c000341.f00128a = new Dictionary<string, int>(12)
					{
						{
							"text",
							0
						},
						{
							"paragraph",
							1
						},
						{
							"section",
							2
						},
						{
							"ruby",
							3
						},
						{
							"table",
							4
						},
						{
							"table-column",
							5
						},
						{
							"table-row",
							6
						},
						{
							"table-cell",
							7
						},
						{
							"graphic",
							8
						},
						{
							"presentation",
							9
						},
						{
							"drawing-page",
							10
						},
						{
							"chart",
							11
						}
					};
				}
				int num;
				if (c000341.f00128a.TryGetValue(p0, out num))
				{
					c00015a result;
					switch (num)
					{
					case 0:
						result = new c000156();
						break;
					case 1:
						result = new c00015e();
						break;
					case 2:
						result = new c000164();
						break;
					case 3:
						result = new c000162();
						break;
					case 4:
						result = new c000160();
						break;
					case 5:
						result = new c000169();
						break;
					case 6:
						result = new c00016a();
						break;
					case 7:
						result = new c000168();
						break;
					case 8:
						result = new c000166();
						break;
					case 9:
						result = new c000166();
						break;
					case 10:
						result = new c000167();
						break;
					case 11:
						result = new c000148();
						break;
					default:
						goto IL_16D;
					}
					return result;
				}
			}
			IL_16D:
			throw new InvalidOperationException(string.Format(string.Intern("Unknown style family '{0}'."), p0));
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x0004FCC4 File Offset: 0x0004DEC4
		private static void m000389(c0000d6 p0, c00015a p1)
		{
			c0000dc p00008b = p0.p00008b;
			p00008b.m000880();
			while (p00008b.m000881())
			{
				string p0001e;
				if (!c0000d6.m00025b(p00008b, p1) && (p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "family"))
					{
						if (!(p0001e == "master-page-name"))
						{
							if (!(p0001e == "default-outline-level"))
							{
								if (p0001e == "parent-style-name")
								{
									p1.p0000d6 = c000158.m00042b(p00008b.p000158);
								}
							}
							else if (p1 is c00015e && c0001c3.m00064e(p00008b.p000158))
							{
								((c00015e)p1).p00057a = int.Parse(p00008b.p000158) - 1;
							}
						}
						else
						{
							p1.p0000d5 = c000158.m00042b(p00008b.p000158);
						}
					}
					else
					{
						p1.p0000d4 = p00008b.p000158;
					}
				}
			}
		}
	}
}
