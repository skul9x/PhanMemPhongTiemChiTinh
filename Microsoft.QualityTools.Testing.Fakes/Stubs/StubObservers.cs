using System;
using System.Diagnostics;

namespace Microsoft.QualityTools.Testing.Fakes.Stubs
{
	// Token: 0x020000EA RID: 234
	[DebuggerNonUserCode]
	public static class StubObservers
	{
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600032D RID: 813 RVA: 0x000082FD File Offset: 0x000064FD
		// (set) Token: 0x0600032E RID: 814 RVA: 0x00008304 File Offset: 0x00006504
		public static IStubObserver Current
		{
			get
			{
				return StubObservers._current;
			}
			set
			{
				StubObservers._current = value;
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0000830C File Offset: 0x0000650C
		public static IStubObserver GetValueOrCurrent(IStubObserver observer)
		{
			if (observer == null)
			{
				return StubObservers._current;
			}
			return observer;
		}

		// Token: 0x04000043 RID: 67
		private static IStubObserver _current;
	}
}
