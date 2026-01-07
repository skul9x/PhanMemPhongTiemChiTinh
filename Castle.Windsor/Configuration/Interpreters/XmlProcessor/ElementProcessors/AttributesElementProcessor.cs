using System;
using System.Xml;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor.ElementProcessors
{
	// Token: 0x0200000D RID: 13
	public class AttributesElementProcessor : AbstractXmlNodeProcessor
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002D46 File Offset: 0x00001D46
		public override string Name
		{
			get
			{
				return "attributes";
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002D50 File Offset: 0x00001D50
		public override void Process(IXmlProcessorNodeList nodeList, IXmlProcessorEngine engine)
		{
			XmlElement xmlElement = nodeList.Current as XmlElement;
			DefaultXmlProcessorNodeList defaultXmlProcessorNodeList = new DefaultXmlProcessorNodeList(xmlElement.ChildNodes);
			while (defaultXmlProcessorNodeList.MoveNext())
			{
				engine.DispatchProcessCurrent(defaultXmlProcessorNodeList);
				if (!this.IgnoreNode(defaultXmlProcessorNodeList.Current))
				{
					base.GetNodeAsElement(xmlElement, defaultXmlProcessorNodeList.Current);
					this.AppendElementAsAttribute(xmlElement.ParentNode, defaultXmlProcessorNodeList.Current as XmlElement);
				}
			}
			base.RemoveItSelf(xmlElement);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002DC0 File Offset: 0x00001DC0
		protected void AppendElementAsAttribute(XmlNode parentElement, XmlElement element)
		{
			XmlAttribute xmlAttribute = parentElement.OwnerDocument.CreateAttribute(element.Name);
			xmlAttribute.Value = element.InnerText;
			parentElement.Attributes.Append(xmlAttribute);
		}
	}
}
