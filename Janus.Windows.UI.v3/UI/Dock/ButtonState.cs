using System;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200005F RID: 95
	[Flags]
	internal enum ButtonState
	{
		// Token: 0x04000599 RID: 1433
		Normal = 0,
		// Token: 0x0400059A RID: 1434
		Hot = 1,
		// Token: 0x0400059B RID: 1435
		Selected = 2,
		// Token: 0x0400059C RID: 1436
		Pressed = 4,
		// Token: 0x0400059D RID: 1437
		Disabled = 8
	}
}
