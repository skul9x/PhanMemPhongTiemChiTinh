using System;
using Aspose.Words.Tables;

namespace Aspose.Words
{
	// Token: 0x0200065D RID: 1629
	public abstract class Story : CompositeNode
	{
		// Token: 0x06003EBC RID: 16060 RVA: 0x001453C4 File Offset: 0x001435C4
		internal Story(DocumentBase doc, StoryType storyType) : base(doc)
		{
			this.f000fa2 = storyType;
		}

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x06003EBD RID: 16061 RVA: 0x001453D4 File Offset: 0x001435D4
		public StoryType StoryType
		{
			get
			{
				return this.f000fa2;
			}
		}

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x06003EBE RID: 16062 RVA: 0x001453DC File Offset: 0x001435DC
		public Paragraph FirstParagraph
		{
			get
			{
				return (Paragraph)base.GetChild(NodeType.Paragraph, 0, false);
			}
		}

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x06003EBF RID: 16063 RVA: 0x001453EC File Offset: 0x001435EC
		public Paragraph LastParagraph
		{
			get
			{
				return (Paragraph)base.GetChild(NodeType.Paragraph, -1, false);
			}
		}

		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x06003EC0 RID: 16064 RVA: 0x001453FC File Offset: 0x001435FC
		public ParagraphCollection Paragraphs
		{
			get
			{
				if (this.f001f07 == null)
				{
					this.f001f07 = new ParagraphCollection(this);
				}
				return this.f001f07;
			}
		}

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x06003EC1 RID: 16065 RVA: 0x00145418 File Offset: 0x00143618
		public TableCollection Tables
		{
			get
			{
				if (this.f001f08 == null)
				{
					this.f001f08 = new TableCollection(this);
				}
				return this.f001f08;
			}
		}

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x06003EC2 RID: 16066 RVA: 0x00145434 File Offset: 0x00143634
		internal bool p0001f7
		{
			get
			{
				Node firstChild = base.FirstChild;
				return firstChild != null && firstChild == base.LastChild && firstChild.GetText() == ControlChar.SectionBreak;
			}
		}

		// Token: 0x06003EC3 RID: 16067 RVA: 0x00145468 File Offset: 0x00143668
		public override Node Clone(bool isCloneChildren)
		{
			Story story = (Story)base.Clone(isCloneChildren);
			story.f001f07 = null;
			story.f001f08 = null;
			return story;
		}

		// Token: 0x06003EC4 RID: 16068 RVA: 0x00145494 File Offset: 0x00143694
		public void DeleteShapes()
		{
			NodeCollection childNodes = base.GetChildNodes(NodeType.GroupShape, true, false);
			childNodes.Clear();
			NodeCollection childNodes2 = base.GetChildNodes(NodeType.Shape, true, false);
			childNodes2.Clear();
		}

		// Token: 0x06003EC5 RID: 16069 RVA: 0x001454C4 File Offset: 0x001436C4
		protected override bool CanInsert(Node newChild, Node refChild, bool isAfter)
		{
			NodeType nodeType = newChild.NodeType;
			return nodeType == NodeType.Table || nodeType == NodeType.Paragraph;
		}

		// Token: 0x04002CD6 RID: 11478
		private readonly StoryType f000fa2;

		// Token: 0x04002CD7 RID: 11479
		private ParagraphCollection f001f07;

		// Token: 0x04002CD8 RID: 11480
		private TableCollection f001f08;
	}
}
