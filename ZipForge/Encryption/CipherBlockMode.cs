using System;

namespace ComponentAce.Encryption
{
	// Token: 0x02000007 RID: 7
	public enum CipherBlockMode
	{
		// Token: 0x04000055 RID: 85
		CTS,
		// Token: 0x04000056 RID: 86
		CTR,
		// Token: 0x04000057 RID: 87
		CBC,
		// Token: 0x04000058 RID: 88
		CFB,
		// Token: 0x04000059 RID: 89
		OFB,
		// Token: 0x0400005A RID: 90
		ECB,
		// Token: 0x0400005B RID: 91
		CTSMAC,
		// Token: 0x0400005C RID: 92
		CBCMAC,
		// Token: 0x0400005D RID: 93
		CFBMAC
	}
}
