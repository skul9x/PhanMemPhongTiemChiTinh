using System;
using Aspose.Words.NS012;

namespace Aspose.Words
{
	// Token: 0x0200065C RID: 1628
	public class SpecialChar : Inline
	{
		// Token: 0x06003EB8 RID: 16056 RVA: 0x00145390 File Offset: 0x00143590
		internal SpecialChar(DocumentBase doc, char ch, c0001fe runPr) : base(doc, runPr)
		{
			this.f0004ff = ch.ToString();
		}

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x06003EB9 RID: 16057 RVA: 0x001453A8 File Offset: 0x001435A8
		public override NodeType NodeType
		{
			get
			{
				return NodeType.SpecialChar;
			}
		}

		// Token: 0x06003EBA RID: 16058 RVA: 0x001453AC File Offset: 0x001435AC
		public override bool Accept(DocumentVisitor visitor)
		{
			return Node.m000c34(visitor.VisitSpecialChar(this));
		}

		// Token: 0x06003EBB RID: 16059 RVA: 0x001453BC File Offset: 0x001435BC
		public override string GetText()
		{
			return this.f0004ff;
		}

		// Token: 0x04002CD5 RID: 11477
		private readonly string f0004ff;
	}
}
