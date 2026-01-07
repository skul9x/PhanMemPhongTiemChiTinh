using System;
using System.Xml;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor.ElementProcessors
{
	// Token: 0x0200001A RID: 26
	public class UndefProcessingInstructionProcessor : AbstractStatementElementProcessor
	{
		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000090 RID: 144 RVA: 0x0000390C File Offset: 0x0000290C
		public override string Name
		{
			get
			{
				return "undef";
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00003914 File Offset: 0x00002914
		public override XmlNodeType[] AcceptNodeTypes
		{
			get
			{
				return new XmlNodeType[]
				{
					XmlNodeType.ProcessingInstruction
				};
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00003930 File Offset: 0x00002930
		public override void Process(IXmlProcessorNodeList nodeList, IXmlProcessorEngine engine)
		{
			XmlProcessingInstruction xmlProcessingInstruction = nodeList.Current as XmlProcessingInstruction;
			engine.RemoveFlag(xmlProcessingInstruction.Data);
			base.RemoveItSelf(xmlProcessingInstruction);
		}
	}
}
