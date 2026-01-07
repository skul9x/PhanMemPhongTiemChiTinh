using System;

namespace Janus.Windows.Common.Layouts
{
	// Token: 0x02000007 RID: 7
	public interface IJanusXmlLayoutsSupport
	{
		// Token: 0x0600006F RID: 111
		void Serialize(JanusLayoutWriter janusWriter);

		// Token: 0x06000070 RID: 112
		void Deserialize(JanusLayoutReader janusReader);

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000071 RID: 113
		string Identifier { get; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000072 RID: 114
		bool IsCollection { get; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000073 RID: 115
		string CollectionElementName { get; }
	}
}
