using System;
using System.Xml;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor
{
	// Token: 0x0200000A RID: 10
	public interface IXmlNodeProcessor
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600003A RID: 58
		string Name { get; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600003B RID: 59
		XmlNodeType[] AcceptNodeTypes { get; }

		// Token: 0x0600003C RID: 60
		void Process(IXmlProcessorNodeList nodeList, IXmlProcessorEngine engine);

		// Token: 0x0600003D RID: 61
		bool Accept(XmlNode node);
	}
}
