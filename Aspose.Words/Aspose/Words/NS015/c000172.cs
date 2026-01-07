using System;
using Aspose.Words.NS032;

namespace Aspose.Words.NS015
{
	// Token: 0x0200024A RID: 586
	internal class c000172
	{
		// Token: 0x060013D8 RID: 5080 RVA: 0x00050BA8 File Offset: 0x0004EDA8
		private c000172()
		{
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x00050BB0 File Offset: 0x0004EDB0
		internal static void m00001a(c0000d6 p0)
		{
			p0.p00001f.p000619.f0009f2.DoNotUseHTMLParagraphAutoSpacing = true;
			c0000de c0000de = p0.p00008a.m00024d("/settings.xml");
			if (c0000de == null)
			{
				return;
			}
			c0000dc c0000dc = new c0000dc(c0000de);
			p0.p00008b = c0000dc;
			while (c0000dc.m000238("document-settings"))
			{
				string p0001e;
				if ((p0001e = c0000dc.p0001e3) != null && p0001e == "settings")
				{
					c000172.m00049c(p0);
				}
				else
				{
					c0000dc.m00087d();
				}
			}
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x00050C2C File Offset: 0x0004EE2C
		private static void m00049c(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("settings"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "config-item-set")
				{
					c000172.m00049d(p0);
				}
				else
				{
					p00008b.m00087d();
				}
			}
		}

		// Token: 0x060013DB RID: 5083 RVA: 0x00050C74 File Offset: 0x0004EE74
		private static void m00049d(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("config-item-set"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (p0001e == "config-item")
					{
						c000172.m0004a0(p0);
						continue;
					}
					if (p0001e == "config-item-map-indexed")
					{
						c000172.m00049f(p0);
						continue;
					}
				}
				p0.p00008b.m00087d();
			}
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x00050CD8 File Offset: 0x0004EED8
		private static void m00049e(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("config-item-map-entry"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "config-item")
				{
					c000172.m0004a0(p0);
				}
				else
				{
					p0.p00008b.m00087d();
				}
			}
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x00050D28 File Offset: 0x0004EF28
		private static void m00049f(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			if (p00008b.m00087e("name", "") == "Views")
			{
				while (p00008b.m000238("config-item-map-indexed"))
				{
					string p0001e;
					if ((p0001e = p00008b.p0001e3) != null && p0001e == "config-item-map-entry")
					{
						c000172.m00049e(p0);
					}
					else
					{
						p0.p00008b.m00087d();
					}
				}
			}
		}

		// Token: 0x060013DE RID: 5086 RVA: 0x00050D94 File Offset: 0x0004EF94
		private static void m0004a0(c0000d6 p0)
		{
			CompatibilityOptions f0009f = p0.p00001f.p000619.f0009f2;
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				string p;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "name" && (p = p00008b.p000158) != null)
				{
					if (!(p == "AddParaTableSpacing"))
					{
						if (!(p == "AddExternalLeading"))
						{
							if (!(p == "ZoomType"))
							{
								if (p == "ZoomFactor")
								{
									p0.p00001f.ViewOptions.ZoomPercent = int.Parse(p00008b.m000545());
								}
							}
							else
							{
								ZoomType zoomType = (ZoomType)Enum.Parse(typeof(ZoomType), p00008b.m000545());
								p0.p00001f.ViewOptions.ZoomType = zoomType;
							}
						}
						else
						{
							f0009f.NoLeading = !bool.Parse(p00008b.m000545());
						}
					}
					else
					{
						f0009f.DoNotUseHTMLParagraphAutoSpacing = bool.Parse(p00008b.m000545());
					}
				}
			}
		}
	}
}
