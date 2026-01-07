using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000008 RID: 8
	public interface IRecoveryStack
	{
		// Token: 0x06000037 RID: 55
		void Add(IRequiresRecovery recovery);

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000038 RID: 56
		int Count { get; }

		// Token: 0x06000039 RID: 57
		void ExecuteRecovery();
	}
}
