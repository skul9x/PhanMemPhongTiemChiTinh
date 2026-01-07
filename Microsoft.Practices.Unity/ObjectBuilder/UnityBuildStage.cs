using System;

namespace Microsoft.Practices.Unity.ObjectBuilder
{
	// Token: 0x02000035 RID: 53
	public enum UnityBuildStage
	{
		// Token: 0x04000035 RID: 53
		Setup,
		// Token: 0x04000036 RID: 54
		TypeMapping,
		// Token: 0x04000037 RID: 55
		Lifetime,
		// Token: 0x04000038 RID: 56
		PreCreation,
		// Token: 0x04000039 RID: 57
		Creation,
		// Token: 0x0400003A RID: 58
		Initialization,
		// Token: 0x0400003B RID: 59
		PostInitialization
	}
}
