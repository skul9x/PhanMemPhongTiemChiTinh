using System;
using System.Xml;
using Aspose.Words.NS012;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x02000208 RID: 520
	internal class c00011c
	{
		// Token: 0x06001267 RID: 4711 RVA: 0x00048954 File Offset: 0x00046B54
		private c00011c()
		{
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x0004895C File Offset: 0x00046B5C
		internal static void m00001a(c0000d6 p0, bool p1)
		{
			c0000dc p00008b = p0.p00008b;
			string p0001e = p00008b.p0001e3;
			c00011a c00011a = new c00011a();
			c00011c.m000389(p0, c00011a);
			bool flag = false;
			while (p00008b.m000238(p0001e))
			{
				string p0001e2;
				switch (p0001e2 = p00008b.p0001e3)
				{
				case "text-properties":
				{
					c0001fe c0001fe = c000129.m00001a(p0, c00011a);
					if (c0001fe.p000006 > 0)
					{
						c00011a.p00017e = c0001fe;
						continue;
					}
					continue;
				}
				case "text":
				{
					WhitespaceHandling p0001e3 = p00008b.p0001e6;
					p00008b.p0001e6 = WhitespaceHandling.All;
					c00011a.p000360 = string.Format("{0}{1}", c00011a.p000360, p00008b.m000545());
					p00008b.p0001e6 = p0001e3;
					continue;
				}
				case "day":
					c00011a.p000360 = string.Format("{0}{1}", c00011a.p000360, c00011c.m00038c(p00008b, "d"));
					continue;
				case "month":
					c00011a.p000360 = string.Format("{0}{1}", c00011a.p000360, c00011c.m00038c(p00008b, "M"));
					if (c00011c.m00038b(p00008b))
					{
						c00011a.p000360 = string.Format("{0}MM", c00011a.p000360);
						continue;
					}
					continue;
				case "year":
					c00011a.p000360 = string.Format("{0}{1}", c00011a.p000360, c00011c.m00038c(p00008b, "yy"));
					continue;
				case "era":
					continue;
				case "day-of-week":
					c00011a.p000360 = string.Format("{0}{1}dd", c00011a.p000360, c00011c.m00038c(p00008b, "d"));
					continue;
				case "hours":
					c00011a.p000360 = string.Format("{0}{1}", c00011a.p000360, c00011c.m00038c(p00008b, "H"));
					continue;
				case "am-pm":
					c00011a.p000360 = string.Format("{0}am/pm", c00011a.p000360);
					flag = true;
					continue;
				case "minutes":
					c00011a.p000360 = string.Format("{0}{1}", c00011a.p000360, c00011c.m00038c(p00008b, "m"));
					continue;
				case "seconds":
					c00011a.p000360 = string.Format("{0}{1}", c00011a.p000360, c00011c.m00038c(p00008b, "s"));
					continue;
				}
				p00008b.m00087d();
			}
			if (flag)
			{
				c00011a.p000360 = c00011a.p000360.Replace("H", "h");
			}
			p0.p00008c.m000063(c00011a, p0.p000091, p1);
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x00048C64 File Offset: 0x00046E64
		private static void m000389(c0000d6 p0, c00015a p1)
		{
			c0000dc p00008b = p0.p00008b;
			p00008b.m000880();
			while (p00008b.m000881())
			{
				c0000d6.m00025b(p00008b, p1);
			}
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x00048C94 File Offset: 0x00046E94
		private static bool m00038a(c0000dc p0)
		{
			return p0.m00087e("style", "short").ToLower() == "long";
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x00048CB8 File Offset: 0x00046EB8
		private static bool m00038b(c0000dc p0)
		{
			return p0.m00087e("textual", "false").ToLower() == "true";
		}

		// Token: 0x0600126C RID: 4716 RVA: 0x00048CDC File Offset: 0x00046EDC
		private static string m00038c(c0000dc p0, string p1)
		{
			if (c00011c.m00038a(p0))
			{
				return string.Format("{0}{1}", p1, p1);
			}
			return p1;
		}
	}
}
