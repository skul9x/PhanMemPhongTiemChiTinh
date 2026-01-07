using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200003C RID: 60
	internal enum ColumnFlags
	{
		// Token: 0x0400023B RID: 571
		NOT_NULL = 1,
		// Token: 0x0400023C RID: 572
		PRIMARY_KEY,
		// Token: 0x0400023D RID: 573
		UNIQUE_KEY = 4,
		// Token: 0x0400023E RID: 574
		MULTIPLE_KEY = 8,
		// Token: 0x0400023F RID: 575
		BLOB = 16,
		// Token: 0x04000240 RID: 576
		UNSIGNED = 32,
		// Token: 0x04000241 RID: 577
		ZERO_FILL = 64,
		// Token: 0x04000242 RID: 578
		BINARY = 128,
		// Token: 0x04000243 RID: 579
		ENUM = 256,
		// Token: 0x04000244 RID: 580
		AUTO_INCREMENT = 512,
		// Token: 0x04000245 RID: 581
		TIMESTAMP = 1024,
		// Token: 0x04000246 RID: 582
		SET = 2048,
		// Token: 0x04000247 RID: 583
		NUMBER = 32768
	}
}
