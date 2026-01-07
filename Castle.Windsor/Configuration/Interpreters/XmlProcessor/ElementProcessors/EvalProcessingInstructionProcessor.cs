using System;
using System.Xml;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor.ElementProcessors
{
	// Token: 0x02000013 RID: 19
	public class EvalProcessingInstructionProcessor : AbstractXmlNodeProcessor
	{
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00003326 File Offset: 0x00002326
		public override string Name
		{
			get
			{
				return "eval";
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000076 RID: 118 RVA: 0x0000332D File Offset: 0x0000232D
		public override XmlNodeType[] AcceptNodeTypes
		{
			get
			{
				return EvalProcessingInstructionProcessor.acceptNodes;
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003334 File Offset: 0x00002334
		public override void Process(IXmlProcessorNodeList nodeList, IXmlProcessorEngine engine)
		{
			XmlProcessingInstruction xmlProcessingInstruction = nodeList.Current as XmlProcessingInstruction;
			XmlDocumentFragment xmlDocumentFragment = base.CreateFragment(xmlProcessingInstruction);
			string data = xmlProcessingInstruction.Data;
			object obj = "";
			if (string.Compare(data, "$basedirectory", true) == 0)
			{
				obj = AppDomain.CurrentDomain.BaseDirectory;
			}
			xmlDocumentFragment.AppendChild(xmlProcessingInstruction.OwnerDocument.CreateTextNode(obj.ToString()));
			base.ReplaceNode(xmlProcessingInstruction.ParentNode, xmlDocumentFragment, xmlProcessingInstruction);
		}

		// Token: 0x04000019 RID: 25
		private static readonly XmlNodeType[] acceptNodes = new XmlNodeType[]
		{
			XmlNodeType.ProcessingInstruction
		};
	}
}
