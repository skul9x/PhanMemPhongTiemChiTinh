using System;

namespace Janus.Windows.GridEX.Design.Designer
{
	// Token: 0x0200006C RID: 108
	[Flags]
	internal enum ToolbarOptions
	{
		// Token: 0x04000572 RID: 1394
		None = 0,
		// Token: 0x04000573 RID: 1395
		Add = 1,
		// Token: 0x04000574 RID: 1396
		Remove = 2,
		// Token: 0x04000575 RID: 1397
		Clear = 4,
		// Token: 0x04000576 RID: 1398
		MoveUp = 8,
		// Token: 0x04000577 RID: 1399
		MoveDown = 16,
		// Token: 0x04000578 RID: 1400
		RetrieveStructure = 32,
		// Token: 0x04000579 RID: 1401
		All = 63
	}
}
