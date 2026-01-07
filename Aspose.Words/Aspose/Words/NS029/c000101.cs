using System;
using Aspose.Words.Drawing;
using Aspose.Words.Lists;
using Aspose.Words.NS013;
using Aspose.Words.NS023;
using Aspose.Words.NS026;
using Aspose.Words.NS028;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS029
{
	// Token: 0x0200030A RID: 778
	internal class c000101
	{
		// Token: 0x06001B7D RID: 7037 RVA: 0x00087E40 File Offset: 0x00086040
		private c000101()
		{
		}

		// Token: 0x06001B7E RID: 7038 RVA: 0x00087E48 File Offset: 0x00086048
		internal static void m00001a(c0000ef p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("lists"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (p0001e == "listPicBullet")
					{
						c000101.m000348(p0);
						continue;
					}
					if (p0001e == "listDef")
					{
						c000101.m000349(p0);
						continue;
					}
					if (p0001e == "list")
					{
						c000101.m00034b(p0);
						continue;
					}
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001B7F RID: 7039 RVA: 0x00087EBC File Offset: 0x000860BC
		private static void m000348(c0000ef p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			int num = p0000a.m00087f("listPicBulletId", 0);
			if (num != p0.p00001f.Lists.p0002f6)
			{
				throw new Exception(string.Intern("Picture bullet ids out of sequence are not yet supported."));
			}
			while (p0000a.m000238("listPicBullet"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "pict")
				{
					Shape p = (Shape)c00019e.m00001a(p0);
					p0.p00001f.Lists.m000c24(p);
				}
				else
				{
					p0000a.m00087d();
				}
			}
		}

		// Token: 0x06001B80 RID: 7040 RVA: 0x00087F4C File Offset: 0x0008614C
		private static void m000349(c0000ef p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			int num = 0;
			int listDefId = 0;
			enum0001cf listType = enum0001cf.f00098e;
			int templateCode = 0;
			string p0000a2 = null;
			string text = null;
			c000236 c = null;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "listDefId")
				{
					num = c000239.m00076c(p0000a.p000158);
				}
			}
			while (p0000a.m000238("listDef"))
			{
				string p0001e2;
				switch (p0001e2 = p0000a.p0001e3)
				{
				case "lsid":
					listDefId = c0001b6.m0005f6(p0000a.m000c92());
					break;
				case "plt":
					listType = c0000fd.m000336(p0000a.m000c92());
					break;
				case "tmpl":
					templateCode = c0001b6.m0005f6(p0000a.m000c92());
					break;
				case "name":
					p0000a2 = p0000a.m000c92();
					break;
				case "styleLink":
					text = p0000a.m000c92();
					break;
				case "listStyleLink":
					text = p0000a.m000c92();
					break;
				case "lvl":
				{
					if (c == null)
					{
						c = new c000236(p0.p00001f, listDefId, listType, templateCode);
						c.p0000a1 = p0000a2;
					}
					int index = p0000a.m00087f("ilvl", 0);
					c000101.m00034a(c.p0001a0[index], p0);
					break;
				}
				}
			}
			if (c == null)
			{
				c = new c000236(p0.p00001f, listDefId, listType, templateCode);
				c.p0000a1 = p0000a2;
			}
			if (text != null)
			{
				p0.p0006b8.Add(new c000101.c00020c(c, text));
			}
			p0.p00001f.Lists.m000c19(c);
			p0.p000656[num] = c;
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x00088154 File Offset: 0x00086354
		private static void m00034a(ListLevel p0, c0000ef p1)
		{
			c0004c6 p0000a = p1.p0000a5;
			bool f0015d = false;
			while (p0000a.m000881())
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "tplc"))
					{
						if (p0001e == "tentative")
						{
							f0015d = c0001b6.m0005f1(p0000a.p000158);
						}
					}
					else
					{
						c0001b6.m0005f6(p0000a.p000158);
					}
				}
			}
			p0.f0015d9 = f0015d;
			while (p0000a.m000238("lvl"))
			{
				string p0001e2;
				switch (p0001e2 = p0000a.p0001e3)
				{
				case "start":
					p0.m000c27(p0000a.m000c93());
					break;
				case "nfc":
					p0.NumberStyle = (NumberStyle)p0000a.m000c93();
					break;
				case "lvlRestart":
					p0.m000c29(p0000a.m000c93() - 1);
					break;
				case "pStyle":
					p1.p0006b9.Add(new c000101.c000208(p0, p0000a.m000c92()));
					break;
				case "isLgl":
					p0.IsLegal = p0000a.m000c94();
					break;
				case "suff":
					p0.TrailingCharacter = c0000fd.m000334(p0000a.m000c92());
					break;
				case "lvlText":
					while (p0000a.m000881())
					{
						string p0001e3;
						if ((p0001e3 = p0000a.p0001e3) != null)
						{
							if (!(p0001e3 == "val"))
							{
								if (p0001e3 == "null")
								{
									if (c0001b6.m0005f1(p0000a.p000158))
									{
										p0.m000c2b("");
									}
								}
							}
							else
							{
								p0.m000c2b(c000101.m00034c(p0000a.p000158));
							}
						}
					}
					break;
				case "lvlPicBulletId":
					p0.p0002f8 = p0000a.m000c93();
					break;
				case "legacy":
					while (p0000a.m000881())
					{
						string p0001e4;
						if ((p0001e4 = p0000a.p0001e3) != null)
						{
							if (!(p0001e4 == "legacy"))
							{
								if (!(p0001e4 == "legacySpace"))
								{
									if (p0001e4 == "legacyIndent")
									{
										p0.f0015de = c000239.m00076c(p0000a.p000158);
									}
								}
								else
								{
									p0.f0015dd = c000239.m00076c(p0000a.p000158);
								}
							}
							else
							{
								p0.f0015da = c0001b6.m0005f1(p0000a.p000158);
							}
						}
					}
					break;
				case "lvlJc":
					p0.Alignment = c0000fd.m000332(p0000a.m000c92());
					break;
				case "pPr":
					c0004bf.m00001a(p1, p0.p00017d, null, false);
					break;
				case "rPr":
					c0000c4.m00001a(p1, p0.p00017e);
					break;
				}
			}
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x00088470 File Offset: 0x00086670
		private static void m00034b(c0000ef p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			int listId = p0000a.m00087f("ilfo", 0);
			List list = new List(p0.p00001f, listId);
			while (p0000a.m000238("list"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "ilst"))
					{
						if (p0001e == "lvlOverride")
						{
							int levelNumber = p0000a.m00087f("ilvl", 0);
							c000237 c = new c000237(p0.p00001f, levelNumber);
							c.f000b52 = false;
							c.f000b53 = false;
							while (p0000a.m000238("lvlOverride"))
							{
								string p0001e2;
								if ((p0001e2 = p0000a.p0001e3) != null)
								{
									if (!(p0001e2 == "startOverride"))
									{
										if (p0001e2 == "lvl")
										{
											c.f000b53 = true;
											c000101.m00034a(c.p000093, p0);
										}
									}
									else
									{
										c.f000b52 = true;
										c.f000b51 = p0000a.m000c93();
									}
								}
							}
							list.p0002f3.Add(c);
						}
					}
					else
					{
						c000236 c2 = (c000236)p0.p000656[p0000a.m000c93()];
						if (c2 != null)
						{
							list.p00019a = c2.p00019a;
						}
					}
				}
			}
			p0.p00001f.Lists.m000c18(list);
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x000885C8 File Offset: 0x000867C8
		private static string m00034c(string p0)
		{
			for (int i = 0; i < 10; i++)
			{
				p0 = p0.Replace("%" + (i + 1), ((char)i).ToString());
			}
			return p0;
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x00088608 File Offset: 0x00086808
		internal static void m00034d(c0000ef p0)
		{
			foreach (object obj in p0.p0006b8)
			{
				c000101.c00020c c00020c = (c000101.c00020c)obj;
				c00020c.f000acf.p00019f = p0.m000c90(c00020c.f000ace, 12);
			}
			foreach (object obj2 in p0.p0006b9)
			{
				c000101.c000208 c = (c000101.c000208)obj2;
				c.f000acd.f0015d8 = p0.m000c90(c.f000ace, 4095);
			}
		}

		// Token: 0x0200030B RID: 779
		private class c000208
		{
			// Token: 0x06001B85 RID: 7045 RVA: 0x000886D8 File Offset: 0x000868D8
			internal c000208(ListLevel listLevel, string sti)
			{
				this.f000acd = listLevel;
				this.f000ace = sti;
			}

			// Token: 0x04001879 RID: 6265
			internal readonly ListLevel f000acd;

			// Token: 0x0400187A RID: 6266
			internal readonly string f000ace;
		}

		// Token: 0x0200030C RID: 780
		private class c00020c
		{
			// Token: 0x06001B86 RID: 7046 RVA: 0x000886F0 File Offset: 0x000868F0
			internal c00020c(c000236 listDef, string sti)
			{
				this.f000acf = listDef;
				this.f000ace = sti;
			}

			// Token: 0x0400187B RID: 6267
			internal readonly c000236 f000acf;

			// Token: 0x0400187C RID: 6268
			internal readonly string f000ace;
		}
	}
}
