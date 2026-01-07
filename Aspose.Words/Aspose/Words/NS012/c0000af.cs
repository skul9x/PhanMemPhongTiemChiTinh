using System;

namespace Aspose.Words.NS012
{
	// Token: 0x0200014C RID: 332
	internal class c0000af : CompositeNode
	{
		// Token: 0x06000C28 RID: 3112 RVA: 0x000335A8 File Offset: 0x000317A8
		internal c0000af(DocumentBase doc, enum0000ad separatorType) : base(doc)
		{
			this.f001f98 = separatorType;
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x000335B8 File Offset: 0x000317B8
		public override bool Accept(DocumentVisitor visitor)
		{
			return base.m001371(visitor);
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x000335C4 File Offset: 0x000317C4
		protected override bool CanInsert(Node newChild, Node refChild, bool isAfter)
		{
			return true;
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x000335C8 File Offset: 0x000317C8
		public override NodeType NodeType
		{
			get
			{
				return NodeType.System;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x000335CC File Offset: 0x000317CC
		internal enum0000ad p0006b7
		{
			get
			{
				return this.f001f98;
			}
		}

		// Token: 0x04000A4F RID: 2639
		private readonly enum0000ad f001f98;
	}
}
