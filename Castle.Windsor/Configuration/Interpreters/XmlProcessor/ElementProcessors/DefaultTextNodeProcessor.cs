using System;
using System.Text.RegularExpressions;
using System.Xml;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor.ElementProcessors
{
	// Token: 0x02000010 RID: 16
	public class DefaultTextNodeProcessor : AbstractXmlNodeProcessor
	{
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003070 File Offset: 0x00002070
		public override string Name
		{
			get
			{
				return "#text";
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00003077 File Offset: 0x00002077
		public override XmlNodeType[] AcceptNodeTypes
		{
			get
			{
				return DefaultTextNodeProcessor.acceptNodes;
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003080 File Offset: 0x00002080
		public override void Process(IXmlProcessorNodeList nodeList, IXmlProcessorEngine engine)
		{
			XmlCharacterData xmlCharacterData = nodeList.Current as XmlCharacterData;
			this.ProcessString(xmlCharacterData, xmlCharacterData.Value, engine);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x000030A8 File Offset: 0x000020A8
		public void ProcessString(XmlNode node, string value, IXmlProcessorEngine engine)
		{
			XmlDocumentFragment xmlDocumentFragment = base.CreateFragment(node);
			int num = 0;
			Match match;
			while ((match = DefaultTextNodeProcessor.PropertyValidationRegExp.Match(value, num)).Success)
			{
				if (num < match.Index)
				{
					base.AppendChild(xmlDocumentFragment, value.Substring(num, match.Index - num));
				}
				string value2 = match.Groups[1].Value;
				string value3 = match.Groups[2].Value;
				XmlNode property = engine.GetProperty(value3);
				if (property != null)
				{
					if (node.ParentNode != null)
					{
						this.MoveAttributes(node.ParentNode as XmlElement, property as XmlElement);
					}
					base.AppendChild(xmlDocumentFragment, property.ChildNodes);
				}
				else if (this.IsRequiredProperty(value2))
				{
					throw new XmlProcessorException(string.Format("Required configuration property {0} not found", value3), new object[0]);
				}
				num = match.Index + match.Length;
			}
			if (num > 0 && num < value.Length)
			{
				base.AppendChild(xmlDocumentFragment, value.Substring(num, value.Length - num));
			}
			if (num > 0)
			{
				if (node.NodeType == XmlNodeType.Attribute)
				{
					node.Value = xmlDocumentFragment.InnerText.Trim();
					return;
				}
				base.ReplaceNode(node.ParentNode, xmlDocumentFragment, node);
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000031DD File Offset: 0x000021DD
		private bool IsRequiredProperty(string propRef)
		{
			return propRef.StartsWith("#{");
		}

		// Token: 0x06000069 RID: 105 RVA: 0x000031EC File Offset: 0x000021EC
		private void MoveAttributes(XmlElement targetElement, XmlElement srcElement)
		{
			for (int i = srcElement.Attributes.Count - 1; i > -1; i--)
			{
				XmlAttribute node = base.ImportNode(targetElement, srcElement.Attributes[i]) as XmlAttribute;
				targetElement.Attributes.Append(node);
			}
		}

		// Token: 0x04000015 RID: 21
		private static readonly XmlNodeType[] acceptNodes = new XmlNodeType[]
		{
			XmlNodeType.CDATA,
			XmlNodeType.Text
		};

		// Token: 0x04000016 RID: 22
		private static readonly Regex PropertyValidationRegExp = new Regex("(\\#!?\\{\\s*((?:\\w|\\.)+)\\s*\\})", RegexOptions.Compiled);
	}
}
