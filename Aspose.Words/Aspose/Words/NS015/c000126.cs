using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x02000212 RID: 530
	internal class c000126
	{
		// Token: 0x0600128B RID: 4747 RVA: 0x00049930 File Offset: 0x00047B30
		private c000126()
		{
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x00049938 File Offset: 0x00047B38
		internal static void m00001a(c0000d6 p0, c000127 p1)
		{
			c0001e0 c0001e = new c0001e0();
			c000126.m000399(p0, p1, c0001e);
			c000126.m00039a(c0001e, p1.p0000af);
			c000126.m000398(p0, c0001e);
			if (c0001e.p000006 > 0)
			{
				p1.p0000ae = c0001e;
			}
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x00049978 File Offset: 0x00047B78
		internal static void m000395(c0000d6 p0, c0001e0 p1)
		{
			c0000dc p00008b = p0.p00008b;
			p1.p00058d = 0;
			p1.p00034f = new c0001df();
			p1.p00058c = false;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "column-count"))
					{
						if (p0001e == "column-gap")
						{
							p1.p00058d = c000158.m000404(p00008b.p000158);
							p1.p00058c = true;
						}
					}
					else
					{
						p1.p00034e = int.Parse(p00008b.p000158);
					}
				}
			}
			ArrayList arrayList = new ArrayList();
			int num = 0;
			while (p00008b.m000238("columns"))
			{
				string p0001e2;
				if ((p0001e2 = p00008b.p0001e3) != null)
				{
					if (p0001e2 == "column")
					{
						TextColumn textColumn = c000126.m000396(p0, p1, arrayList);
						p1.p00034f.m000063(textColumn);
						num += textColumn.p00034c;
						continue;
					}
					if (p0001e2 == "column-sep")
					{
						p1.p000585 = true;
						c000126.m000397(p0);
						continue;
					}
				}
				p00008b.m00087d();
			}
			double num2 = (double)(num / (p1.p000444 - p1.p000446 - p1.p000447));
			for (int i = 0; i < p1.p00034f.p000006; i++)
			{
				TextColumn textColumn2 = p1.p00034f.get_p000013(i);
				int num3 = (int)((double)textColumn2.p00034c / num2);
				int num4 = 0;
				if (i < p1.p00034f.p000006 - 1)
				{
					num4 = textColumn2.p00034d - (int)arrayList[i + 1];
				}
				textColumn2.p00034c = num3 - (int)arrayList[i] - num4;
			}
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x00049B14 File Offset: 0x00047D14
		private static TextColumn m000396(c0000d6 p0, c0001e0 p1, ArrayList p2)
		{
			c0000dc p00008b = p0.p00008b;
			TextColumn textColumn = new TextColumn();
			int num = 0;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "rel-width"))
					{
						if (!(p0001e == "start-indent"))
						{
							if (!(p0001e == "end-indent"))
							{
								if (!(p0001e == "space-before") && !(p0001e == "space-after"))
								{
								}
							}
							else if (p1.p00034f.p000006 < p1.p00034e - 1)
							{
								textColumn.p00034d += c000158.m000404(p00008b.p000158);
							}
						}
						else
						{
							num = c000158.m000404(p00008b.p000158);
							if (p1.p00034f.p000006 > 0)
							{
								p1.p00034f.get_p000013(p1.p00034f.p000006 - 1).p00034d += num;
							}
						}
					}
					else
					{
						textColumn.p00034c = int.Parse(p00008b.p000158.Replace("*", ""));
					}
				}
			}
			p2.Add(num);
			return textColumn;
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x00049C3C File Offset: 0x00047E3C
		private static void m000397(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && !(p0001e == "style") && !(p0001e == "width") && !(p0001e == "height") && !(p0001e == "vertical-align"))
				{
					p0001e == "color";
				}
			}
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x00049CA4 File Offset: 0x00047EA4
		private static void m000398(c0000d6 p0, c0001e0 p1)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("page-layout-properties"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "columns")
				{
					c000126.m000395(p0, p1);
				}
				else
				{
					p00008b.m00087d();
				}
			}
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x00049CF0 File Offset: 0x00047EF0
		private static void m000399(c0000d6 p0, c000127 p1, c0001e0 p2)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if (!c0000d6.m0001f1(p00008b, p1.p0000af) && (p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "page-width"))
					{
						if (!(p0001e == "page-height"))
						{
							if (p0001e == "print-orientation")
							{
								p2.m000539(2210, c000159.m000475(p00008b.p000158));
							}
						}
						else
						{
							p2.m000539(2270, c000158.m000404(p00008b.p000158));
						}
					}
					else
					{
						p2.m000539(2260, c000158.m000404(p00008b.p000158));
					}
				}
			}
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x00049DB0 File Offset: 0x00047FB0
		private static void m00039a(c0001e0 p0, c00015d p1)
		{
			if (p1.p0000dc.p0000ca)
			{
				p0.m000539(2300, p1.p0000dc.p0000c8);
			}
			if (p1.p0000dc.p0000cb)
			{
				p0.m000539(2310, p1.p0000dc.p0000c9);
			}
			if (p1.p0000db.p0000d9)
			{
				p0.m000539(2280, p1.p0000db.p0000d7);
			}
			if (p1.p0000db.p0000da)
			{
				p0.m000539(2290, p1.p0000db.p0000d8);
			}
		}
	}
}
