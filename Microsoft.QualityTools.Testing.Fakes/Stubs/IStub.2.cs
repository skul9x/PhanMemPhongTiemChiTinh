using System;

namespace Microsoft.QualityTools.Testing.Fakes.Stubs
{
	// Token: 0x020000F1 RID: 241
	public interface IStub<T> : IStub, IStubObservable where T : class
	{
	}
}
