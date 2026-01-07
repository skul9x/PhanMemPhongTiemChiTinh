using System;
using System.Diagnostics;
using Aspose.Words.NS012;

namespace Aspose.Words
{
	// Token: 0x02000658 RID: 1624
	public class Section : CompositeNode, i000187
	{
		// Token: 0x06003E7B RID: 15995 RVA: 0x00144D48 File Offset: 0x00142F48
		public Section(DocumentBase doc) : this(doc, new c0001e0())
		{
		}

		// Token: 0x06003E7C RID: 15996 RVA: 0x00144D58 File Offset: 0x00142F58
		internal Section(DocumentBase doc, c0001e0 sectPr) : base(doc)
		{
			this.f0006b1 = sectPr;
		}

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x06003E7D RID: 15997 RVA: 0x00144D68 File Offset: 0x00142F68
		public override NodeType NodeType
		{
			get
			{
				return NodeType.Section;
			}
		}

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x06003E7E RID: 15998 RVA: 0x00144D6C File Offset: 0x00142F6C
		public Body Body
		{
			get
			{
				return (Body)base.GetChild(NodeType.Body, 0, false);
			}
		}

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x06003E7F RID: 15999 RVA: 0x00144D7C File Offset: 0x00142F7C
		public HeaderFooterCollection HeadersFooters
		{
			get
			{
				if (this.f001f10 == null)
				{
					this.f001f10 = new HeaderFooterCollection(this);
				}
				return this.f001f10;
			}
		}

		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x06003E80 RID: 16000 RVA: 0x00144D98 File Offset: 0x00142F98
		public PageSetup PageSetup
		{
			get
			{
				if (this.f0016c7 == null)
				{
					this.f0016c7 = new PageSetup(this, base.Document.p000619);
				}
				return this.f0016c7;
			}
		}

		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x06003E81 RID: 16001 RVA: 0x00144DC0 File Offset: 0x00142FC0
		// (set) Token: 0x06003E82 RID: 16002 RVA: 0x00144DD0 File Offset: 0x00142FD0
		public bool ProtectedForForms
		{
			get
			{
				return !this.PageSetup.p000310;
			}
			set
			{
				this.PageSetup.p000310 = !value;
			}
		}

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x06003E83 RID: 16003 RVA: 0x00144DE4 File Offset: 0x00142FE4
		internal c0001e0 p0000ae
		{
			get
			{
				return this.f0006b1;
			}
		}

		// Token: 0x06003E84 RID: 16004 RVA: 0x00144DEC File Offset: 0x00142FEC
		public Section Clone()
		{
			return (Section)this.Clone(true);
		}

		// Token: 0x06003E85 RID: 16005 RVA: 0x00144DFC File Offset: 0x00142FFC
		public override Node Clone(bool isCloneChildren)
		{
			Section section = (Section)base.Clone(isCloneChildren);
			section.f0006b1 = (c0001e0)this.f0006b1.Clone();
			section.f0016c7 = null;
			section.f001f10 = null;
			return section;
		}

		// Token: 0x06003E86 RID: 16006 RVA: 0x00144E3C File Offset: 0x0014303C
		public override bool Accept(DocumentVisitor visitor)
		{
			switch (visitor.VisitSectionStart(this))
			{
			case VisitorAction.SkipThisNode:
				return true;
			case VisitorAction.Stop:
				return false;
			}
			return base.m001371(visitor) && Node.m000c34(visitor.VisitSectionEnd(this));
		}

		// Token: 0x06003E87 RID: 16007 RVA: 0x00144E80 File Offset: 0x00143080
		public void PrependContent(Section sourceSection)
		{
			this.m00139c(sourceSection, false);
		}

		// Token: 0x06003E88 RID: 16008 RVA: 0x00144E8C File Offset: 0x0014308C
		public void AppendContent(Section sourceSection)
		{
			this.m00139c(sourceSection, true);
		}

		// Token: 0x06003E89 RID: 16009 RVA: 0x00144E98 File Offset: 0x00143098
		public void ClearContent()
		{
			this.ClearHeadersFooters();
			this.Body.RemoveAllChildren();
			this.Body.EnsureMinimum();
		}

		// Token: 0x06003E8A RID: 16010 RVA: 0x00144EB8 File Offset: 0x001430B8
		public void ClearHeadersFooters()
		{
			for (Node node = base.FirstChild; node != null; node = node.NextSibling)
			{
				if (node.NodeType == NodeType.HeaderFooter)
				{
					((HeaderFooter)node).RemoveAllChildren();
				}
			}
		}

		// Token: 0x06003E8B RID: 16011 RVA: 0x00144EEC File Offset: 0x001430EC
		public void DeleteHeaderFooterShapes()
		{
			for (Node node = base.FirstChild; node != null; node = node.NextSibling)
			{
				if (node.NodeType == NodeType.HeaderFooter)
				{
					((HeaderFooter)node).DeleteShapes();
				}
			}
		}

		// Token: 0x06003E8C RID: 16012 RVA: 0x00144F20 File Offset: 0x00143120
		public void EnsureMinimum()
		{
			Body body = this.Body;
			if (body == null)
			{
				body = (Body)base.AppendChild(new Body(base.Document));
			}
			body.EnsureMinimum();
		}

		// Token: 0x06003E8D RID: 16013 RVA: 0x00144F54 File Offset: 0x00143154
		internal Story m00139b(StoryType p0)
		{
			for (Node node = base.FirstChild; node != null; node = node.NextSibling)
			{
				if (((Story)node).StoryType == p0)
				{
					return (Story)node;
				}
			}
			return null;
		}

		// Token: 0x06003E8E RID: 16014 RVA: 0x00144F8C File Offset: 0x0014318C
		protected override bool CanInsert(Node newChild, Node refChild, bool isAfter)
		{
			switch (newChild.NodeType)
			{
			case NodeType.Body:
			case NodeType.HeaderFooter:
			{
				StoryType storyType = ((Story)newChild).StoryType;
				return this.m00139b(storyType) == null;
			}
			default:
				return false;
			}
		}

		// Token: 0x06003E8F RID: 16015 RVA: 0x00144FCC File Offset: 0x001431CC
		private void m00139c(Section p0, bool p1)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("sourceSection");
			}
			Body body = p0.Body;
			if (body == null)
			{
				return;
			}
			Body body2 = this.Body;
			if (body2 == null)
			{
				body2 = (Body)base.AppendChild(new Body(base.Document));
			}
			body = (Body)base.Document.ImportNode(body, true);
			Node p2 = p1 ? body2.LastParagraph : null;
			body2.m000b8a(body.FirstChild, null, p2);
		}

		// Token: 0x06003E90 RID: 16016 RVA: 0x00145044 File Offset: 0x00143244
		object i000187.m000537(int p0)
		{
			return this.f0006b1.m0006ed(p0);
		}

		// Token: 0x06003E91 RID: 16017 RVA: 0x00145054 File Offset: 0x00143254
		object i000187.m000538(int p0)
		{
			if (p0 == 2600)
			{
				return base.Document.p000619.f0009f1.m0006a1(p0);
			}
			return c0001e0.m0012dd(p0);
		}

		// Token: 0x06003E92 RID: 16018 RVA: 0x0014507C File Offset: 0x0014327C
		void i000187.m000539(int p0, object p1)
		{
			this.m000539(p0, p1);
		}

		// Token: 0x06003E93 RID: 16019 RVA: 0x00145088 File Offset: 0x00143288
		void i000187.m00053a()
		{
			this.m00053a();
		}

		// Token: 0x06003E94 RID: 16020 RVA: 0x00145090 File Offset: 0x00143290
		internal void m000539(int p0, object p1)
		{
			if (p0 == 2600)
			{
				base.Document.p000619.f0009f1.SetAttr(p0, p1);
				return;
			}
			this.f0006b1.SetAttr(p0, p1);
		}

		// Token: 0x06003E95 RID: 16021 RVA: 0x001450C0 File Offset: 0x001432C0
		internal void m00053a()
		{
			this.f0006b1.ClearAttrs();
		}

		// Token: 0x06003E96 RID: 16022 RVA: 0x001450D0 File Offset: 0x001432D0
		[Conditional("ASPOSE_EDITOR")]
		private static void m000c65(c000212 p0, Section p1)
		{
		}

		// Token: 0x04002CC1 RID: 11457
		private c0001e0 f0006b1;

		// Token: 0x04002CC2 RID: 11458
		private PageSetup f0016c7;

		// Token: 0x04002CC3 RID: 11459
		private HeaderFooterCollection f001f10;
	}
}
