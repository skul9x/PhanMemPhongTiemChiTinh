using System;
using System.Diagnostics;
using Microsoft.QualityTools.Testing.Fakes.Shims;

namespace Microsoft.QualityTools.Testing.Fakes
{
	// Token: 0x02000010 RID: 16
	[__DoNotInstrument]
	[DebuggerNonUserCode]
	public static class ShimsContext
	{
		// Token: 0x06000030 RID: 48 RVA: 0x00002ADE File Offset: 0x00000CDE
		public static IDisposable Create()
		{
			return ShimRuntime.CreateContext();
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002AE5 File Offset: 0x00000CE5
		public static void Reset()
		{
			ShimRuntime.EnsureContext();
			ShimRuntime.Clear();
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002AF4 File Offset: 0x00000CF4
		public static void ExecuteWithoutShims(FakesDelegates.Action action)
		{
			if (action == null)
			{
				throw new ArgumentNullException("action");
			}
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				action();
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002B38 File Offset: 0x00000D38
		public static T ExecuteWithoutShims<T>(FakesDelegates.Func<T> func)
		{
			if (func == null)
			{
				throw new ArgumentNullException("func");
			}
			T result;
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				result = func();
			}
			return result;
		}
	}
}
