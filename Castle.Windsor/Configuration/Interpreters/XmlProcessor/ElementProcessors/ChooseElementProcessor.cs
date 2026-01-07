using System;
using System.Xml;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor.ElementProcessors
{
	// Token: 0x0200000E RID: 14
	public class ChooseElementProcessor : AbstractStatementElementProcessor
	{
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002E08 File Offset: 0x00001E08
		public override string Name
		{
			get
			{
				return "choose";
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002E10 File Offset: 0x00001E10
		public override void Process(IXmlProcessorNodeList nodeList, IXmlProcessorEngine engine)
		{
			XmlElement xmlElement = nodeList.Current as XmlElement;
			XmlDocumentFragment xmlDocumentFragment = base.CreateFragment(xmlElement);
			foreach (object obj in xmlElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (!this.IgnoreNode(xmlNode))
				{
					XmlElement nodeAsElement = base.GetNodeAsElement(xmlElement, xmlNode);
					bool flag;
					if (nodeAsElement.Name == ChooseElementProcessor.WhenElemName)
					{
						flag = base.ProcessStatement(nodeAsElement, engine);
					}
					else
					{
						if (!(nodeAsElement.Name == ChooseElementProcessor.OtherwiseElemName))
						{
							throw new XmlProcessorException("'{0} can not contain only 'when' and 'otherwise' elements found '{1}'", new object[]
							{
								xmlElement.Name,
								nodeAsElement.Name
							});
						}
						flag = true;
					}
					if (flag)
					{
						if (nodeAsElement.ChildNodes.Count > 0)
						{
							base.MoveChildNodes(xmlDocumentFragment, nodeAsElement);
							engine.DispatchProcessAll(new DefaultXmlProcessorNodeList(xmlDocumentFragment.ChildNodes));
							break;
						}
						break;
					}
				}
			}
			base.ReplaceItself(xmlDocumentFragment, xmlElement);
		}

		// Token: 0x04000010 RID: 16
		private static readonly string WhenElemName = "when";

		// Token: 0x04000011 RID: 17
		private static readonly string OtherwiseElemName = "otherwise";
	}
}
