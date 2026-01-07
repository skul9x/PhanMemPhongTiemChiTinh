using System;
using Aspose.Words.Markup;

namespace Aspose.Words.NS017
{
	// Token: 0x0200026F RID: 623
	internal class c0002b7
	{
		// Token: 0x060014FE RID: 5374 RVA: 0x0005A954 File Offset: 0x00058B54
		private c0002b7()
		{
		}

		// Token: 0x060014FF RID: 5375 RVA: 0x0005A95C File Offset: 0x00058B5C
		internal static void m0000df(SmartTag p0, c00005f p1)
		{
			p1.m000708("w:smartTag");
			p1.m000a3a("w:uri", p0.Uri);
			p1.m000a3a("w:element", p0.Element);
			c0002b7.m000777(p0.Properties, p1);
		}

		// Token: 0x06001500 RID: 5376 RVA: 0x0005A998 File Offset: 0x00058B98
		private static void m000777(CustomXmlPropertyCollection p0, c00005f p1)
		{
			if (p0.Count == 0)
			{
				return;
			}
			p1.m000708("w:smartTagPr");
			foreach (object obj in p0)
			{
				CustomXmlProperty customXmlProperty = (CustomXmlProperty)obj;
				p1.m000708("w:attr");
				p1.m000a3a("w:uri", customXmlProperty.Uri);
				p1.m000a3a("w:name", customXmlProperty.Name);
				p1.m000a3a("w:val", customXmlProperty.Value);
				p1.m000709();
			}
			p1.m000709();
		}

		// Token: 0x06001501 RID: 5377 RVA: 0x0005AA44 File Offset: 0x00058C44
		internal static void m000151(SmartTag p0, c00005f p1)
		{
			p1.m000709();
		}
	}
}
