using System;
using System.Xml;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor.ElementProcessors
{
	// Token: 0x02000014 RID: 20
	public class IfElementProcessor : AbstractStatementElementProcessor
	{
		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600007B RID: 123 RVA: 0x000033D2 File Offset: 0x000023D2
		public override string Name
		{
			get
			{
				return "if";
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000033DC File Offset: 0x000023DC
		public override void Process(IXmlProcessorNodeList nodeList, IXmlProcessorEngine engine)
		{
			XmlElement xmlElement = nodeList.Current as XmlElement;
			bool flag = base.ProcessStatement(xmlElement, engine);
			if (flag)
			{
				XmlDocumentFragment xmlDocumentFragment = base.CreateFragment(xmlElement);
				base.MoveChildNodes(xmlDocumentFragment, xmlElement);
				engine.DispatchProcessAll(new DefaultXmlProcessorNodeList(xmlDocumentFragment.ChildNodes));
				base.ReplaceItself(xmlDocumentFragment, xmlElement);
				return;
			}
			base.RemoveItSelf(xmlElement);
		}
	}
}
