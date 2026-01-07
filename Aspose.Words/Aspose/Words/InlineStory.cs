using System;
using Aspose.Words.NS012;
using Aspose.Words.Tables;

namespace Aspose.Words
{
	// Token: 0x02000061 RID: 97
	public abstract class InlineStory : CompositeNode, i000200, i000289
	{
		// Token: 0x060005B5 RID: 1461 RVA: 0x0000DA08 File Offset: 0x0000BC08
		internal InlineStory(DocumentBase doc, c0001fe runPr) : base(doc)
		{
			if (runPr == null)
			{
				throw new ArgumentNullException("runPr");
			}
			this.f000adb = runPr;
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060005B6 RID: 1462
		public abstract StoryType StoryType { get; }

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x0000DA28 File Offset: 0x0000BC28
		public Paragraph ParentParagraph
		{
			get
			{
				return (Paragraph)base.GetAncestor(typeof(Paragraph));
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x0000DA40 File Offset: 0x0000BC40
		public Paragraph FirstParagraph
		{
			get
			{
				return (Paragraph)base.GetChild(NodeType.Paragraph, 0, false);
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x0000DA50 File Offset: 0x0000BC50
		public Paragraph LastParagraph
		{
			get
			{
				return (Paragraph)base.GetChild(NodeType.Paragraph, -1, false);
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x0000DA60 File Offset: 0x0000BC60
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

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x0000DA7C File Offset: 0x0000BC7C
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

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x0000DA98 File Offset: 0x0000BC98
		public bool IsInsertRevision
		{
			get
			{
				return c000292.m000879(this);
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x0000DAA0 File Offset: 0x0000BCA0
		public bool IsDeleteRevision
		{
			get
			{
				return c000292.m00087a(this);
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x0000DAA8 File Offset: 0x0000BCA8
		internal c0001fe p00017e
		{
			get
			{
				return this.f000adb;
			}
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0000DAB0 File Offset: 0x0000BCB0
		internal void m001386(c0001fe p0)
		{
			this.f000adb = p0;
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0000DABC File Offset: 0x0000BCBC
		public override Node Clone(bool isCloneChildren)
		{
			InlineStory inlineStory = (InlineStory)base.Clone(isCloneChildren);
			inlineStory.f000adb = (c0001fe)this.f000adb.Clone();
			inlineStory.f001f07 = null;
			inlineStory.f001f08 = null;
			return inlineStory;
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0000DAFC File Offset: 0x0000BCFC
		public void EnsureMinimum()
		{
			c00007f.m000136(this);
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0000DB04 File Offset: 0x0000BD04
		protected override bool CanInsert(Node newChild, Node refChild, bool isAfter)
		{
			NodeType nodeType = newChild.NodeType;
			return nodeType == NodeType.Table || nodeType == NodeType.Paragraph;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0000DB24 File Offset: 0x0000BD24
		internal c0001fe m000875(bool p0)
		{
			return c000292.m000875(this, p0);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0000DB30 File Offset: 0x0000BD30
		c0001fe i000200.m0006d2()
		{
			return this.f000adb;
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0000DB38 File Offset: 0x0000BD38
		c0001fe i000289.m000871()
		{
			return this.f000adb;
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0000DB40 File Offset: 0x0000BD40
		Paragraph i000289.m000872()
		{
			return this.ParentParagraph;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0000DB48 File Offset: 0x0000BD48
		DocumentBase i000289.m000873()
		{
			return base.Document;
		}

		// Token: 0x04000354 RID: 852
		private c0001fe f000adb;

		// Token: 0x04000355 RID: 853
		private ParagraphCollection f001f07;

		// Token: 0x04000356 RID: 854
		private TableCollection f001f08;
	}
}
