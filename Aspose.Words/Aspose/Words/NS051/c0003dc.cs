using System;
using System.Diagnostics;
using System.Xml;
using System.Xml.XPath;

namespace Aspose.Words.NS051
{
	// Token: 0x02000432 RID: 1074
	internal class c0003dc : XPathNavigator
	{
		// Token: 0x060026C7 RID: 9927 RVA: 0x000D8C50 File Offset: 0x000D6E50
		internal c0003dc()
		{
			this.m0000c3();
		}

		// Token: 0x060026C8 RID: 9928 RVA: 0x000D8C74 File Offset: 0x000D6E74
		internal c0003dc(c0003d4 doc, c0003d3 currentNode)
		{
			if (currentNode == null)
			{
				throw new ArgumentNullException("currentNode");
			}
			if (currentNode.p0002ad != doc)
			{
				throw new ArgumentException(c0003d4.f0014ec);
			}
			this.m000bb4(null);
			this.f001526 = doc;
			this.m0000c3();
			this.f0014f5 = currentNode;
		}

		// Token: 0x060026C9 RID: 9929 RVA: 0x000D8CDC File Offset: 0x000D6EDC
		private c0003dc(c0003dc nav)
		{
			if (nav == null)
			{
				throw new ArgumentNullException("nav");
			}
			this.m000bb4(null);
			this.f001526 = nav.f001526;
			this.f0014f5 = nav.f0014f5;
			this.f001527 = nav.f001527;
			this.f001528 = nav.f001528;
		}

		// Token: 0x060026CA RID: 9930 RVA: 0x000D8D4C File Offset: 0x000D6F4C
		private void m0000c3()
		{
			this.m000bb4(null);
			this.f0014f5 = this.f001526.p0002b8;
			this.f001527 = -1;
		}

		// Token: 0x060026CB RID: 9931 RVA: 0x000D8D70 File Offset: 0x000D6F70
		[Conditional("TRACE")]
		internal void m000bb4(object p0)
		{
			if (!this.f001529)
			{
				return;
			}
			StackFrame stackFrame = new StackFrame(1, true);
			string name = stackFrame.GetMethod().Name;
			string text;
			if (this.f0014f5 == null)
			{
				text = "(null)";
			}
			else
			{
				text = this.f0014f5.p0000a1;
			}
			string text2;
			if (this.f0014f5 == null)
			{
				text2 = "(null)";
			}
			else
			{
				switch (this.f0014f5.p0002ab)
				{
				case enum0003d1.f000ade:
					text2 = "";
					goto IL_B1;
				case enum0003d1.f00008f:
					text2 = ((c0003de)this.f0014f5).p0002c2;
					goto IL_B1;
				case enum0003d1.f000aba:
					text2 = ((c0003db)this.f0014f5).p00007c;
					goto IL_B1;
				}
				text2 = this.f0014f5.m000b84(false).p0002a6;
			}
			IL_B1:
			Trace.WriteLine(string.Concat(new object[]
			{
				"oid=",
				this.GetHashCode(),
				",n=",
				text,
				",a=",
				this.f001527,
				",,v=",
				text2,
				",",
				p0
			}), "N!" + name);
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x060026CC RID: 9932 RVA: 0x000D8EAC File Offset: 0x000D70AC
		public override string LocalName
		{
			get
			{
				if (this.f001527 != -1)
				{
					this.m000bb4("att>" + this.f0014f5.p0002b2.get_p000013(this.f001527).p0000a1);
					return this.f001528.m000bb5(this.f0014f5.p0002b2.get_p000013(this.f001527).p0000a1);
				}
				this.m000bb4("node>" + this.f0014f5.p0000a1);
				return this.f001528.m000bb5(this.f0014f5.p0000a1);
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x060026CD RID: 9933 RVA: 0x000D8F48 File Offset: 0x000D7148
		public override string NamespaceURI
		{
			get
			{
				this.m000bb4(">");
				return this.f001528.m000bb5(string.Empty);
			}
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x060026CE RID: 9934 RVA: 0x000D8F68 File Offset: 0x000D7168
		public override string Name
		{
			get
			{
				this.m000bb4(">" + this.f0014f5.p0000a1);
				return this.f001528.m000bb5(this.f0014f5.p0000a1);
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x060026CF RID: 9935 RVA: 0x000D8F9C File Offset: 0x000D719C
		public override string Prefix
		{
			get
			{
				this.m000bb4(null);
				return this.f001528.m000bb5(string.Empty);
			}
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x060026D0 RID: 9936 RVA: 0x000D8FB8 File Offset: 0x000D71B8
		public override XPathNodeType NodeType
		{
			get
			{
				switch (this.f0014f5.p0002ab)
				{
				case enum0003d1.f000ade:
					this.m000bb4(">" + XPathNodeType.Root);
					return XPathNodeType.Root;
				case enum0003d1.f000a4b:
					if (this.f001527 != -1)
					{
						this.m000bb4(">" + XPathNodeType.Attribute);
						return XPathNodeType.Attribute;
					}
					this.m000bb4(">" + XPathNodeType.Element);
					return XPathNodeType.Element;
				case enum0003d1.f00008f:
					this.m000bb4(">" + XPathNodeType.Comment);
					return XPathNodeType.Comment;
				case enum0003d1.f000aba:
					this.m000bb4(">" + XPathNodeType.Text);
					return XPathNodeType.Text;
				default:
					throw new NotImplementedException(string.Intern("Internal error: Unhandled HtmlNodeType: ") + this.f0014f5.p0002ab);
				}
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x060026D1 RID: 9937 RVA: 0x000D9094 File Offset: 0x000D7294
		public override string Value
		{
			get
			{
				this.m000bb4("nt=" + this.f0014f5.p0002ab);
				switch (this.f0014f5.p0002ab)
				{
				case enum0003d1.f000ade:
					this.m000bb4(">");
					return "";
				case enum0003d1.f000a4b:
					if (this.f001527 != -1)
					{
						this.m000bb4(">" + this.f0014f5.p0002b2.get_p000013(this.f001527).p000158);
						return this.f0014f5.p0002b2.get_p000013(this.f001527).p000158;
					}
					return this.f0014f5.p0002a4;
				case enum0003d1.f00008f:
					this.m000bb4(">" + ((c0003de)this.f0014f5).p0002c2);
					return ((c0003de)this.f0014f5).p0002c2;
				case enum0003d1.f000aba:
					this.m000bb4(">" + ((c0003db)this.f0014f5).p00007c);
					return ((c0003db)this.f0014f5).p00007c;
				default:
					throw new NotImplementedException(string.Intern("Internal error: Unhandled HtmlNodeType: ") + this.f0014f5.p0002ab);
				}
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x060026D2 RID: 9938 RVA: 0x000D91E0 File Offset: 0x000D73E0
		public override string BaseURI
		{
			get
			{
				this.m000bb4(">");
				return this.f001528.m000bb5(string.Empty);
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x060026D3 RID: 9939 RVA: 0x000D9200 File Offset: 0x000D7400
		public override string XmlLang
		{
			get
			{
				this.m000bb4(null);
				return this.f001528.m000bb5(string.Empty);
			}
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x060026D4 RID: 9940 RVA: 0x000D921C File Offset: 0x000D741C
		public override bool IsEmptyElement
		{
			get
			{
				this.m000bb4(">" + !this.HasChildren);
				return !this.HasChildren;
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x060026D5 RID: 9941 RVA: 0x000D9248 File Offset: 0x000D7448
		public override XmlNameTable NameTable
		{
			get
			{
				this.m000bb4(null);
				return this.f001528;
			}
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x060026D6 RID: 9942 RVA: 0x000D9258 File Offset: 0x000D7458
		public override bool HasAttributes
		{
			get
			{
				this.m000bb4(">" + (this.f0014f5.p0002b2.p000006 > 0));
				return this.f0014f5.p0002b2.p000006 > 0;
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x060026D7 RID: 9943 RVA: 0x000D9298 File Offset: 0x000D7498
		public override bool HasChildren
		{
			get
			{
				this.m000bb4(">" + (this.f0014f5.p0002ae.p000006 > 0));
				return this.f0014f5.p0002ae.p000006 > 0;
			}
		}

		// Token: 0x060026D8 RID: 9944 RVA: 0x000D92D8 File Offset: 0x000D74D8
		public override bool MoveToNext()
		{
			if (this.f0014f5.p0002a7 == null)
			{
				this.m000bb4(">false");
				return false;
			}
			this.m000bb4("_c=" + this.f0014f5.m000b84(false).p0002a6);
			this.m000bb4("_n=" + this.f0014f5.p0002a7.m000b84(false).p0002a6);
			this.f0014f5 = this.f0014f5.p0002a7;
			this.m000bb4(">true");
			return true;
		}

		// Token: 0x060026D9 RID: 9945 RVA: 0x000D9364 File Offset: 0x000D7564
		public override bool MoveToPrevious()
		{
			if (this.f0014f5.p0002a8 == null)
			{
				this.m000bb4(">false");
				return false;
			}
			this.f0014f5 = this.f0014f5.p0002a8;
			this.m000bb4(">true");
			return true;
		}

		// Token: 0x060026DA RID: 9946 RVA: 0x000D93A0 File Offset: 0x000D75A0
		public override bool MoveToFirst()
		{
			if (this.f0014f5.p0002ac == null)
			{
				this.m000bb4(">false");
				return false;
			}
			if (this.f0014f5.p0002ac.p0002a9 == null)
			{
				this.m000bb4(">false");
				return false;
			}
			this.f0014f5 = this.f0014f5.p0002ac.p0002a9;
			this.m000bb4(">true");
			return true;
		}

		// Token: 0x060026DB RID: 9947 RVA: 0x000D9408 File Offset: 0x000D7608
		public override bool MoveToFirstChild()
		{
			if (!this.f0014f5.p0002b1)
			{
				this.m000bb4(">false");
				return false;
			}
			this.f0014f5 = this.f0014f5.p0002ae.get_p000013(0);
			this.m000bb4(">true");
			return true;
		}

		// Token: 0x060026DC RID: 9948 RVA: 0x000D9448 File Offset: 0x000D7648
		public override bool MoveToParent()
		{
			if (this.f0014f5.p0002ac == null)
			{
				this.m000bb4(">false");
				return false;
			}
			this.f0014f5 = this.f0014f5.p0002ac;
			this.m000bb4(">true");
			return true;
		}

		// Token: 0x060026DD RID: 9949 RVA: 0x000D9484 File Offset: 0x000D7684
		public override void MoveToRoot()
		{
			this.f0014f5 = this.f001526.p0002b8;
			this.m000bb4(null);
		}

		// Token: 0x060026DE RID: 9950 RVA: 0x000D94A0 File Offset: 0x000D76A0
		public override bool MoveTo(XPathNavigator other)
		{
			c0003dc c0003dc = other as c0003dc;
			if (c0003dc == null)
			{
				this.m000bb4(string.Intern(">false (nav is not an HtmlNodeNavigator)"));
				return false;
			}
			this.m000bb4(string.Concat(new object[]
			{
				"moveto oid=",
				c0003dc.GetHashCode(),
				", n:",
				c0003dc.f0014f5.p0000a1,
				", a:",
				c0003dc.f001527
			}));
			if (c0003dc.f001526 == this.f001526)
			{
				this.f0014f5 = c0003dc.f0014f5;
				this.f001527 = c0003dc.f001527;
				this.m000bb4(">true");
				return true;
			}
			this.m000bb4(">false (???)");
			return false;
		}

		// Token: 0x060026DF RID: 9951 RVA: 0x000D9560 File Offset: 0x000D7760
		public override bool MoveToId(string id)
		{
			this.m000bb4("id=" + id);
			c0003d3 c0003d = this.f001526.m000b99(id);
			if (c0003d == null)
			{
				this.m000bb4(">false");
				return false;
			}
			this.f0014f5 = c0003d;
			this.m000bb4(">true");
			return true;
		}

		// Token: 0x060026E0 RID: 9952 RVA: 0x000D95B0 File Offset: 0x000D77B0
		public override bool IsSamePosition(XPathNavigator other)
		{
			c0003dc c0003dc = other as c0003dc;
			if (c0003dc == null)
			{
				this.m000bb4(">false");
				return false;
			}
			this.m000bb4(">" + (c0003dc.f0014f5 == this.f0014f5));
			return c0003dc.f0014f5 == this.f0014f5;
		}

		// Token: 0x060026E1 RID: 9953 RVA: 0x000D9608 File Offset: 0x000D7808
		public override XPathNavigator Clone()
		{
			this.m000bb4(null);
			return new c0003dc(this);
		}

		// Token: 0x060026E2 RID: 9954 RVA: 0x000D9618 File Offset: 0x000D7818
		public override string GetAttribute(string localName, string namespaceURI)
		{
			this.m000bb4("localName=" + localName + ", namespaceURI=" + namespaceURI);
			c0003da c0003da = this.f0014f5.p0002b2.get_p000013(localName);
			if (c0003da == null)
			{
				this.m000bb4(">null");
				return null;
			}
			this.m000bb4(">" + c0003da.p000158);
			return c0003da.p000158;
		}

		// Token: 0x060026E3 RID: 9955 RVA: 0x000D967C File Offset: 0x000D787C
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			this.m000bb4("localName=" + localName + ", namespaceURI=" + namespaceURI);
			int num = this.f0014f5.p0002b2.m000bb8(localName);
			if (num == -1)
			{
				this.m000bb4(">false");
				return false;
			}
			this.f001527 = num;
			this.m000bb4(">true");
			return true;
		}

		// Token: 0x060026E4 RID: 9956 RVA: 0x000D96D8 File Offset: 0x000D78D8
		public override bool MoveToFirstAttribute()
		{
			if (!this.HasAttributes)
			{
				this.m000bb4(">false");
				return false;
			}
			this.f001527 = 0;
			this.m000bb4(">true");
			return true;
		}

		// Token: 0x060026E5 RID: 9957 RVA: 0x000D9704 File Offset: 0x000D7904
		public override bool MoveToNextAttribute()
		{
			this.m000bb4(null);
			if (this.f001527 >= this.f0014f5.p0002b2.p000006 - 1)
			{
				this.m000bb4(">false");
				return false;
			}
			this.f001527++;
			this.m000bb4(">true");
			return true;
		}

		// Token: 0x060026E6 RID: 9958 RVA: 0x000D975C File Offset: 0x000D795C
		public override string GetNamespace(string name)
		{
			this.m000bb4("name=" + name);
			return string.Empty;
		}

		// Token: 0x060026E7 RID: 9959 RVA: 0x000D9774 File Offset: 0x000D7974
		public override bool MoveToNamespace(string name)
		{
			this.m000bb4("name=" + name);
			return false;
		}

		// Token: 0x060026E8 RID: 9960 RVA: 0x000D9788 File Offset: 0x000D7988
		public override bool MoveToFirstNamespace(XPathNamespaceScope scope)
		{
			this.m000bb4(null);
			return false;
		}

		// Token: 0x060026E9 RID: 9961 RVA: 0x000D9794 File Offset: 0x000D7994
		public override bool MoveToNextNamespace(XPathNamespaceScope scope)
		{
			this.m000bb4(null);
			return false;
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x060026EA RID: 9962 RVA: 0x000D97A0 File Offset: 0x000D79A0
		internal c0003d3 p00018a
		{
			get
			{
				return this.f0014f5;
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x060026EB RID: 9963 RVA: 0x000D97A8 File Offset: 0x000D79A8
		internal c0003d4 p0002c1
		{
			get
			{
				return this.f001526;
			}
		}

		// Token: 0x04002025 RID: 8229
		private c0003d4 f001526 = new c0003d4();

		// Token: 0x04002026 RID: 8230
		private c0003d3 f0014f5;

		// Token: 0x04002027 RID: 8231
		private int f001527;

		// Token: 0x04002028 RID: 8232
		private c0003dd f001528 = new c0003dd();

		// Token: 0x04002029 RID: 8233
		internal bool f001529;
	}
}
