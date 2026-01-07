using System;

namespace VNS.Libs
{
	// Token: 0x02000020 RID: 32
	public enum action
	{
		// Token: 0x04000086 RID: 134
		Insert,
		// Token: 0x04000087 RID: 135
		Update,
		// Token: 0x04000088 RID: 136
		Delete,
		// Token: 0x04000089 RID: 137
		Select,
		// Token: 0x0400008A RID: 138
		FirstOrFinished,
		// Token: 0x0400008B RID: 139
		Normal,
		// Token: 0x0400008C RID: 140
		Error = -1,
		// Token: 0x0400008D RID: 141
		doNothing = 6,
		// Token: 0x0400008E RID: 142
		ConfirmData,
		// Token: 0x0400008F RID: 143
		Add
	}
}
