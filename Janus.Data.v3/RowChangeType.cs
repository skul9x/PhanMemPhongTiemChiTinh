using System;

namespace Janus.Data
{
	// Token: 0x02000024 RID: 36
	public enum RowChangeType
	{
		// Token: 0x040000B3 RID: 179
		Change,
		// Token: 0x040000B4 RID: 180
		Delete,
		// Token: 0x040000B5 RID: 181
		Add,
		// Token: 0x040000B6 RID: 182
		Move,
		// Token: 0x040000B7 RID: 183
		ChildRowReset,
		// Token: 0x040000B8 RID: 184
		VisibleChanged,
		// Token: 0x040000B9 RID: 185
		ExpandedChanged,
		// Token: 0x040000BA RID: 186
		TotalChanged,
		// Token: 0x040000BB RID: 187
		BeforeDelete
	}
}
