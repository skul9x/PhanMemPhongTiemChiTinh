using System;
using System.Diagnostics;

namespace Microsoft.QualityTools.Testing.Fakes.Stubs
{
	// Token: 0x020000FF RID: 255
	[__Instrument]
	[DebuggerNonUserCode]
	[Serializable]
	public abstract class StubBase<T> : StubBase, IStub<T>, IStub, IStubObservable where T : class
	{
	}
}
