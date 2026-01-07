using System;
using System.Diagnostics;

namespace Microsoft.QualityTools.Testing.Fakes.Stubs
{
	// Token: 0x020001E4 RID: 484
	[DebuggerDisplay("{Value}")]
	[DebuggerNonUserCode]
	[__Instrument]
	[Serializable]
	public sealed class StubValueHolder<T>
	{
		// Token: 0x0600073D RID: 1853 RVA: 0x0000A7EE File Offset: 0x000089EE
		public StubValueHolder(T value)
		{
			this.Value = value;
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x0000A7FD File Offset: 0x000089FD
		public FakesDelegates.Func<T> GetGetter()
		{
			return new FakesDelegates.Func<T>(this.GetValue);
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0000A80B File Offset: 0x00008A0B
		public FakesDelegates.Action<T> GetSetter()
		{
			return new FakesDelegates.Action<T>(this.SetValue);
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0000A819 File Offset: 0x00008A19
		[DebuggerHidden]
		internal T GetValue()
		{
			return this.Value;
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0000A821 File Offset: 0x00008A21
		[DebuggerHidden]
		internal void SetValue(T value)
		{
			this.Value = value;
		}

		// Token: 0x0400008E RID: 142
		public T Value;
	}
}
