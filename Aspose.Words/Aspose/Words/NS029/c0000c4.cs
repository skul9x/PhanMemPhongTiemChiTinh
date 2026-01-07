using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS028;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS029
{
	// Token: 0x020002F8 RID: 760
	internal class c0000c4
	{
		// Token: 0x06001AFA RID: 6906 RVA: 0x00081C30 File Offset: 0x0007FE30
		private c0000c4()
		{
		}

		// Token: 0x06001AFB RID: 6907 RVA: 0x00081C38 File Offset: 0x0007FE38
		internal static void m00001a(c0004c1 p0, c0001fe p1)
		{
			c0004c6 p0000a = p0.p0000a5;
			while (p0000a.m000238("rPr"))
			{
				string p0001e;
				switch (p0001e = p0000a.p0001e3)
				{
				case "rStyle":
				{
					int num2 = p0.m000c90(p0000a.m000c92(), 10);
					p1.SetAttr(50, num2);
					continue;
				}
				case "rFonts":
					c0000c4.m000208(p1, p0000a);
					continue;
				case "font":
					if (!p1.m000067(230))
					{
						p1.SetAttr(230, p0000a.m000c92());
						continue;
					}
					continue;
				case "b":
					p1.SetAttr(60, p0000a.m000c95());
					continue;
				case "b-cs":
					p1.SetAttr(250, p0000a.m000c95());
					continue;
				case "i":
					p1.SetAttr(70, p0000a.m000c95());
					continue;
				case "i-cs":
					p1.SetAttr(260, p0000a.m000c95());
					continue;
				case "caps":
					p1.SetAttr(120, p0000a.m000c95());
					continue;
				case "smallCaps":
					p1.SetAttr(110, p0000a.m000c95());
					continue;
				case "strike":
					p1.SetAttr(80, p0000a.m000c95());
					continue;
				case "dstrike":
					p1.SetAttr(300, p0000a.m000c95());
					continue;
				case "outline":
					p1.SetAttr(90, p0000a.m000c95());
					continue;
				case "shadow":
					p1.SetAttr(100, p0000a.m000c95());
					continue;
				case "emboss":
					p1.SetAttr(170, p0000a.m000c95());
					continue;
				case "imprint":
					p1.SetAttr(180, p0000a.m000c95());
					continue;
				case "noProof":
					p1.SetAttr(440, p0000a.m000c95());
					continue;
				case "vanish":
					p1.SetAttr(130, p0000a.m000c95());
					continue;
				case "snapToGrid":
					p1.SetAttr(330, p0000a.m000c95());
					continue;
				case "webHidden":
					p1.SetAttr(132, p0000a.m000c95());
					continue;
				case "color":
					p1.SetAttr(160, c0001b6.m0005fa(p0000a.m000c92()));
					continue;
				case "spacing":
					p1.SetAttr(150, p0000a.m000c93());
					continue;
				case "w":
					p1.SetAttr(290, p0000a.m000c93());
					continue;
				case "kern":
					p1.SetAttr(220, p0000a.m000c93());
					continue;
				case "position":
					p1.SetAttr(200, p0000a.m000c93());
					continue;
				case "sz":
					p1.SetAttr(190, p0000a.m000c93());
					continue;
				case "sz-cs":
					p1.SetAttr(350, p0000a.m000c93());
					continue;
				case "highlight":
					p1.SetAttr(20, c0000c3.m000204(p0000a.m000c92()));
					continue;
				case "u":
					c0000c4.m000209(p1, p0000a);
					continue;
				case "effect":
					p1.SetAttr(310, c0000c3.m0001fe(p0000a.m000c92()));
					continue;
				case "bdr":
					p1.SetAttr(360, p0000a.m00058f());
					continue;
				case "shd":
					p1.SetAttr(370, p0000a.m000c97());
					continue;
				case "fitText":
					p0000a.m00087d();
					continue;
				case "vertAlign":
					p1.SetAttr(210, c0000c3.m000206(p0000a.m000c92()));
					continue;
				case "rtl":
					p1.SetAttr(265, p0000a.m000c95());
					continue;
				case "cs":
					p1.SetAttr(268, p0000a.m000c95());
					continue;
				case "em":
					p0000a.m00087d();
					continue;
				case "hyphen":
					c0000c4.m00020a(p1, p0000a);
					continue;
				case "lang":
					c0000c4.m00020b(p1, p0000a);
					continue;
				case "asianLayout":
					p0000a.m00087d();
					continue;
				case "specVanish":
					p1.SetAttr(10, p0000a.m000c95());
					continue;
				case "sym":
					p0000a.m00087d();
					continue;
				case "annotation":
					c0000d2.m000240(p1, p0);
					continue;
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001AFC RID: 6908 RVA: 0x00082338 File Offset: 0x00080538
		private static void m000208(c0001fe p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (!(p0001e == "ascii"))
					{
						if (!(p0001e == "h-ansi"))
						{
							if (!(p0001e == "fareast"))
							{
								if (!(p0001e == "cs"))
								{
									if (p0001e == "hint")
									{
										p0.SetAttr(400, c0000c3.m0001f6(p1.p000158));
									}
								}
								else
								{
									p0.SetAttr(270, p1.p000158);
								}
							}
							else
							{
								p0.SetAttr(235, p1.p000158);
							}
						}
						else
						{
							p0.SetAttr(240, p1.p000158);
						}
					}
					else
					{
						p0.SetAttr(230, p1.p000158);
					}
				}
			}
		}

		// Token: 0x06001AFD RID: 6909 RVA: 0x0008240C File Offset: 0x0008060C
		private static void m000209(c0001fe p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (!(p0001e == "val"))
					{
						if (p0001e == "color")
						{
							p0.SetAttr(450, c0001b6.m0005fa(p1.p000158));
						}
					}
					else
					{
						p0.SetAttr(140, c0000c3.m000200(p1.p000158));
					}
				}
			}
		}

		// Token: 0x06001AFE RID: 6910 RVA: 0x00082484 File Offset: 0x00080684
		private static void m00020a(c0001fe p0, c0004c6 p1)
		{
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (!(p0001e == "val"))
					{
						if (p0001e == "rule")
						{
							p0.SetAttr(460, c0000c3.m000202(p1.p000158));
						}
					}
					else if (c0001c3.m00064e(p1.p000158))
					{
						p0.SetAttr(470, p1.p000158[0]);
					}
				}
			}
		}

		// Token: 0x06001AFF RID: 6911 RVA: 0x0008250C File Offset: 0x0008070C
		private static void m00020b(c0001fe p0, c0004c6 p1)
		{
			bool flag = false;
			while (p1.m000881())
			{
				string p0001e;
				if ((p0001e = p1.p0001e3) != null)
				{
					if (!(p0001e == "val"))
					{
						if (!(p0001e == "fareast"))
						{
							if (p0001e == "bidi")
							{
								p0.SetAttr(340, c0000c3.m0001f4(p1.p000158));
								flag = true;
							}
						}
						else
						{
							p0.SetAttr(390, c0000c3.m0001f4(p1.p000158));
							flag = true;
						}
					}
					else
					{
						p0.SetAttr(380, c0000c3.m0001f4(p1.p000158));
						flag = true;
					}
				}
			}
			if (!flag)
			{
				p0.SetAttr(380, 0);
			}
		}
	}
}
