using System;
using System.Xml;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor.ElementProcessors
{
	// Token: 0x0200000B RID: 11
	public abstract class AbstractXmlNodeProcessor : IXmlNodeProcessor
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00002A78 File Offset: 0x00001A78
		public AbstractXmlNodeProcessor()
		{
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003F RID: 63
		public abstract string Name { get; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002A80 File Offset: 0x00001A80
		public virtual XmlNodeType[] AcceptNodeTypes
		{
			get
			{
				return AbstractXmlNodeProcessor.acceptNodes;
			}
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002A87 File Offset: 0x00001A87
		public virtual bool Accept(XmlNode node)
		{
			return node.Name == this.Name && Array.IndexOf<XmlNodeType>(this.AcceptNodeTypes, node.NodeType) != -1;
		}

		// Token: 0x06000042 RID: 66
		public abstract void Process(IXmlProcessorNodeList nodeList, IXmlProcessorEngine engine);

		// Token: 0x06000043 RID: 67 RVA: 0x00002AB5 File Offset: 0x00001AB5
		protected virtual bool IgnoreNode(XmlNode node)
		{
			return node.NodeType == XmlNodeType.Comment || node.NodeType == XmlNodeType.Entity || node.NodeType == XmlNodeType.EntityReference;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002AD4 File Offset: 0x00001AD4
		protected XmlElement GetNodeAsElement(XmlElement element, XmlNode child)
		{
			XmlElement xmlElement = child as XmlElement;
			if (xmlElement == null)
			{
				throw new XmlProcessorException("{0} expects XmlElement found {1}", new object[]
				{
					element.Name,
					child.NodeType
				});
			}
			return xmlElement;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002B18 File Offset: 0x00001B18
		protected string GetRequiredAttribute(XmlElement element, string attribute)
		{
			string text = element.GetAttribute(attribute).Trim();
			if (text == "")
			{
				throw new XmlProcessorException("'{0}' requires a non empty '{1}' attribute", new object[]
				{
					element.Name,
					attribute
				});
			}
			return text;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002B60 File Offset: 0x00001B60
		protected XmlNode ImportNode(XmlNode targetElement, XmlNode node)
		{
			if (targetElement.OwnerDocument != node.OwnerDocument)
			{
				return targetElement.OwnerDocument.ImportNode(node, true);
			}
			return node;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002B80 File Offset: 0x00001B80
		protected void AppendChild(XmlNode element, XmlNodeList nodes)
		{
			DefaultXmlProcessorNodeList defaultXmlProcessorNodeList = new DefaultXmlProcessorNodeList(nodes);
			while (defaultXmlProcessorNodeList.MoveNext())
			{
				XmlNode child = defaultXmlProcessorNodeList.Current;
				this.AppendChild(element, child);
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002BAB File Offset: 0x00001BAB
		protected void AppendChild(XmlNode element, string text)
		{
			this.AppendChild(element, this.CreateText(element, text));
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002BBC File Offset: 0x00001BBC
		protected void AppendChild(XmlNode element, XmlNode child)
		{
			element.AppendChild(this.ImportNode(element, child));
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002BD0 File Offset: 0x00001BD0
		protected void ReplaceNode(XmlNode element, XmlNode newNode, XmlNode oldNode)
		{
			if (newNode == oldNode)
			{
				return;
			}
			XmlNode newChild = this.ImportNode(element, newNode);
			element.ReplaceChild(newChild, oldNode);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00002BF4 File Offset: 0x00001BF4
		protected XmlText CreateText(XmlNode node, string content)
		{
			return node.OwnerDocument.CreateTextNode(content);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002C02 File Offset: 0x00001C02
		protected XmlDocumentFragment CreateFragment(XmlNode parentNode)
		{
			return parentNode.OwnerDocument.CreateDocumentFragment();
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002C0F File Offset: 0x00001C0F
		protected bool IsTextNode(XmlNode node)
		{
			return node.NodeType == XmlNodeType.Text || node.NodeType == XmlNodeType.CDATA;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002C25 File Offset: 0x00001C25
		protected void ReplaceItself(XmlNode newNode, XmlNode oldNode)
		{
			this.ReplaceNode(oldNode.ParentNode, newNode, oldNode);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002C35 File Offset: 0x00001C35
		protected void RemoveItSelf(XmlNode node)
		{
			node.ParentNode.RemoveChild(node);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002C44 File Offset: 0x00001C44
		protected void MoveChildNodes(XmlDocumentFragment fragment, XmlElement element)
		{
			while (element.ChildNodes.Count > 0)
			{
				fragment.AppendChild(element.ChildNodes[0]);
			}
		}

		// Token: 0x0400000D RID: 13
		private static readonly XmlNodeType[] acceptNodes = new XmlNodeType[]
		{
			XmlNodeType.Element
		};
	}
}
