using System;
using System.Xml;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor.ElementProcessors
{
	// Token: 0x0200000F RID: 15
	public class DefaultElementProcessor : AbstractXmlNodeProcessor
	{
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002F4E File Offset: 0x00001F4E
		public override string Name
		{
			get
			{
				return "";
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002F58 File Offset: 0x00001F58
		public override void Process(IXmlProcessorNodeList nodeList, IXmlProcessorEngine engine)
		{
			XmlElement xmlElement = nodeList.Current as XmlElement;
			this.ProcessAttributes(xmlElement, engine);
			engine.DispatchProcessAll(new DefaultXmlProcessorNodeList(xmlElement.ChildNodes));
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002F8C File Offset: 0x00001F8C
		private void ProcessAttributes(XmlElement element, IXmlProcessorEngine engine)
		{
			this.ProcessIncludeAttribute(element, engine);
			foreach (object obj in element.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				DefaultElementProcessor.textProcessor.ProcessString(xmlAttribute, xmlAttribute.Value, engine);
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002FF8 File Offset: 0x00001FF8
		private void ProcessIncludeAttribute(XmlElement element, IXmlProcessorEngine engine)
		{
			XmlAttribute xmlAttribute = element.Attributes[DefaultElementProcessor.IncludeAttrName];
			if (xmlAttribute != null)
			{
				element.Attributes.RemoveNamedItem(DefaultElementProcessor.IncludeAttrName);
				XmlNode xmlNode = DefaultElementProcessor.includeProcessor.ProcessInclude(element, xmlAttribute.Value, engine);
				if (xmlNode != null)
				{
					element.PrependChild(xmlNode);
				}
			}
		}

		// Token: 0x04000012 RID: 18
		private static readonly string IncludeAttrName = "includeUri";

		// Token: 0x04000013 RID: 19
		private static readonly DefaultTextNodeProcessor textProcessor = new DefaultTextNodeProcessor();

		// Token: 0x04000014 RID: 20
		private static readonly IncludeElementProcessor includeProcessor = new IncludeElementProcessor();
	}
}
