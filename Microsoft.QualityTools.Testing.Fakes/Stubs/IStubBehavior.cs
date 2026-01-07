using System;

namespace Microsoft.QualityTools.Testing.Fakes.Stubs
{
	// Token: 0x020000EB RID: 235
	public interface IStubBehavior
	{
		// Token: 0x06000331 RID: 817
		bool TryGetValue<TValue>(object name, out TValue value);

		// Token: 0x06000332 RID: 818
		TResult Result<TStub, TResult>(TStub target, string name) where TStub : IStub;

		// Token: 0x06000333 RID: 819
		void ValueAtReturn<TStub, TValue>(TStub target, string name, out TValue value) where TStub : IStub;

		// Token: 0x06000334 RID: 820
		void ValueAtEnterAndReturn<TStub, TValue>(TStub target, string name, ref TValue value) where TStub : IStub;

		// Token: 0x06000335 RID: 821
		void VoidResult<TStub>(TStub target, string name) where TStub : IStub;
	}
}
