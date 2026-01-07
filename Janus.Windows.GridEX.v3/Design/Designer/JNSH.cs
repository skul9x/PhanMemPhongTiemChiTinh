using System;

namespace Janus.Windows.GridEX.Design.Designer
{
	// Token: 0x0200006B RID: 107
	internal interface JNSH
	{
		// Token: 0x17000378 RID: 888
		// (get) Token: 0x0600103B RID: 4155
		// (set) Token: 0x0600103C RID: 4156
		GridEX GridEX { get; set; }

		// Token: 0x0600103D RID: 4157
		bool CommitChanges();

		// Token: 0x14000061 RID: 97
		// (add) Token: 0x0600103E RID: 4158
		// (remove) Token: 0x0600103F RID: 4159
		event EventHandler SelectTab;

		// Token: 0x14000062 RID: 98
		// (add) Token: 0x06001040 RID: 4160
		// (remove) Token: 0x06001041 RID: 4161
		event EventHandler DataChanged;

		// Token: 0x06001042 RID: 4162
		void Unload();
	}
}
