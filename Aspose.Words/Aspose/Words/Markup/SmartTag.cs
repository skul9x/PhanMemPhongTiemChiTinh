using System;
using System.Diagnostics;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.Markup
{
	// Token: 0x02000072 RID: 114
	public class SmartTag : CompositeNode
	{
		// Token: 0x06000655 RID: 1621 RVA: 0x0000F1EC File Offset: 0x0000D3EC
		public SmartTag(DocumentBase doc) : base(doc)
		{
			this.f000bc6 = new CustomXmlPropertyCollection();
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x0000F218 File Offset: 0x0000D418
		public override NodeType NodeType
		{
			get
			{
				return NodeType.SmartTag;
			}
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x0000F21C File Offset: 0x0000D41C
		internal void m000f3b(SmartTag p0)
		{
			string text = this.f001f09;
			this.f001f09 = p0.f001f09;
			p0.f001f09 = text;
			string text2 = this.f000aeb;
			this.f000aeb = p0.f000aeb;
			p0.f000aeb = text2;
			CustomXmlPropertyCollection customXmlPropertyCollection = this.f000bc6;
			this.f000bc6 = p0.f000bc6;
			p0.f000bc6 = customXmlPropertyCollection;
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x0000F278 File Offset: 0x0000D478
		public override Node Clone(bool isCloneChildren)
		{
			SmartTag smartTag = (SmartTag)base.Clone(isCloneChildren);
			smartTag.f000bc6 = this.f000bc6.m0000f3();
			return smartTag;
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x0000F2A4 File Offset: 0x0000D4A4
		public override bool Accept(DocumentVisitor visitor)
		{
			switch (visitor.VisitSmartTagStart(this))
			{
			case VisitorAction.SkipThisNode:
				return true;
			case VisitorAction.Stop:
				return false;
			}
			return base.m001371(visitor) && Node.m000c34(visitor.VisitSmartTagEnd(this));
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0000F2E8 File Offset: 0x0000D4E8
		protected override bool CanInsert(Node newChild, Node refChild, bool isAfter)
		{
			return c000292.m00087b(newChild.NodeType);
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x0000F2F8 File Offset: 0x0000D4F8
		// (set) Token: 0x0600065C RID: 1628 RVA: 0x0000F300 File Offset: 0x0000D500
		public string Element
		{
			get
			{
				return this.f001f09;
			}
			set
			{
				c0001c3.m000650(value, "Element");
				this.f001f09 = value;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0000F314 File Offset: 0x0000D514
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x0000F31C File Offset: 0x0000D51C
		public string Uri
		{
			get
			{
				return this.f000aeb;
			}
			set
			{
				c0001c3.m000650(value, "Uri");
				this.f000aeb = value;
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x0000F330 File Offset: 0x0000D530
		public CustomXmlPropertyCollection Properties
		{
			get
			{
				return this.f000bc6;
			}
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0000F338 File Offset: 0x0000D538
		[Conditional("ASPOSE_EDITOR")]
		private static void m000c65(CustomXmlPropertyCollection p0, object p1)
		{
		}

		// Token: 0x040003CC RID: 972
		private string f001f09 = "";

		// Token: 0x040003CD RID: 973
		private string f000aeb = "";

		// Token: 0x040003CE RID: 974
		private CustomXmlPropertyCollection f000bc6;
	}
}
