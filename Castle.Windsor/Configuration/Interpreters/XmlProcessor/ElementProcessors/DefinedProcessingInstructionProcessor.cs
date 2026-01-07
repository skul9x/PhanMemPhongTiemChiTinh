using System;
using System.Xml;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor.ElementProcessors
{
	// Token: 0x02000011 RID: 17
	public class DefinedProcessingInstructionProcessor : AbstractXmlNodeProcessor
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00003272 File Offset: 0x00002272
		public override string Name
		{
			get
			{
				return "define";
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00003279 File Offset: 0x00002279
		public override XmlNodeType[] AcceptNodeTypes
		{
			get
			{
				return DefinedProcessingInstructionProcessor.acceptNodes;
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003280 File Offset: 0x00002280
		public override void Process(IXmlProcessorNodeList nodeList, IXmlProcessorEngine engine)
		{
			XmlProcessingInstruction xmlProcessingInstruction = nodeList.Current as XmlProcessingInstruction;
			engine.AddFlag(xmlProcessingInstruction.Data);
			base.RemoveItSelf(xmlProcessingInstruction);
		}

		// Token: 0x04000017 RID: 23
		private static readonly XmlNodeType[] acceptNodes = new XmlNodeType[]
		{
			XmlNodeType.ProcessingInstruction
		};
	}
}
