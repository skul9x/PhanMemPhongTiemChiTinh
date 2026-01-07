using System;
using Aspose.Words.Fonts;
using Aspose.Words.NS030;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000321 RID: 801
	internal class c0000eb
	{
		// Token: 0x06001C31 RID: 7217 RVA: 0x0009094C File Offset: 0x0008EB4C
		private c0000eb()
		{
		}

		// Token: 0x06001C32 RID: 7218 RVA: 0x00090954 File Offset: 0x0008EB54
		internal static void m00001a(c00010b p0)
		{
			c0004c6 c0004c = p0.m001400("http://schemas.openxmlformats.org/officeDocument/2006/relationships/fontTable");
			if (c0004c == null)
			{
				return;
			}
			FontInfoCollection fontInfos = p0.p00001f.FontInfos;
			while (c0004c.m000238("fonts"))
			{
				string p0001e;
				if ((p0001e = c0004c.p0001e3) != null && p0001e == "font")
				{
					fontInfos.m000063(c0000eb.m000262(c0004c));
				}
				else
				{
					c0004c.m00087d();
				}
			}
			p0.m0013ac();
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x000909C0 File Offset: 0x0008EBC0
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
				case "panose1":
					fontInfo.Panose = new byte[10];
					c0001b6.m0005f7(p0.m000c92(), fontInfo.Panose, 0);
					continue;
				case "charset":
					fontInfo.Charset = c0001b6.m0005f6(p0.m000c92());
					continue;
				case "family":
					fontInfo.Family = c0000f3.m0002ed(p0.m000c92());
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
							if (!(p0001e2 == "usb0"))
							{
								if (!(p0001e2 == "usb1"))
								{
									if (!(p0001e2 == "usb2"))
									{
										if (!(p0001e2 == "usb3"))
										{
											if (!(p0001e2 == "csb0"))
											{
												if (p0001e2 == "csb1")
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
