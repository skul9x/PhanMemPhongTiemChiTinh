using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200000F RID: 15
	[Flags]
	internal enum ServerStatusFlags
	{
		// Token: 0x04000073 RID: 115
		InTransaction = 1,
		// Token: 0x04000074 RID: 116
		AutoCommitMode = 2,
		// Token: 0x04000075 RID: 117
		MoreResults = 4,
		// Token: 0x04000076 RID: 118
		AnotherQuery = 8,
		// Token: 0x04000077 RID: 119
		BadIndex = 16,
		// Token: 0x04000078 RID: 120
		NoIndex = 32,
		// Token: 0x04000079 RID: 121
		CursorExists = 64,
		// Token: 0x0400007A RID: 122
		LastRowSent = 128
	}
}
