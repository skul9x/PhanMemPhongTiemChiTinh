using System;
using System.Xml;
using Castle.Core.Resource;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor.ElementProcessors
{
	// Token: 0x02000017 RID: 23
	public class IncludeElementProcessor : AbstractXmlNodeProcessor
	{
		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000085 RID: 133 RVA: 0x0000369E File Offset: 0x0000269E
		public override string Name
		{
			get
			{
				return "include";
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x000036A5 File Offset: 0x000026A5
		public override bool Accept(XmlNode node)
		{
			return node.Attributes.GetNamedItem("uri") != null && base.Accept(node);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000036C4 File Offset: 0x000026C4
		public override void Process(IXmlProcessorNodeList nodeList, IXmlProcessorEngine engine)
		{
			XmlElement xmlElement = nodeList.Current as XmlElement;
			XmlNode newNode = this.ProcessInclude(xmlElement, xmlElement.GetAttribute("uri"), engine);
			base.ReplaceItself(newNode, xmlElement);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x000036FC File Offset: 0x000026FC
		public XmlNode ProcessInclude(XmlElement element, string includeUri, IXmlProcessorEngine engine)
		{
			XmlDocumentFragment xmlDocumentFragment = null;
			if (includeUri == null)
			{
				throw new ConfigurationProcessingException(string.Format("Found an include node without an 'uri' attribute: {0}", element.BaseURI));
			}
			string[] array = includeUri.Split(new char[]
			{
				','
			});
			xmlDocumentFragment = base.CreateFragment(element);
			foreach (string uri in array)
			{
				using (IResource resource = engine.GetResource(uri))
				{
					XmlDocument xmlDocument = new XmlDocument();
					try
					{
						xmlDocument.Load(resource.GetStreamReader());
					}
					catch (Exception innerException)
					{
						throw new ConfigurationProcessingException(string.Format("Error processing include node: {0}", includeUri), innerException);
					}
					engine.PushResource(resource);
					engine.DispatchProcessAll(new DefaultXmlProcessorNodeList(xmlDocument.DocumentElement));
					engine.PopResource();
					if (element.GetAttribute("preserve-wrapper") == "yes")
					{
						base.AppendChild(xmlDocumentFragment, xmlDocument.DocumentElement);
					}
					else
					{
						base.AppendChild(xmlDocumentFragment, xmlDocument.DocumentElement.ChildNodes);
					}
				}
			}
			return xmlDocumentFragment;
		}
	}
}
