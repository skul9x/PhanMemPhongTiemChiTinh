using System;
using Aspose.Words.NS012;

namespace Aspose.Words.Fields
{
	// Token: 0x02000047 RID: 71
	public abstract class FieldChar : SpecialChar
	{
		// Token: 0x060004A3 RID: 1187 RVA: 0x0000BF34 File Offset: 0x0000A134
		internal FieldChar(DocumentBase doc, char fieldChar, c0001fe runPr, FieldType type) : base(doc, fieldChar, runPr)
		{
			this.f001fbc = type;
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x0000BF48 File Offset: 0x0000A148
		public FieldType FieldType
		{
			get
			{
				return this.f001fbc;
			}
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0000BF50 File Offset: 0x0000A150
		internal void m000ca1(FieldType p0)
		{
			this.f001fbc = p0;
		}

		// Token: 0x040002A7 RID: 679
		private FieldType f001fbc;
	}
}
