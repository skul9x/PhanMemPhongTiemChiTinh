using System;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x0200003D RID: 61
	[Flags]
	public enum ThemedArea
	{
		// Token: 0x04000273 RID: 627
		None = 0,
		// Token: 0x04000274 RID: 628
		Background = 1,
		// Token: 0x04000275 RID: 629
		Border = 2,
		// Token: 0x04000276 RID: 630
		Groups = 4,
		// Token: 0x04000277 RID: 631
		Items = 8,
		// Token: 0x04000278 RID: 632
		ScrollButton = 16,
		// Token: 0x04000279 RID: 633
		All = 255
	}
}
