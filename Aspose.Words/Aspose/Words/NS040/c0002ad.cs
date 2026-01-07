using System;
using System.Collections;
using Aspose.Words.NS013;

namespace Aspose.Words.NS040
{
	// Token: 0x0200039D RID: 925
	internal class c0002ad
	{
		// Token: 0x060020FA RID: 8442 RVA: 0x000AE68C File Offset: 0x000AC88C
		private c0002ad()
		{
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x000AE694 File Offset: 0x000AC894
		public static void m000006(c0001c8 p0, bool p1)
		{
			c0002ad.m0000cc(p0, p0.p000137, "", p1);
			ArrayList arrayList = new ArrayList();
			foreach (object obj in ((IEnumerable)p0.p000089))
			{
				c0001f2 c0001f = (c0001f2)obj;
				if (c0001f.p000137.p000006 > 0)
				{
					arrayList.Add(c0001f);
				}
			}
			foreach (object obj2 in arrayList)
			{
				c0001f2 c0001f2 = (c0001f2)obj2;
				c0002ad.m0000cc(p0, c0001f2.p000137, c0001f2.p0000a1, p1);
			}
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x000AE770 File Offset: 0x000AC970
		private static void m0000cc(c0001c8 p0, c0001cd p1, string p2, bool p3)
		{
			int num = p2.LastIndexOf('/');
			string arg = p2.Substring(0, num + 1);
			string arg2 = p2.Substring(num + 1);
			string partName = string.Format("{0}_rels/{1}.rels", arg, arg2);
			c0001f2 c0001f = new c0001f2(partName, "application/vnd.openxmlformats-package.relationships+xml");
			c00021c c00021c = new c00021c(c0001f.p0000a4, p3);
			c00021c.m000706("Relationships");
			c00021c.m000710("xmlns", "http://schemas.openxmlformats.org/package/2006/relationships");
			foreach (object obj in ((IEnumerable)p1))
			{
				c0001c9 c0001c = (c0001c9)obj;
				c00021c.m000708("Relationship");
				c00021c.m000710("Id", c0001c.p0000a6);
				c00021c.m000710("Type", c0001c.p00000a);
				c00021c.m000710("Target", c0001c.p000138);
				if (c0001c.p000139)
				{
					c00021c.m000710("TargetMode", "External");
				}
				c00021c.m000709();
			}
			c00021c.m000707();
			p0.p000089.m000063(c0001f);
		}
	}
}
