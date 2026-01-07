using System;
using Aspose.Words.NS012;

namespace Aspose.Words
{
	// Token: 0x02000653 RID: 1619
	public class Run : Inline
	{
		// Token: 0x06003E1D RID: 15901 RVA: 0x001447AC File Offset: 0x001429AC
		public Run(DocumentBase doc) : this(doc, "")
		{
		}

		// Token: 0x06003E1E RID: 15902 RVA: 0x001447BC File Offset: 0x001429BC
		public Run(DocumentBase doc, string text) : this(doc, text, new c0001fe())
		{
		}

		// Token: 0x06003E1F RID: 15903 RVA: 0x001447CC File Offset: 0x001429CC
		internal Run(DocumentBase doc, string text, c0001fe runPr) : base(doc, runPr)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			this.f0004ff = text;
		}

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06003E20 RID: 15904 RVA: 0x001447EC File Offset: 0x001429EC
		public override NodeType NodeType
		{
			get
			{
				return NodeType.Run;
			}
		}

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06003E21 RID: 15905 RVA: 0x001447F0 File Offset: 0x001429F0
		// (set) Token: 0x06003E22 RID: 15906 RVA: 0x001447F8 File Offset: 0x001429F8
		public string Text
		{
			get
			{
				return this.f0004ff;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.f0004ff = value;
			}
		}

		// Token: 0x06003E23 RID: 15907 RVA: 0x00144810 File Offset: 0x00142A10
		public override bool Accept(DocumentVisitor visitor)
		{
			return Node.m000c34(visitor.VisitRun(this));
		}

		// Token: 0x06003E24 RID: 15908 RVA: 0x00144820 File Offset: 0x00142A20
		public override string GetText()
		{
			return this.f0004ff;
		}

		// Token: 0x04002C88 RID: 11400
		private string f0004ff;
	}
}
