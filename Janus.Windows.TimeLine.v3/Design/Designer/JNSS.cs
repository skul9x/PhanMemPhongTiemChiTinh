using System;

namespace Janus.Windows.TimeLine.Design.Designer
{
	// Token: 0x0200008B RID: 139
	internal interface JNSS
	{
		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000A5F RID: 2655
		// (set) Token: 0x06000A60 RID: 2656
		TimeLine TimeLine { get; set; }

		// Token: 0x06000A61 RID: 2657
		bool CommitChanges();

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06000A62 RID: 2658
		// (remove) Token: 0x06000A63 RID: 2659
		event EventHandler SelectTab;

		// Token: 0x06000A64 RID: 2660
		void Unload();
	}
}
