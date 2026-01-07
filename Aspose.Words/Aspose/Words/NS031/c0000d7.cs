using System;
using System.Collections;
using Aspose.Words.Fonts;
using Aspose.Words.NS013;
using Aspose.Words.NS033;
using Aspose.Words.NS037;
using Aspose.Words.NS040;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x0200031A RID: 794
	internal class c0000d7
	{
		// Token: 0x06001C0A RID: 7178 RVA: 0x0008F51C File Offset: 0x0008D71C
		private c0000d7()
		{
		}

		// Token: 0x06001C0B RID: 7179 RVA: 0x0008F524 File Offset: 0x0008D724
		internal static void m00001a(c0000e7 p0)
		{
			c0001c8 p00008a = p0.p00008a;
			c0001f2 c0001f = p00008a.m00068b(p0.p0006ba, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme");
			if (c0001f == null)
			{
				return;
			}
			c0001f3 c0001f2 = new c0001f3();
			p0.p00001f.p0006be = c0001f2;
			c0001f2.f000aa5 = c0001f;
			foreach (object obj in ((IEnumerable)c0001f.p000137))
			{
				c0001c9 c0001c = (c0001c9)obj;
				if (!c0001c.p000139)
				{
					c0001f2 value = p00008a.m00068a(c0001c8.m00068f(c0001f.p0000a1, c0001c.p000138));
					c0001f2.f000aa6[c0001c.p0000a6] = value;
				}
			}
			c0004c6 c0004c = new c0004c6(c0001f.p0000a4);
			c0001f2.p0000a1 = c0004c.m00087e("name", "");
			while (c0004c.m000238("theme"))
			{
				string p0001e;
				if ((p0001e = c0004c.p0001e3) != null)
				{
					if (p0001e == "themeElements")
					{
						c0000d7.m000260(c0004c, c0001f2);
						continue;
					}
					if (!(p0001e == "custClrLst") && !(p0001e == "extLst") && !(p0001e == "extraClrSchemeLst") && !(p0001e == "objectDefaults"))
					{
					}
				}
				c0004c.m00087d();
			}
		}

		// Token: 0x06001C0C RID: 7180 RVA: 0x0008F684 File Offset: 0x0008D884
		private static void m000260(c0004c6 p0, c0001f3 p1)
		{
			while (p0.m000238("themeElements"))
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (p0001e == "fontScheme")
					{
						c0000d7.m000261(p0, p1);
						continue;
					}
					if (!(p0001e == "clrScheme") && !(p0001e == "extLst") && !(p0001e == "fmtScheme"))
					{
					}
				}
				p0.m00087d();
			}
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x0008F6F0 File Offset: 0x0008D8F0
		private static void m000261(c0004c6 p0, c0001f3 p1)
		{
			p1.p00016b = p0.m00087e("name", "");
			while (p0.m000238("fontScheme"))
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (p0001e == "majorFont")
					{
						p1.p00016c = c0000d7.m000208(p0);
						continue;
					}
					if (p0001e == "minorFont")
					{
						p1.p00016d = c0000d7.m000208(p0);
						continue;
					}
					if (!(p0001e == "extLst"))
					{
					}
				}
				p0.m00087d();
			}
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x0008F778 File Offset: 0x0008D978
		private static c0001cb m000208(c0004c6 p0)
		{
			c0001cb c0001cb = new c0001cb();
			string p0001e = p0.p0001e3;
			while (p0.m000238(p0001e))
			{
				string p0001e2;
				if ((p0001e2 = p0.p0001e3) != null)
				{
					if (p0001e2 == "cs")
					{
						c0001cb.f000952 = c0000d7.m000262(p0);
						continue;
					}
					if (p0001e2 == "ea")
					{
						c0001cb.f000953 = c0000d7.m000262(p0);
						continue;
					}
					if (p0001e2 == "font")
					{
						if (c0001cb.f000954 == null)
						{
							c0001cb.f000954 = new ArrayList();
						}
						c0001cb.f000954.Add(c0000d7.m000263(p0));
						continue;
					}
					if (p0001e2 == "latin")
					{
						c0001cb.f000640 = c0000d7.m000262(p0);
						continue;
					}
					if (!(p0001e2 == "extLst"))
					{
					}
				}
				p0.m00087d();
			}
			return c0001cb;
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x0008F84C File Offset: 0x0008DA4C
		private static FontInfo m000262(c0004c6 p0)
		{
			FontInfo fontInfo = new FontInfo();
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "charset"))
					{
						if (!(p0001e == "panose"))
						{
							if (!(p0001e == "pitchFamily"))
							{
								if (p0001e == "typeface")
								{
									fontInfo.m000c0d(p0.p000158);
								}
							}
							else
							{
								fontInfo.Pitch = (FontPitch)c000239.m00076c(p0.p000158);
							}
						}
						else
						{
							fontInfo.Panose = new byte[10];
							c0001b6.m0005f7(p0.m000c92(), fontInfo.Panose, 0);
						}
					}
					else
					{
						fontInfo.Charset = c000239.m00076c(p0.p000158);
					}
				}
			}
			return fontInfo;
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x0008F908 File Offset: 0x0008DB08
		private static c0000d8 m000263(c0004c6 p0)
		{
			c0000d8 c0000d = new c0000d8();
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "script"))
					{
						if (p0001e == "typeface")
						{
							c0000d.f000557 = p0.p000158;
						}
					}
					else
					{
						c0000d.f000556 = p0.p000158;
					}
				}
			}
			return c0000d;
		}
	}
}
