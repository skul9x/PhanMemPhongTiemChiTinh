using System;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200012D RID: 301
	[Flags]
	internal enum PersistenceMode
	{
		// Token: 0x04000A05 RID: 2565
		TableStructure = 1,
		// Token: 0x04000A06 RID: 2566
		DropDowns = 2,
		// Token: 0x04000A07 RID: 2567
		FormatStyles = 4,
		// Token: 0x04000A08 RID: 2568
		InternalImageList = 8,
		// Token: 0x04000A09 RID: 2569
		AppearanceProperties = 16,
		// Token: 0x04000A0A RID: 2570
		OtherProperties = 32,
		// Token: 0x04000A0B RID: 2571
		All = 63
	}
}
