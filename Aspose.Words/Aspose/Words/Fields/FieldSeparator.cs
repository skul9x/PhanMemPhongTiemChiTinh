using System;
using Aspose.Words.NS012;
using Aspose.Words.NS014;

namespace Aspose.Words.Fields
{
	// Token: 0x02000049 RID: 73
	public class FieldSeparator : FieldChar
	{
		// Token: 0x060004AB RID: 1195 RVA: 0x0000BF9C File Offset: 0x0000A19C
		internal FieldSeparator(DocumentBase doc, c0001fe runPr, FieldType type, c0001f0 oleObject) : base(doc, '\u0014', runPr, type)
		{
			this.f001fbe = oleObject;
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x0000BFB4 File Offset: 0x0000A1B4
		public override NodeType NodeType
		{
			get
			{
				return NodeType.FieldSeparator;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x0000BFB8 File Offset: 0x0000A1B8
		internal c0001f0 p0002e7
		{
			get
			{
				return this.f001fbe;
			}
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0000BFC0 File Offset: 0x0000A1C0
		public override bool Accept(DocumentVisitor visitor)
		{
			return Node.m000c34(visitor.VisitFieldSeparator(this));
		}

		// Token: 0x040002A9 RID: 681
		private readonly c0001f0 f001fbe;
	}
}
