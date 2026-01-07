using System;

namespace Castle.Facilities.Remoting
{
	// Token: 0x02000022 RID: 34
	internal enum RemotingStrategy
	{
		// Token: 0x04000020 RID: 32
		None,
		// Token: 0x04000021 RID: 33
		Singleton,
		// Token: 0x04000022 RID: 34
		SingleCall,
		// Token: 0x04000023 RID: 35
		ClientActivated,
		// Token: 0x04000024 RID: 36
		Component,
		// Token: 0x04000025 RID: 37
		RecoverableComponent
	}
}
