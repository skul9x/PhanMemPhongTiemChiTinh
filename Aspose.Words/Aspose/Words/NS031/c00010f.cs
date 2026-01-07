using System;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS054;

namespace Aspose.Words.NS031
{
	// Token: 0x02000333 RID: 819
	internal class c00010f
	{
		// Token: 0x06001CAC RID: 7340 RVA: 0x00095A6C File Offset: 0x00093C6C
		private c00010f()
		{
		}

		// Token: 0x06001CAD RID: 7341 RVA: 0x00095A74 File Offset: 0x00093C74
		internal static void m00001a(c0004c1 p0)
		{
			c0004c6 p0000a = p0.p0000a5;
			DocumentBase p00001f = p0.p00001f;
			string text = p0000a.m00087e("instr", "");
			string[] array = text.TrimStart(new char[]
			{
				' '
			}).Split(new char[]
			{
				' '
			});
			FieldType type = Field.m000c06(array[0]);
			p0.m0010c0(new FieldStart(p00001f, new c0001fe(), type));
			p0.m0010c0(new Run(p00001f, text));
			p0.m0010c0(new FieldSeparator(p00001f, new c0001fe(), type, null));
			c0000fb.m0001ea(p0);
			i000289 i = p0.p000653.LastChild as i000289;
			c0001fe runPr;
			if (i != null)
			{
				runPr = (c0001fe)i.m000871().Clone();
			}
			else
			{
				runPr = new c0001fe();
			}
			p0.m0010c0(new FieldEnd(p00001f, runPr, type, true));
		}
	}
}
