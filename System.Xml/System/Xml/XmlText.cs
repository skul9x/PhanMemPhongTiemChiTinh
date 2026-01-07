using System;
using System.Xml.XPath;

namespace System.Xml
{
	/// <summary>Represents the text content of an element or attribute.</summary>
	// Token: 0x0200011E RID: 286
	public class XmlText : XmlCharacterData
	{
		// Token: 0x06001436 RID: 5174 RVA: 0x00053C98 File Offset: 0x00051E98
		internal XmlText(string strData) : this(strData, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlText" /> class.</summary>
		/// <param name="strData">The content of the node; see the <see cref="P:System.Xml.XmlText.Value" /> property.</param>
		/// <param name="doc">The parent XML document.</param>
		// Token: 0x06001437 RID: 5175 RVA: 0x00053CA2 File Offset: 0x00051EA2
		protected internal XmlText(string strData, XmlDocument doc) : base(strData, doc)
		{
		}

		/// <summary>Gets the qualified name of the node.</summary>
		/// <returns>For text nodes, this property returns #text.</returns>
		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06001438 RID: 5176 RVA: 0x00053CAC File Offset: 0x00051EAC
		public override string Name
		{
			get
			{
				return this.OwnerDocument.strTextName;
			}
		}

		/// <summary>Gets the local name of the node.</summary>
		/// <returns>For text nodes, this property returns #text.</returns>
		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06001439 RID: 5177 RVA: 0x00053CB9 File Offset: 0x00051EB9
		public override string LocalName
		{
			get
			{
				return this.OwnerDocument.strTextName;
			}
		}

		/// <summary>Gets the type of the current node.</summary>
		/// <returns>For text nodes, this value is XmlNodeType.Text.</returns>
		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x0600143A RID: 5178 RVA: 0x00053CC6 File Offset: 0x00051EC6
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Text;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x00053CCC File Offset: 0x00051ECC
		public override XmlNode ParentNode
		{
			get
			{
				XmlNodeType nodeType = this.parentNode.NodeType;
				if (nodeType - XmlNodeType.Text > 1)
				{
					if (nodeType == XmlNodeType.Document)
					{
						return null;
					}
					if (nodeType - XmlNodeType.Whitespace > 1)
					{
						return this.parentNode;
					}
				}
				XmlNode parentNode = this.parentNode.parentNode;
				while (parentNode.IsText)
				{
					parentNode = parentNode.parentNode;
				}
				return parentNode;
			}
		}

		/// <summary>Creates a duplicate of this node.</summary>
		/// <returns>The cloned node.</returns>
		/// <param name="deep">true to recursively clone the subtree under the specified node; false to clone only the node itself. </param>
		// Token: 0x0600143C RID: 5180 RVA: 0x00053D20 File Offset: 0x00051F20
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateTextNode(this.Data);
		}

		/// <summary>Gets or sets the value of the node.</summary>
		/// <returns>The content of the text node.</returns>
		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x0600143D RID: 5181 RVA: 0x00053D33 File Offset: 0x00051F33
		// (set) Token: 0x0600143E RID: 5182 RVA: 0x00053D3C File Offset: 0x00051F3C
		public override string Value
		{
			get
			{
				return this.Data;
			}
			set
			{
				this.Data = value;
				XmlNode parentNode = this.parentNode;
				if (parentNode != null && parentNode.NodeType == XmlNodeType.Attribute)
				{
					XmlUnspecifiedAttribute xmlUnspecifiedAttribute = parentNode as XmlUnspecifiedAttribute;
					if (xmlUnspecifiedAttribute != null && !xmlUnspecifiedAttribute.Specified)
					{
						xmlUnspecifiedAttribute.SetSpecified(true);
					}
				}
			}
		}

		/// <summary>Splits the node into two nodes at the specified offset, keeping both in the tree as siblings.</summary>
		/// <returns>The new node.</returns>
		/// <param name="offset">The offset at which to split the node. </param>
		// Token: 0x0600143F RID: 5183 RVA: 0x00053D7C File Offset: 0x00051F7C
		public virtual XmlText SplitText(int offset)
		{
			XmlNode parentNode = this.ParentNode;
			int length = this.Length;
			if (offset > length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (parentNode == null)
			{
				throw new InvalidOperationException(Res.GetString("Xdom_TextNode_SplitText"));
			}
			int count = length - offset;
			string text = this.Substring(offset, count);
			this.DeleteData(offset, count);
			XmlText xmlText = this.OwnerDocument.CreateTextNode(text);
			parentNode.InsertAfter(xmlText, this);
			return xmlText;
		}

		/// <summary>Saves the node to the specified <see cref="T:System.Xml.XmlWriter" />.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x06001440 RID: 5184 RVA: 0x00053DE8 File Offset: 0x00051FE8
		public override void WriteTo(XmlWriter w)
		{
			w.WriteString(this.Data);
		}

		/// <summary>Saves all the children of the node to the specified <see cref="T:System.Xml.XmlWriter" />. XmlText nodes do not have children, so this method has no effect.</summary>
		/// <param name="w">The XmlWriter to which you want to save. </param>
		// Token: 0x06001441 RID: 5185 RVA: 0x00053DF6 File Offset: 0x00051FF6
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06001442 RID: 5186 RVA: 0x00053DF8 File Offset: 0x00051FF8
		internal override XPathNodeType XPNodeType
		{
			get
			{
				return XPathNodeType.Text;
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06001443 RID: 5187 RVA: 0x00053DFB File Offset: 0x00051FFB
		internal override bool IsText
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06001444 RID: 5188 RVA: 0x00053DFE File Offset: 0x00051FFE
		public override XmlNode PreviousText
		{
			get
			{
				if (this.parentNode.IsText)
				{
					return this.parentNode;
				}
				return null;
			}
		}
	}
}
