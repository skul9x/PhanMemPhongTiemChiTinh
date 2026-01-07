using System;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS026;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x02000211 RID: 529
	internal class c000125
	{
		// Token: 0x06001283 RID: 4739 RVA: 0x000493A8 File Offset: 0x000475A8
		private c000125()
		{
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x000493B0 File Offset: 0x000475B0
		internal static void m00001a(c0000d6 p0, bool p1)
		{
			c00011d c00011d = new c00011d();
			c00011d.p0006bb = p0.p00001f.Lists.m000c16(enum0001cf.f00098e);
			c000125.m000389(p0, c00011d);
			c000125.m000390(p0, c00011d);
			for (int i = 0; i < 9; i++)
			{
				c0000db c0000db = p0.p00008c.get_p000013((string)c00011d.p0006bc[i], null, p0.p000091);
				if (c0000db != null && c0000db is c000156)
				{
					c0001fe p00017e = (c0000db as c000156).p00017e;
					if (p00017e != null && p00017e.p000006 > 0)
					{
						p00017e.m0006ef(c00011d.p0006bb.ListLevels[i].p00017e);
					}
				}
			}
			p0.p00008c.m000063(c00011d, p0.p000091, p1);
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x0004946C File Offset: 0x0004766C
		private static void m000389(c0000d6 p0, c00011d p1)
		{
			c0000dc p00008b = p0.p00008b;
			p00008b.m000880();
			while (p00008b.m000881())
			{
				c0000d6.m00025b(p00008b, p1);
			}
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x0004949C File Offset: 0x0004769C
		private static void m000390(c0000d6 p0, c00011d p1)
		{
			c0000dc p00008b = p0.p00008b;
			p00008b.m000880();
			p1.p0006bb.ListLevels[0].StartAt = 1;
			while (p00008b.m000238("list-style"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && (p0001e == "list-level-style-number" || p0001e == "list-level-style-bullet" || p0001e == "list-level-style-image"))
				{
					c000125.m000391(p0, p1);
				}
				else
				{
					p00008b.m00087d();
				}
			}
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x00049520 File Offset: 0x00047720
		private static void m000391(c0000d6 p0, c00011d p1)
		{
			c0000dc p00008b = p0.p00008b;
			int num = int.Parse(p00008b.m00087e("level", "1")) - 1;
			p00008b.m000880();
			if (num < 9)
			{
				ListLevel listLevel = p1.p0006bb.ListLevels[num];
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "list-level-style-number"))
					{
						if (!(p0001e == "list-level-style-bullet"))
						{
							if (p0001e == "list-level-style-image")
							{
								c000125.m000394(p0, p1, listLevel);
							}
						}
						else
						{
							c000125.m000393(p0, p1, listLevel);
						}
					}
					else
					{
						c000125.m000392(p0, p1, listLevel);
					}
				}
				if (p1.p00017e != null)
				{
					p1.p00017e.m0006ef(listLevel.p00017e);
				}
			}
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x000495D8 File Offset: 0x000477D8
		private static void m000392(c0000d6 p0, c00011d p1, ListLevel p2)
		{
			c0000dc p00008b = p0.p00008b;
			p2.NumberStyle = NumberStyle.None;
			string str = "";
			string str2 = "";
			int num = 1;
			int startAt = 1;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "num-format"))
					{
						if (!(p0001e == "display-levels"))
						{
							if (!(p0001e == "style-name"))
							{
								if (!(p0001e == "start-value"))
								{
									if (!(p0001e == "num-suffix"))
									{
										if (p0001e == "num-prefix")
										{
											str2 = p00008b.p000158;
										}
									}
									else
									{
										str = p00008b.p000158;
									}
								}
								else
								{
									startAt = int.Parse(p00008b.p000158);
								}
							}
							else
							{
								p1.p0006bc[p2.p0002fb] = p00008b.p000158;
							}
						}
						else
						{
							num = int.Parse(p00008b.p000158);
						}
					}
					else
					{
						p2.NumberStyle = c000159.m000459(p00008b.p000158);
					}
				}
			}
			p2.StartAt = startAt;
			p2.NumberFormat += str2;
			for (int i = p2.p0002fb + 1 - num; i <= p2.p0002fb; i++)
			{
				p2.NumberFormat += (char)i;
				if (i != p2.p0002fb)
				{
					p2.NumberFormat += '.';
				}
			}
			p2.NumberFormat += str;
			while (p00008b.m000238("list-level-style-number"))
			{
				string p0001e2;
				if ((p0001e2 = p00008b.p0001e3) != null)
				{
					if (p0001e2 == "list-level-properties")
					{
						c00011e.m00001a(p0, p2);
						continue;
					}
					if (p0001e2 == "text-properties")
					{
						c0001fe c0001fe = c000129.m00001a(p0, p1);
						if (c0001fe.p000006 > 0)
						{
							c0001fe.m0006ef(p2.p00017e);
							continue;
						}
						continue;
					}
				}
				p00008b.m00087d();
			}
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x000497C4 File Offset: 0x000479C4
		private static void m000393(c0000d6 p0, c00011d p1, ListLevel p2)
		{
			c0000dc p00008b = p0.p00008b;
			p2.NumberStyle = NumberStyle.Bullet;
			string numberFormat = "";
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (!(p0001e == "style-name"))
					{
						if (p0001e == "bullet-char")
						{
							numberFormat = p00008b.p000158;
						}
					}
					else
					{
						p1.p0006bc[p2.p0002fb] = p00008b.p000158;
					}
				}
			}
			p2.NumberFormat = numberFormat;
			while (p00008b.m000238("list-level-style-bullet"))
			{
				string p0001e2;
				if ((p0001e2 = p00008b.p0001e3) != null)
				{
					if (p0001e2 == "list-level-properties")
					{
						c00011e.m00001a(p0, p2);
						continue;
					}
					if (p0001e2 == "text-properties")
					{
						c0001fe c0001fe = c000129.m00001a(p0, p1);
						if (c0001fe.p000006 > 0)
						{
							c0001fe.m0006ef(p2.p00017e);
							continue;
						}
						continue;
					}
				}
				p00008b.m00087d();
			}
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x000498A4 File Offset: 0x00047AA4
		private static void m000394(c0000d6 p0, c00011d p1, ListLevel p2)
		{
			c0000dc p00008b = p0.p00008b;
			p2.NumberStyle = NumberStyle.Bullet;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "style-name")
				{
					p1.p0006bc[p2.p0002fb] = p00008b.p000158;
				}
			}
			while (p00008b.m000238("list-level-style-image"))
			{
				string p0001e2;
				if ((p0001e2 = p00008b.p0001e3) != null && p0001e2 == "list-level-properties")
				{
					c00011e.m00001a(p0, p2);
				}
				else
				{
					p00008b.m00087d();
				}
			}
		}
	}
}
