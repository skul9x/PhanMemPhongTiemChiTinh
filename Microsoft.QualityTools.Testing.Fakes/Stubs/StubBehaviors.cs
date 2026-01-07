using System;
using System.Diagnostics;
using Microsoft.QualityTools.Testing.Fakes.Shims;

namespace Microsoft.QualityTools.Testing.Fakes.Stubs
{
	// Token: 0x020001E0 RID: 480
	[DebuggerNonUserCode]
	public static class StubBehaviors
	{
		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x0000A5C0 File Offset: 0x000087C0
		public static IStubBehavior DefaultValue
		{
			get
			{
				if (StubBehaviors.@default == null)
				{
					using (ShimRuntime.AcquireProtectingThreadContext())
					{
						StubBehaviors.@default = new StubBehaviors.DefaultValueStub();
					}
				}
				return StubBehaviors.@default;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x0000A608 File Offset: 0x00008808
		public static IStubBehavior NotImplemented
		{
			get
			{
				if (StubBehaviors.notImplementedStub == null)
				{
					using (ShimRuntime.AcquireProtectingThreadContext())
					{
						StubBehaviors.notImplementedStub = new StubBehaviors.NotImplementedStub();
					}
				}
				return StubBehaviors.notImplementedStub;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x0000A650 File Offset: 0x00008850
		// (set) Token: 0x06000725 RID: 1829 RVA: 0x0000A688 File Offset: 0x00008888
		public static IStubBehavior Current
		{
			get
			{
				IStubBehavior result;
				using (ShimRuntime.AcquireProtectingThreadContext())
				{
					result = StubBehaviors.current;
				}
				return result;
			}
			set
			{
				using (ShimRuntime.AcquireProtectingThreadContext())
				{
					if (value == null)
					{
						throw new ArgumentNullException("value");
					}
					StubBehaviors.current = value;
				}
			}
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x0000A6CC File Offset: 0x000088CC
		public static void BehaveAsNotImplemented()
		{
			StubBehaviors.Current = StubBehaviors.NotImplemented;
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0000A6D8 File Offset: 0x000088D8
		public static IStubBehavior GetValueOrCurrent(IStubBehavior behavior)
		{
			IStubBehavior result;
			using (ShimRuntime.AcquireProtectingThreadContext())
			{
				result = ((behavior != null) ? behavior : StubBehaviors.Current);
			}
			return result;
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x0000A714 File Offset: 0x00008914
		public static IStubBehavior CurrentProxy
		{
			get
			{
				return StubBehaviors.CurrentProxyBehavior.Instance;
			}
		}

		// Token: 0x0400008A RID: 138
		private static IStubBehavior @default;

		// Token: 0x0400008B RID: 139
		private static IStubBehavior notImplementedStub;

		// Token: 0x0400008C RID: 140
		private static IStubBehavior current = StubBehaviors.DefaultValue;

		// Token: 0x020001E1 RID: 481
		[DebuggerNonUserCode]
		[__Instrument]
		[Serializable]
		private class DefaultValueStub : IStubBehavior
		{
			// Token: 0x0600072A RID: 1834 RVA: 0x0000A728 File Offset: 0x00008928
			public TResult Result<TBehaved, TResult>(TBehaved me, string name) where TBehaved : IStub
			{
				return default(TResult);
			}

			// Token: 0x0600072B RID: 1835 RVA: 0x0000A73E File Offset: 0x0000893E
			public void VoidResult<TBehaved>(TBehaved me, string name) where TBehaved : IStub
			{
			}

			// Token: 0x0600072C RID: 1836 RVA: 0x0000A740 File Offset: 0x00008940
			public void ValueAtReturn<TBehaved, TResult>(TBehaved me, string name, out TResult value) where TBehaved : IStub
			{
				value = default(TResult);
			}

			// Token: 0x0600072D RID: 1837 RVA: 0x0000A749 File Offset: 0x00008949
			public void ValueAtEnterAndReturn<TBehaved, TResult>(TBehaved stub, string name, ref TResult value) where TBehaved : IStub
			{
				value = default(TResult);
			}

			// Token: 0x0600072E RID: 1838 RVA: 0x0000A752 File Offset: 0x00008952
			public bool TryGetValue<TValue>(object name, out TValue value)
			{
				value = default(TValue);
				return true;
			}
		}

		// Token: 0x020001E2 RID: 482
		[DebuggerNonUserCode]
		[__Instrument]
		[Serializable]
		private class NotImplementedStub : IStubBehavior
		{
			// Token: 0x06000730 RID: 1840 RVA: 0x0000A764 File Offset: 0x00008964
			public TResult Result<TBehaved, TResult>(TBehaved me, string name) where TBehaved : IStub
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000731 RID: 1841 RVA: 0x0000A76B File Offset: 0x0000896B
			public void VoidResult<TBehaved>(TBehaved me, string name) where TBehaved : IStub
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000732 RID: 1842 RVA: 0x0000A772 File Offset: 0x00008972
			public void ValueAtReturn<TBehaved, TResult>(TBehaved me, string name, out TResult value) where TBehaved : IStub
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000733 RID: 1843 RVA: 0x0000A779 File Offset: 0x00008979
			public void ValueAtEnterAndReturn<TBehaved, TResult>(TBehaved stub, string name, ref TResult value) where TBehaved : IStub
			{
				throw new NotImplementedException();
			}

			// Token: 0x06000734 RID: 1844 RVA: 0x0000A780 File Offset: 0x00008980
			public bool TryGetValue<TValue>(object name, out TValue value)
			{
				value = default(TValue);
				return false;
			}
		}

		// Token: 0x020001E3 RID: 483
		private sealed class CurrentProxyBehavior : IStubBehavior
		{
			// Token: 0x06000736 RID: 1846 RVA: 0x0000A792 File Offset: 0x00008992
			private CurrentProxyBehavior()
			{
			}

			// Token: 0x06000737 RID: 1847 RVA: 0x0000A79A File Offset: 0x0000899A
			public bool TryGetValue<TValue>(object name, out TValue value)
			{
				return StubBehaviors.Current.TryGetValue<TValue>(name, out value);
			}

			// Token: 0x06000738 RID: 1848 RVA: 0x0000A7A8 File Offset: 0x000089A8
			public TResult Result<TBehaved, TResult>(TBehaved target, string name) where TBehaved : IStub
			{
				return StubBehaviors.Current.Result<TBehaved, TResult>(target, name);
			}

			// Token: 0x06000739 RID: 1849 RVA: 0x0000A7B6 File Offset: 0x000089B6
			public void ValueAtReturn<TBehaved, TValue>(TBehaved target, string name, out TValue value) where TBehaved : IStub
			{
				StubBehaviors.Current.ValueAtReturn<TBehaved, TValue>(target, name, out value);
			}

			// Token: 0x0600073A RID: 1850 RVA: 0x0000A7C5 File Offset: 0x000089C5
			public void ValueAtEnterAndReturn<TBehaved, TValue>(TBehaved target, string name, ref TValue value) where TBehaved : IStub
			{
				StubBehaviors.Current.ValueAtEnterAndReturn<TBehaved, TValue>(target, name, ref value);
			}

			// Token: 0x0600073B RID: 1851 RVA: 0x0000A7D4 File Offset: 0x000089D4
			public void VoidResult<TBehaved>(TBehaved target, string name) where TBehaved : IStub
			{
				StubBehaviors.Current.VoidResult<TBehaved>(target, name);
			}

			// Token: 0x0400008D RID: 141
			public static readonly StubBehaviors.CurrentProxyBehavior Instance = new StubBehaviors.CurrentProxyBehavior();
		}
	}
}
