using System;
using System.Xml;

namespace Castle.Windsor.Configuration.Interpreters.XmlProcessor
{
	// Token: 0x0200001E RID: 30
	public interface IXmlProcessorNodeList
	{
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000B6 RID: 182
		XmlNode Current { get; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000B7 RID: 183
		// (set) Token: 0x060000B8 RID: 184
		int CurrentPosition { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000B9 RID: 185
		int Count { get; }

		// Token: 0x060000BA RID: 186
		bool MoveNext();

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000BB RID: 187
		bool HasCurrent { get; }
	}
}
