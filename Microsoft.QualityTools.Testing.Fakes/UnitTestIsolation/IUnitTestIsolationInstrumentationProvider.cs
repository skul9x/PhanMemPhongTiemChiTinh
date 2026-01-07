using System;
using System.Reflection;

namespace Microsoft.QualityTools.Testing.Fakes.UnitTestIsolation
{
	// Token: 0x02000106 RID: 262
	public interface IUnitTestIsolationInstrumentationProvider
	{
		// Token: 0x060003A1 RID: 929
		bool IsDetoursEnabled();

		// Token: 0x060003A2 RID: 930
		bool CanDetour(MethodBase method);

		// Token: 0x060003A3 RID: 931
		IDisposable AcquireProtectingThreadContext();

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060003A4 RID: 932
		bool IsThreadProtected { get; }
	}
}
