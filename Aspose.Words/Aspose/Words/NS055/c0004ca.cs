using System;
using Aspose.Words.Fields;

namespace Aspose.Words.NS055
{
	// Token: 0x02000453 RID: 1107
	internal class c0004ca
	{
		// Token: 0x060027B5 RID: 10165 RVA: 0x000DD740 File Offset: 0x000DB940
		internal static Field m000c9a(FieldStart p0, FieldSeparator p1, FieldEnd p2)
		{
			FieldType fieldType = p0.FieldType;
			Field field;
			if (fieldType <= FieldType.FieldMacroButton)
			{
				if (fieldType == FieldType.FieldIf)
				{
					field = new c0004d7();
					goto IL_7A;
				}
				if (fieldType == FieldType.FieldPageRef)
				{
					field = new c0004da();
					goto IL_7A;
				}
				if (fieldType == FieldType.FieldMacroButton)
				{
					field = new c0004d4();
					goto IL_7A;
				}
			}
			else if (fieldType <= FieldType.FieldDocVariable)
			{
				if (fieldType == FieldType.FieldMergeField)
				{
					field = new c0004cc();
					goto IL_7A;
				}
				if (fieldType == FieldType.FieldDocVariable)
				{
					field = new c0004d9();
					goto IL_7A;
				}
			}
			else
			{
				if (fieldType == FieldType.FieldDocProperty)
				{
					field = new c0004d8();
					goto IL_7A;
				}
				if (fieldType == FieldType.FieldHyperlink)
				{
					field = new c0004d1();
					goto IL_7A;
				}
			}
			field = new Field();
			IL_7A:
			field.m0001af(p0, p1, p2);
			return field;
		}
	}
}
