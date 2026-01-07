using System;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000123 RID: 291
	[CLSCompliant(true)]
	public enum ServerMessageKind
	{
		// Token: 0x04000DB2 RID: 3506
		ErrorMessage = 1,
		// Token: 0x04000DB3 RID: 3507
		PageNumberMessage,
		// Token: 0x04000DB4 RID: 3508
		GroupPathMessage,
		// Token: 0x04000DB5 RID: 3509
		BoolSearchMessage,
		// Token: 0x04000DB6 RID: 3510
		LogonInfoRecordMessage,
		// Token: 0x04000DB7 RID: 3511
		PromptInfoRecordMessage,
		// Token: 0x04000DB8 RID: 3512
		ServerVersionRecordMessage
	}
}
