using System;

namespace Aspose.Words.NS067
{
	// Token: 0x02000565 RID: 1381
	internal class c0005e7 : c0005d6
	{
		// Token: 0x06003550 RID: 13648 RVA: 0x001244D0 File Offset: 0x001226D0
		internal c0005e7(Node node) : base(0)
		{
			this.f000ca6 = node;
			node = node.ParentNode.ParentNode;
			switch (node.NodeType)
			{
			case NodeType.Comment:
				this.f000fa2 = StoryType.Comments;
				return;
			case NodeType.Footnote:
				this.f000fa2 = ((((Footnote)node).FootnoteType == FootnoteType.Footnote) ? StoryType.Footnotes : StoryType.Endnotes);
				return;
			default:
				return;
			}
		}

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x06003551 RID: 13649 RVA: 0x00124538 File Offset: 0x00122738
		internal override StoryType p000403
		{
			get
			{
				return this.f000fa2;
			}
		}

		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x06003552 RID: 13650 RVA: 0x00124540 File Offset: 0x00122740
		internal override int p00001b
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x06003553 RID: 13651 RVA: 0x00124544 File Offset: 0x00122744
		internal override string p00007c
		{
			get
			{
				return base.p00007c;
			}
		}

		// Token: 0x06003554 RID: 13652 RVA: 0x0012454C File Offset: 0x0012274C
		internal override c00057a m0013c4()
		{
			return base.m0013c5(new c0005e7(this.f000ca6));
		}

		// Token: 0x04002718 RID: 10008
		private readonly StoryType f000fa2;

		// Token: 0x04002719 RID: 10009
		internal readonly Node f000ca6;
	}
}
