using System;

namespace Microsoft.QualityTools.Testing.Fakes.Stubs
{
	// Token: 0x020000EC RID: 236
	public interface IStubObserver
	{
		// Token: 0x06000336 RID: 822
		void Enter(Type stubbedType, Delegate stubCall);

		// Token: 0x06000337 RID: 823
		void Enter(Type stubbedType, Delegate stubCall, object arg1);

		// Token: 0x06000338 RID: 824
		void Enter(Type stubbedType, Delegate stubCall, object arg1, object arg2);

		// Token: 0x06000339 RID: 825
		void Enter(Type stubbedType, Delegate stubCall, object arg1, object arg2, object arg3);

		// Token: 0x0600033A RID: 826
		void Enter(Type stubbedType, Delegate stubCall, params object[] args);
	}
}
