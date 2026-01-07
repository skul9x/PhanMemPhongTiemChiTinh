using System;
using Aspose.Words.Drawing;
using Aspose.Words.Lists;
using Aspose.Words.NS013;
using Aspose.Words.NS023;
using Aspose.Words.NS026;
using Aspose.Words.NS030;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000317 RID: 791
	internal class c0000cb
	{
		// Token: 0x06001BF7 RID: 7159 RVA: 0x0008E0E8 File Offset: 0x0008C2E8
		private c0000cb()
		{
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x0008E0F0 File Offset: 0x0008C2F0
		internal static void m00001a(c00010b p0)
		{
			c0004c6 c0004c = p0.m001400("http://schemas.openxmlformats.org/officeDocument/2006/relationships/numbering");
			if (c0004c == null)
			{
				return;
			}
			while (c0004c.m000238("numbering"))
			{
				string p0001e;
				if ((p0001e = c0004c.p0001e3) != null)
				{
					if (p0001e == "numPicBullet")
					{
						c0000cb.m000219(p0);
						continue;
					}
					if (p0001e == "abstractNum")
					{
						c0000cb.m00021a(p0);
						continue;
					}
					if (p0001e == "num")
					{
						c0000cb.m00021c(p0);
						continue;
					}
				}
				c0004c.m00087d();
			}
			p0.m0013ac();
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x0008E174 File Offset: 0x0008C374
		private static void m000219(c00010b p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			int num = p0000a.m00087f("numPicBulletId", 0);
			if (num != p0.p00001f.Lists.p0002f6)
			{
				throw new Exception(string.Intern("Picture bullet ids out of sequence are not yet supported."));
			}
			while (p0000a.m000238("numPicBullet"))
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

		// Token: 0x06001BFA RID: 7162 RVA: 0x0008E204 File Offset: 0x0008C404
		private static void m00021a(c00010b p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			DocumentBase p00001f = p0.p00001f;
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
				if ((p0001e = p0000a.p0001e3) != null && p0001e == "abstractNumId")
				{
					num = c000239.m00076c(p0000a.p000158);
				}
			}
			while (p0000a.m000238("abstractNum"))
			{
				string p0001e2;
				switch (p0001e2 = p0000a.p0001e3)
				{
				case "nsid":
					listDefId = c0001b6.m0005f6(p0000a.m000c92());
					break;
				case "multiLevelType":
					listType = c0000c9.m000217(p0000a.m000c92());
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
				case "numStyleLink":
					text = p0000a.m000c92();
					break;
				case "lvl":
				{
					if (c == null)
					{
						c = new c000236(p00001f, listDefId, listType, templateCode);
						c.p0000a1 = p0000a2;
					}
					int index = p0000a.m00087f("ilvl", 0);
					c0000cb.m00021b(c.p0001a0[index], p0);
					break;
				}
				}
			}
			if (c == null)
			{
				c = new c000236(p00001f, listDefId, listType, templateCode);
				c.p0000a1 = p0000a2;
			}
			if (text != null)
			{
				c.p00019f = p0.m000c90(text, 12);
			}
			p00001f.Lists.m000c19(c);
			p0.p000656[num] = c;
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x0008E404 File Offset: 0x0008C604
		private static void m00021b(ListLevel p0, c00010b p1)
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
				case "numFmt":
					p0.NumberStyle = c0000f3.m0002eb(p0000a.m000c92());
					break;
				case "lvlRestart":
					p0.m000c29(p0000a.m000c93() - 1);
					break;
				case "pStyle":
					p0.f0015d8 = p1.m000c90(p0000a.m000c92(), 4095);
					break;
				case "isLgl":
					p0.IsLegal = p0000a.m000c94();
					break;
				case "suff":
					p0.TrailingCharacter = c0000c9.m000215(p0000a.m000c92());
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
								p0.m000c2b(c0000cb.m00021d(p0000a.p000158));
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
					p0.Alignment = c0000c9.m000213(p0000a.m000c92());
					break;
				case "pPr":
					c0004bf.m00001a(p1, p0.p00017d, null, true);
					break;
				case "rPr":
					c000111.m00001a(p1, p0.p00017e);
					break;
				}
			}
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x0008E724 File Offset: 0x0008C924
		private static void m00021c(c00010b p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			DocumentBase p00001f = p0.p00001f;
			int listId = p0000a.m00087f("numId", 0);
			List list = new List(p00001f, listId);
			while (p0000a.m000238("num"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (!(p0001e == "abstractNumId"))
					{
						if (p0001e == "lvlOverride")
						{
							int levelNumber = p0000a.m00087f("ilvl", 0);
							c000237 c = new c000237(p00001f, levelNumber);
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
											c0000cb.m00021b(c.p000093, p0);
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
			p00001f.Lists.m000c18(list);
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x0008E874 File Offset: 0x0008CA74
		private static string m00021d(string p0)
		{
			for (int i = 0; i < 10; i++)
			{
				p0 = p0.Replace("%" + (i + 1), ((char)i).ToString());
			}
			return p0;
		}
	}
}
