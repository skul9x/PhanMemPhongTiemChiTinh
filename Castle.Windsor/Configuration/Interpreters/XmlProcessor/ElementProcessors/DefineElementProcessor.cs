using System;
using System.Xml;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor.ElementProcessors
{
	// Token: 0x02000012 RID: 18
	public class DefineElementProcessor : AbstractXmlNodeProcessor
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000071 RID: 113 RVA: 0x000032D2 File Offset: 0x000022D2
		public override string Name
		{
			get
			{
				return "define";
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000032DC File Offset: 0x000022DC
		public override void Process(IXmlProcessorNodeList nodeList, IXmlProcessorEngine engine)
		{
			XmlElement xmlElement = nodeList.Current as XmlElement;
			string requiredAttribute = base.GetRequiredAttribute(xmlElement, DefineElementProcessor.FlagAttrName);
			this.Process(requiredAttribute, engine);
			base.RemoveItSelf(xmlElement);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003311 File Offset: 0x00002311
		protected virtual void Process(string flag, IXmlProcessorEngine engine)
		{
			engine.AddFlag(flag);
		}

		// Token: 0x04000018 RID: 24
		private static readonly string FlagAttrName = "flag";
	}
}
