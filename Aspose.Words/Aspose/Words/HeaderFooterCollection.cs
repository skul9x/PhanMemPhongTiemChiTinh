using System;

namespace Aspose.Words
{
	// Token: 0x0200005B RID: 91
	public class HeaderFooterCollection : NodeCollection
	{
		// Token: 0x0600059A RID: 1434 RVA: 0x0000D7D4 File Offset: 0x0000B9D4
		internal HeaderFooterCollection(CompositeNode parent) : base(parent, NodeType.HeaderFooter, false, true)
		{
		}

		// Token: 0x1700022B RID: 555
		public HeaderFooter this[int index]
		{
			get
			{
				return (HeaderFooter)base[index];
			}
		}

		// Token: 0x1700022C RID: 556
		public HeaderFooter this[HeaderFooterType headerFooterType]
		{
			get
			{
				for (int i = 0; i < base.Count; i++)
				{
					if (this[i].HeaderFooterType == headerFooterType)
					{
						return this[i];
					}
				}
				return null;
			}
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0000D828 File Offset: 0x0000BA28
		public void LinkToPrevious(bool isLinkToPrevious)
		{
			this.LinkToPrevious(HeaderFooterType.HeaderPrimary, isLinkToPrevious);
			this.LinkToPrevious(HeaderFooterType.HeaderFirst, isLinkToPrevious);
			this.LinkToPrevious(HeaderFooterType.HeaderEven, isLinkToPrevious);
			this.LinkToPrevious(HeaderFooterType.FooterPrimary, isLinkToPrevious);
			this.LinkToPrevious(HeaderFooterType.FooterFirst, isLinkToPrevious);
			this.LinkToPrevious(HeaderFooterType.FooterEven, isLinkToPrevious);
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0000D85C File Offset: 0x0000BA5C
		public void LinkToPrevious(HeaderFooterType headerFooterType, bool isLinkToPrevious)
		{
			HeaderFooter headerFooter = this[headerFooterType];
			if (headerFooter == null)
			{
				headerFooter = new HeaderFooter(base.p000288.Document, headerFooterType);
				base.Add(headerFooter);
			}
			headerFooter.IsLinkedToPrevious = isLinkToPrevious;
		}
	}
}
