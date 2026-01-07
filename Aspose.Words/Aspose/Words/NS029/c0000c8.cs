using System;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS054;

namespace Aspose.Words.NS029
{
	// Token: 0x020002FC RID: 764
	internal class c0000c8
	{
		// Token: 0x06001B0F RID: 6927 RVA: 0x00083068 File Offset: 0x00081268
		private c0000c8()
		{
		}

		// Token: 0x06001B10 RID: 6928 RVA: 0x00083070 File Offset: 0x00081270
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
			c0000d0.m0001ea(p0);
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
