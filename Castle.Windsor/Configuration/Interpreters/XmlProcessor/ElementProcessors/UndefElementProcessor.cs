using System;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor.ElementProcessors
{
	// Token: 0x02000019 RID: 25
	public class UndefElementProcessor : DefineElementProcessor
	{
		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600008C RID: 140 RVA: 0x000038EC File Offset: 0x000028EC
		public override string Name
		{
			get
			{
				return "undef";
			}
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000038F3 File Offset: 0x000028F3
		protected override void Process(string flag, IXmlProcessorEngine engine)
		{
			engine.RemoveFlag(flag);
		}
	}
}
