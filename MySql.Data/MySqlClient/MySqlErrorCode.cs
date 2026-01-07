using System;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000048 RID: 72
	public enum MySqlErrorCode
	{
		// Token: 0x0400026D RID: 621
		DuplicateKey = 1022,
		// Token: 0x0400026E RID: 622
		KeyNotFound = 1032,
		// Token: 0x0400026F RID: 623
		UnableToConnectToHost = 1042,
		// Token: 0x04000270 RID: 624
		AccessDenied = 1045,
		// Token: 0x04000271 RID: 625
		DuplicateKeyName = 1061,
		// Token: 0x04000272 RID: 626
		DuplicateKeyEntry,
		// Token: 0x04000273 RID: 627
		HostNotPrivileged = 1130,
		// Token: 0x04000274 RID: 628
		AnonymousUser,
		// Token: 0x04000275 RID: 629
		PasswordNotAllowed,
		// Token: 0x04000276 RID: 630
		PasswordNoMatch,
		// Token: 0x04000277 RID: 631
		NoSuchTable = 1146,
		// Token: 0x04000278 RID: 632
		NonExistingTableGrant,
		// Token: 0x04000279 RID: 633
		PacketTooLarge = 1153
	}
}
