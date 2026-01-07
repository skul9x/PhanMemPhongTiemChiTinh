using System;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000007 RID: 7
	public enum action
	{
		// Token: 0x04000015 RID: 21
		Insert,
		// Token: 0x04000016 RID: 22
		Update,
		// Token: 0x04000017 RID: 23
		Delete,
		// Token: 0x04000018 RID: 24
		Select,
		// Token: 0x04000019 RID: 25
		FirstOrFinished,
		// Token: 0x0400001A RID: 26
		Normal,
		// Token: 0x0400001B RID: 27
		Error = -1,
		// Token: 0x0400001C RID: 28
		doNothing = 6,
		// Token: 0x0400001D RID: 29
		ConfirmData
	}
}
