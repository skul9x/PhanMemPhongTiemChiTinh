using System;
using Aspose.Words.NS030;
using Aspose.Words.NS054;
using Aspose.Words.NS055;

namespace Aspose.Words.NS031
{
	// Token: 0x02000322 RID: 802
	internal class c0000f2
	{
		// Token: 0x06001C34 RID: 7220 RVA: 0x00090C34 File Offset: 0x0008EE34
		private c0000f2()
		{
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x00090C3C File Offset: 0x0008EE3C
		internal static void m00001a(c0004c6 p0)
		{
			c0004d2 c0004d = new c0004d2();
			while (p0.m000238("ffData"))
			{
				string p0001e;
				switch (p0001e = p0.p0001e3)
				{
				case "name":
					c0004d.p0000a1 = p0.m000c92();
					continue;
				case "enabled":
					c0004d.p000365 = p0.m000c94();
					continue;
				case "calcOnExit":
					c0004d.p000366 = p0.m000c94();
					continue;
				case "entryMacro":
					c0004d.p000367 = p0.m000c92();
					continue;
				case "exitMacro":
					c0004d.p000368 = p0.m000c92();
					continue;
				case "helpText":
					c0004d.p000369 = true;
					while (p0.m000881())
					{
						string p0001e2;
						if ((p0001e2 = p0.p0001e3) != null)
						{
							if (!(p0001e2 == "type"))
							{
								if (p0001e2 == "val")
								{
									c0004d.p00036a = p0.p000158;
								}
							}
							else
							{
								c0004d.p000369 = (p0.p000158 == "text");
							}
						}
					}
					continue;
				case "statusText":
					c0004d.p00036b = true;
					while (p0.m000881())
					{
						string p0001e3;
						if ((p0001e3 = p0.p0001e3) != null)
						{
							if (!(p0001e3 == "type"))
							{
								if (p0001e3 == "val")
								{
									c0004d.p00036c = p0.p000158;
								}
							}
							else
							{
								c0004d.p00036b = (p0.p000158 == "text");
							}
						}
					}
					continue;
				case "textInput":
					c0000f2.m0002e6(p0, c0004d);
					continue;
				case "checkBox":
					c0000f2.m0002e7(p0, c0004d);
					continue;
				case "ddList":
					c0000f2.m0002e8(p0, c0004d);
					continue;
				}
				p0.m00087d();
			}
			p0.p000358 = c0004d;
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x00090E88 File Offset: 0x0008F088
		private static void m0002e6(c0004c6 p0, c0004d2 p1)
		{
			while (p0.m000238("textInput"))
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "maxLength"))
					{
						if (!(p0001e == "type"))
						{
							if (!(p0001e == "default"))
							{
								if (p0001e == "format")
								{
									p1.p000370 = p0.m000c92();
								}
							}
							else
							{
								p1.p00036f = p0.m000c92();
							}
						}
						else
						{
							p1.p00036e = c0000f3.m0002e9(p0.m000c92());
						}
					}
					else
					{
						p1.p00036d = p0.m000c93();
					}
				}
			}
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x00090F28 File Offset: 0x0008F128
		private static void m0002e7(c0004c6 p0, c0004d2 p1)
		{
			while (p0.m000238("checkBox"))
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "size"))
					{
						if (!(p0001e == "sizeAuto"))
						{
							if (!(p0001e == "default"))
							{
								if (p0001e == "checked")
								{
									p1.p000374 = p0.m000c94();
								}
							}
							else
							{
								p1.p000373 = p0.m000c94();
							}
						}
						else
						{
							p1.p000371 = p0.m000c94();
						}
					}
					else
					{
						p1.p000371 = false;
						p1.p000372 = p0.m000c93();
					}
				}
			}
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x00090FCC File Offset: 0x0008F1CC
		private static void m0002e8(c0004c6 p0, c0004d2 p1)
		{
			while (p0.m000238("ddList"))
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "default"))
					{
						if (!(p0001e == "result"))
						{
							if (p0001e == "listEntry")
							{
								p1.p000379.Add(p0.m000c92());
							}
						}
						else
						{
							p1.p000377 = p0.m000c93();
						}
					}
					else
					{
						p1.p000376 = p0.m000c93();
					}
				}
			}
		}
	}
}
