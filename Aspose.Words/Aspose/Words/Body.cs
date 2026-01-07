using System;
using Aspose.Words.NS012;

namespace Aspose.Words
{
	// Token: 0x0200000A RID: 10
	public class Body : Story
	{
		// Token: 0x0600000B RID: 11 RVA: 0x000020B0 File Offset: 0x000002B0
		public Body(DocumentBase doc) : base(doc, StoryType.MainText)
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000C RID: 12 RVA: 0x000020BC File Offset: 0x000002BC
		public override NodeType NodeType
		{
			get
			{
				return NodeType.Body;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000D RID: 13 RVA: 0x000020C0 File Offset: 0x000002C0
		public Section ParentSection
		{
			get
			{
				return (Section)base.ParentNode;
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000020D0 File Offset: 0x000002D0
		public override bool Accept(DocumentVisitor visitor)
		{
			switch (visitor.VisitBodyStart(this))
			{
			case VisitorAction.SkipThisNode:
				return true;
			case VisitorAction.Stop:
				return false;
			}
			return base.m001371(visitor) && Node.m000c34(visitor.VisitBodyEnd(this));
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002114 File Offset: 0x00000314
		public void EnsureMinimum()
		{
			c00007f.m000136(this);
		}
	}
}
