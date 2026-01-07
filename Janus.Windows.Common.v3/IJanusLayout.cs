using System;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Common
{
	// Token: 0x0200000D RID: 13
	public interface IJanusLayout : IJanusXmlLayoutsSupport
	{
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000BD RID: 189
		// (set) Token: 0x060000BE RID: 190
		string LayoutString { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000BF RID: 191
		JanusLayoutReferenceCollection LayoutReferences { get; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000C0 RID: 192
		string DesignTimeName { get; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000C1 RID: 193
		object Owner { get; }

		// Token: 0x060000C2 RID: 194
		void Update();
	}
}
