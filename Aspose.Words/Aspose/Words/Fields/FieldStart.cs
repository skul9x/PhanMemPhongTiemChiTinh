using System;
using Aspose.Words.NS012;

namespace Aspose.Words.Fields
{
	// Token: 0x0200004A RID: 74
	public class FieldStart : FieldChar
	{
		// Token: 0x060004AF RID: 1199 RVA: 0x0000BFD0 File Offset: 0x0000A1D0
		internal FieldStart(DocumentBase doc, c0001fe runPr, FieldType type) : base(doc, '\u0013', runPr, type)
		{
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0000BFE0 File Offset: 0x0000A1E0
		public override NodeType NodeType
		{
			get
			{
				return NodeType.FieldStart;
			}
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0000BFE4 File Offset: 0x0000A1E4
		public override bool Accept(DocumentVisitor visitor)
		{
			return Node.m000c34(visitor.VisitFieldStart(this));
		}
	}
}
