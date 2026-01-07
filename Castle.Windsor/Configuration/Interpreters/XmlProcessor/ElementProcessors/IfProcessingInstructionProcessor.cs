using System;
using System.Collections;
using System.Xml;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor.ElementProcessors
{
	// Token: 0x02000016 RID: 22
	public class IfProcessingInstructionProcessor : AbstractXmlNodeProcessor
	{
		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600007E RID: 126 RVA: 0x0000343A File Offset: 0x0000243A
		public override string Name
		{
			get
			{
				return IfProcessingInstructionProcessor.IfPiName;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00003441 File Offset: 0x00002441
		public override XmlNodeType[] AcceptNodeTypes
		{
			get
			{
				return IfProcessingInstructionProcessor.acceptNodes;
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003448 File Offset: 0x00002448
		public override void Process(IXmlProcessorNodeList nodeList, IXmlProcessorEngine engine)
		{
			XmlProcessingInstruction xmlProcessingInstruction = nodeList.Current as XmlProcessingInstruction;
			this.AssertData(xmlProcessingInstruction, true);
			StatementState statementState = engine.HasFlag(xmlProcessingInstruction.Data) ? StatementState.Collect : StatementState.Init;
			ArrayList arrayList = new ArrayList();
			int num = 0;
			base.RemoveItSelf(nodeList.Current);
			while (nodeList.MoveNext())
			{
				if (nodeList.Current.NodeType == XmlNodeType.ProcessingInstruction)
				{
					XmlProcessingInstruction xmlProcessingInstruction2 = nodeList.Current as XmlProcessingInstruction;
					if (xmlProcessingInstruction2.Name == IfProcessingInstructionProcessor.EndPiName)
					{
						num--;
						if (num < 0)
						{
							base.RemoveItSelf(nodeList.Current);
							break;
						}
					}
					else if (xmlProcessingInstruction2.Name == IfProcessingInstructionProcessor.IfPiName)
					{
						num++;
					}
					else if (num == 0 && (xmlProcessingInstruction2.Name == IfProcessingInstructionProcessor.ElsePiName || xmlProcessingInstruction2.Name == IfProcessingInstructionProcessor.ElsifPiName))
					{
						this.ProcessElseElement(xmlProcessingInstruction2, engine, ref statementState);
						continue;
					}
				}
				if (statementState == StatementState.Collect)
				{
					arrayList.Add(nodeList.Current);
				}
				else
				{
					base.RemoveItSelf(nodeList.Current);
				}
			}
			if (num != -1)
			{
				throw new XmlProcessorException("Unbalanced pi if element", new object[0]);
			}
			if (arrayList.Count > 0)
			{
				engine.DispatchProcessAll(new DefaultXmlProcessorNodeList(arrayList));
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003580 File Offset: 0x00002580
		private void ProcessElseElement(XmlProcessingInstruction pi, IXmlProcessorEngine engine, ref StatementState state)
		{
			this.AssertData(pi, pi.Name == IfProcessingInstructionProcessor.ElsifPiName);
			if (state == StatementState.Collect)
			{
				state = StatementState.Finished;
			}
			else if ((pi.Name == IfProcessingInstructionProcessor.ElsePiName || engine.HasFlag(pi.Data)) && state == StatementState.Init)
			{
				state = StatementState.Collect;
			}
			base.RemoveItSelf(pi);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000035DC File Offset: 0x000025DC
		private void AssertData(XmlProcessingInstruction pi, bool requireData)
		{
			string a = pi.Data.Trim();
			if (a == "" && requireData)
			{
				throw new XmlProcessorException("Element '{0}' must have a flag attribute", new object[]
				{
					pi.Name
				});
			}
			if (a != "" && !requireData)
			{
				throw new XmlProcessorException("Element '{0}' cannot have any attributes", new object[]
				{
					pi.Name
				});
			}
		}

		// Token: 0x0400001E RID: 30
		private static readonly XmlNodeType[] acceptNodes = new XmlNodeType[]
		{
			XmlNodeType.ProcessingInstruction
		};

		// Token: 0x0400001F RID: 31
		private static readonly string IfPiName = "if";

		// Token: 0x04000020 RID: 32
		private static readonly string EndPiName = "end";

		// Token: 0x04000021 RID: 33
		private static readonly string ElsePiName = "else";

		// Token: 0x04000022 RID: 34
		private static readonly string ElsifPiName = "elsif";
	}
}
