using System;
using Aspose.Words.Fonts;
using Aspose.Words.NS028;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS029
{
	// Token: 0x0200030D RID: 781
	internal class c000102
	{
		// Token: 0x06001B87 RID: 7047 RVA: 0x00088708 File Offset: 0x00086908
		private c000102()
		{
		}

		// Token: 0x06001B88 RID: 7048 RVA: 0x00088710 File Offset: 0x00086910
		internal static void m00001a(c0000ef p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			DocumentBase p00001f = p0.p00001f;
			while (p0000a.m000238("fonts"))
			{
				string p0001e;
				if ((p0001e = p0000a.p0001e3) != null)
				{
					if (p0001e == "defaultFonts")
					{
						while (p0000a.m000881())
						{
							string p0001e2;
							if ((p0001e2 = p0000a.p0001e3) != null)
							{
								if (!(p0001e2 == "ascii"))
								{
									if (!(p0001e2 == "fareast"))
									{
										if (!(p0001e2 == "h-ansi"))
										{
											if (p0001e2 == "cs")
											{
												p00001f.Styles.p000348.p0005a9 = p0000a.p000158;
											}
										}
										else
										{
											p00001f.Styles.p000348.p0005a8 = p0000a.p000158;
										}
									}
									else
									{
										p00001f.Styles.p000348.p0005a7 = p0000a.p000158;
									}
								}
								else
								{
									p00001f.Styles.p000348.p0005a6 = p0000a.p000158;
								}
							}
						}
						continue;
					}
					if (p0001e == "font")
					{
						p00001f.FontInfos.m000063(c000102.m000262(p0000a));
						continue;
					}
				}
				p0000a.m00087d();
			}
		}

		// Token: 0x06001B89 RID: 7049 RVA: 0x0008883C File Offset: 0x00086A3C
		private static FontInfo m000262(c0004c6 p0)
		{
			FontInfo fontInfo = new FontInfo(p0.m00087e("name", ""));
			while (p0.m000238("font"))
			{
				string p0001e;
				switch (p0001e = p0.p0001e3)
				{
				case "altName":
					fontInfo.AltName = p0.m000c92();
					continue;
				case "panose-1":
					fontInfo.Panose = new byte[10];
					c0001b6.m0005f7(p0.m000c92(), fontInfo.Panose, 0);
					continue;
				case "charset":
					fontInfo.Charset = c0001b6.m0005f6(p0.m000c92());
					continue;
				case "family":
					fontInfo.Family = c0000fe.m000338(p0.m000c92());
					continue;
				case "notTrueType":
					fontInfo.IsTrueType = !p0.m000c94();
					continue;
				case "pitch":
					fontInfo.Pitch = c0001b3.m0005e0(p0.m000c92());
					continue;
				case "sig":
					fontInfo.p0002f1 = new byte[24];
					while (p0.m000881())
					{
						string p0001e2;
						if ((p0001e2 = p0.p0001e3) != null)
						{
							if (!(p0001e2 == "usb-0"))
							{
								if (!(p0001e2 == "usb-1"))
								{
									if (!(p0001e2 == "usb-2"))
									{
										if (!(p0001e2 == "usb-3"))
										{
											if (!(p0001e2 == "csb-0"))
											{
												if (p0001e2 == "csb-1")
												{
													c0001b6.m0005f8(p0.p000158, fontInfo.p0002f1, 20);
												}
											}
											else
											{
												c0001b6.m0005f8(p0.p000158, fontInfo.p0002f1, 16);
											}
										}
										else
										{
											c0001b6.m0005f8(p0.p000158, fontInfo.p0002f1, 12);
										}
									}
									else
									{
										c0001b6.m0005f8(p0.p000158, fontInfo.p0002f1, 8);
									}
								}
								else
								{
									c0001b6.m0005f8(p0.p000158, fontInfo.p0002f1, 4);
								}
							}
							else
							{
								c0001b6.m0005f8(p0.p000158, fontInfo.p0002f1, 0);
							}
						}
					}
					continue;
				}
				p0.m00087d();
			}
			return fontInfo;
		}
	}
}
