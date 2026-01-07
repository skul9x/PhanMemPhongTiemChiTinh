using System;
using Aspose.Words.NS012;

namespace Aspose.Words.Fields
{
	// Token: 0x02000048 RID: 72
	public class FieldEnd : FieldChar
	{
		// Token: 0x060004A6 RID: 1190 RVA: 0x0000BF5C File Offset: 0x0000A15C
		internal FieldEnd(DocumentBase doc, c0001fe runPr, FieldType type, bool hasSeparator) : base(doc, '\u0015', runPr, type)
		{
			this.f001fbd = hasSeparator;
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0000BF74 File Offset: 0x0000A174
		public override NodeType NodeType
		{
			get
			{
				return NodeType.FieldEnd;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x0000BF78 File Offset: 0x0000A178
		public bool HasSeparator
		{
			get
			{
				return this.f001fbd;
			}
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0000BF80 File Offset: 0x0000A180
		internal void m00140f(bool p0)
		{
			this.f001fbd = p0;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0000BF8C File Offset: 0x0000A18C
		public override bool Accept(DocumentVisitor visitor)
		{
			return Node.m000c34(visitor.VisitFieldEnd(this));
		}

		// Token: 0x040002A8 RID: 680
		private bool f001fbd;
	}
}
