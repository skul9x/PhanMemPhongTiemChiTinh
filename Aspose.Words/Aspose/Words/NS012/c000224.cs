using System;
using System.Xml;
using System.Xml.XPath;

namespace Aspose.Words.NS012
{
	// Token: 0x02000165 RID: 357
	internal class c000224 : XPathNavigator
	{
		// Token: 0x06000DCB RID: 3531 RVA: 0x00037EB0 File Offset: 0x000360B0
		public c000224(Node node)
		{
			this.f0004d9 = node.Document;
			this.f000b01 = node;
			this.f000b02 = new NameTable();
			this.f000b02.Add(string.Empty);
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x00037EE8 File Offset: 0x000360E8
		private c000224(c000224 src)
		{
			this.f0004d9 = src.f0004d9;
			this.f000b01 = src.f000b01;
			this.f000b02 = src.f000b02;
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x00037F14 File Offset: 0x00036114
		public override XPathNodeType NodeType
		{
			get
			{
				NodeType nodeType = this.f000b01.NodeType;
				if (nodeType == Aspose.Words.NodeType.Document || nodeType == Aspose.Words.NodeType.GlossaryDocument)
				{
					return XPathNodeType.Root;
				}
				return XPathNodeType.Element;
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x00037F3C File Offset: 0x0003613C
		public override string LocalName
		{
			get
			{
				this.f000b02.Add(this.Name);
				return this.f000b02.Get(this.Name);
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x00037F64 File Offset: 0x00036164
		public override string Name
		{
			get
			{
				return this.f000b01.GetType().Name;
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x00037F78 File Offset: 0x00036178
		public override string Prefix
		{
			get
			{
				return this.f000b02.Get(string.Empty);
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x00037F8C File Offset: 0x0003618C
		public override string NamespaceURI
		{
			get
			{
				return this.f000b02.Get(string.Empty);
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000DD2 RID: 3538 RVA: 0x00037FA0 File Offset: 0x000361A0
		public override string Value
		{
			get
			{
				return this.f000b01.GetText();
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x00037FB0 File Offset: 0x000361B0
		public override string BaseURI
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x00037FB8 File Offset: 0x000361B8
		public override string XmlLang
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x00037FC0 File Offset: 0x000361C0
		public override bool IsEmptyElement
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x00037FC4 File Offset: 0x000361C4
		public override XmlNameTable NameTable
		{
			get
			{
				return this.f000b02;
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x00037FCC File Offset: 0x000361CC
		public override bool HasAttributes
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x00037FD0 File Offset: 0x000361D0
		public override bool HasChildren
		{
			get
			{
				return this.f000b01.IsComposite && ((CompositeNode)this.f000b01).FirstChild != null;
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x00037FF8 File Offset: 0x000361F8
		public Node p00018a
		{
			get
			{
				return this.f000b01;
			}
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x00038000 File Offset: 0x00036200
		public override XPathNavigator Clone()
		{
			return new c000224(this);
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x00038008 File Offset: 0x00036208
		public override string GetAttribute(string localName, string namespaceURI)
		{
			return string.Empty;
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x00038010 File Offset: 0x00036210
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			return false;
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x00038014 File Offset: 0x00036214
		public override bool MoveToFirstAttribute()
		{
			return false;
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x00038018 File Offset: 0x00036218
		public override bool MoveToNextAttribute()
		{
			return false;
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0003801C File Offset: 0x0003621C
		public override string GetNamespace(string name)
		{
			return string.Empty;
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x00038024 File Offset: 0x00036224
		public override bool MoveToNamespace(string name)
		{
			return false;
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x00038028 File Offset: 0x00036228
		public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
		{
			return false;
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x0003802C File Offset: 0x0003622C
		public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
		{
			return false;
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x00038030 File Offset: 0x00036230
		public override bool MoveToNext()
		{
			return this.m00072e(this.f000b01.NextSibling);
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x00038044 File Offset: 0x00036244
		public override bool MoveToPrevious()
		{
			return this.m00072e(this.f000b01.PreviousSibling);
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x00038058 File Offset: 0x00036258
		public override bool MoveToFirst()
		{
			return this.f000b01.ParentNode != null && this.m00072e(this.f000b01.ParentNode.FirstChild);
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x00038080 File Offset: 0x00036280
		public override bool MoveToFirstChild()
		{
			return this.f000b01.IsComposite && this.m00072e(((CompositeNode)this.f000b01).FirstChild);
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x000380A8 File Offset: 0x000362A8
		public override bool MoveToParent()
		{
			return this.m00072e(this.f000b01.ParentNode);
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x000380BC File Offset: 0x000362BC
		public override void MoveToRoot()
		{
			this.m00072e(this.f0004d9);
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x000380CC File Offset: 0x000362CC
		public override bool MoveTo(XPathNavigator other)
		{
			return this.m00072e(((c000224)other).f000b01);
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x000380E0 File Offset: 0x000362E0
		public override bool MoveToId(string id)
		{
			return false;
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x000380E4 File Offset: 0x000362E4
		public override bool IsSamePosition(XPathNavigator other)
		{
			return this.f000b01 == ((c000224)other).f000b01;
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x000380FC File Offset: 0x000362FC
		private bool m00072e(Node p0)
		{
			if (p0 != null)
			{
				this.f000b01 = p0;
				return true;
			}
			return false;
		}

		// Token: 0x04000B21 RID: 2849
		private readonly DocumentBase f0004d9;

		// Token: 0x04000B22 RID: 2850
		private Node f000b01;

		// Token: 0x04000B23 RID: 2851
		private readonly NameTable f000b02;
	}
}
