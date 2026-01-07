using System;
using System.Xml;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor.ElementProcessors
{
	// Token: 0x02000018 RID: 24
	public class PropertiesElementProcessor : AbstractXmlNodeProcessor
	{
		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000089 RID: 137 RVA: 0x0000381C File Offset: 0x0000281C
		public override string Name
		{
			get
			{
				return "properties";
			}
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003824 File Offset: 0x00002824
		public override void Process(IXmlProcessorNodeList nodeList, IXmlProcessorEngine engine)
		{
			XmlElement xmlElement = nodeList.Current as XmlElement;
			IXmlProcessorNodeList xmlProcessorNodeList = new DefaultXmlProcessorNodeList(xmlElement.ChildNodes);
			while (xmlProcessorNodeList.MoveNext())
			{
				if (engine.HasSpecialProcessor(xmlProcessorNodeList.Current))
				{
					XmlNode xmlNode = xmlProcessorNodeList.Current;
					int currentPosition = xmlProcessorNodeList.CurrentPosition;
					engine.DispatchProcessCurrent(xmlProcessorNodeList);
					xmlProcessorNodeList = new DefaultXmlProcessorNodeList(xmlElement.ChildNodes);
					if (currentPosition >= xmlProcessorNodeList.Count)
					{
						break;
					}
					xmlProcessorNodeList.CurrentPosition = currentPosition;
					if (xmlProcessorNodeList.Current != xmlNode)
					{
						xmlProcessorNodeList.CurrentPosition--;
						continue;
					}
				}
				else
				{
					engine.DispatchProcessCurrent(xmlProcessorNodeList);
				}
				if (!this.IgnoreNode(xmlProcessorNodeList.Current))
				{
					XmlElement nodeAsElement = base.GetNodeAsElement(xmlElement, xmlProcessorNodeList.Current);
					engine.AddProperty(nodeAsElement);
				}
			}
			base.RemoveItSelf(xmlElement);
		}
	}
}
