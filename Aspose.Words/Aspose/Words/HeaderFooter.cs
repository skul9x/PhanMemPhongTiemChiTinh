using System;
using Aspose.Words.NS012;

namespace Aspose.Words
{
	// Token: 0x0200005A RID: 90
	public class HeaderFooter : Story
	{
		// Token: 0x06000592 RID: 1426 RVA: 0x0000D708 File Offset: 0x0000B908
		public HeaderFooter(DocumentBase doc, HeaderFooterType headerFooterType) : base(doc, c00007f.m000142(headerFooterType))
		{
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x0000D718 File Offset: 0x0000B918
		public override NodeType NodeType
		{
			get
			{
				return NodeType.HeaderFooter;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x0000D71C File Offset: 0x0000B91C
		public Section ParentSection
		{
			get
			{
				return (Section)base.ParentNode;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x0000D72C File Offset: 0x0000B92C
		public HeaderFooterType HeaderFooterType
		{
			get
			{
				return c00007f.m000143(base.StoryType);
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0000D73C File Offset: 0x0000B93C
		public bool IsHeader
		{
			get
			{
				return this.HeaderFooterType == HeaderFooterType.HeaderPrimary || this.HeaderFooterType == HeaderFooterType.HeaderFirst || this.HeaderFooterType == HeaderFooterType.HeaderEven;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x0000D75C File Offset: 0x0000B95C
		// (set) Token: 0x06000598 RID: 1432 RVA: 0x0000D768 File Offset: 0x0000B968
		public bool IsLinkedToPrevious
		{
			get
			{
				return !base.HasChildNodes;
			}
			set
			{
				if (value)
				{
					base.RemoveAllChildren();
					return;
				}
				if (!base.HasChildNodes)
				{
					base.AppendChild(new Paragraph(base.Document));
				}
			}
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0000D790 File Offset: 0x0000B990
		public override bool Accept(DocumentVisitor visitor)
		{
			switch (visitor.VisitHeaderFooterStart(this))
			{
			case VisitorAction.SkipThisNode:
				return true;
			case VisitorAction.Stop:
				return false;
			}
			return base.m001371(visitor) && Node.m000c34(visitor.VisitHeaderFooterEnd(this));
		}
	}
}
