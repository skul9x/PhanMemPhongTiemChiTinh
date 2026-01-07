using System;

namespace CmLibs
{
	// Token: 0x02000006 RID: 6
	public enum action
	{
		// Token: 0x04000017 RID: 23
		Insert,
		// Token: 0x04000018 RID: 24
		Update,
		// Token: 0x04000019 RID: 25
		Delete,
		// Token: 0x0400001A RID: 26
		Select,
		// Token: 0x0400001B RID: 27
		FirstOrFinished,
		// Token: 0x0400001C RID: 28
		Normal,
		// Token: 0x0400001D RID: 29
		Error = -1,
		// Token: 0x0400001E RID: 30
		doNothing = 6,
		// Token: 0x0400001F RID: 31
		ConfirmData
	}
}
