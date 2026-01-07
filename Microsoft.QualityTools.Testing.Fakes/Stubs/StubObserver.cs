using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.QualityTools.Testing.Fakes.Stubs
{
	// Token: 0x02000101 RID: 257
	[DebuggerNonUserCode]
	public sealed class StubObserver : IStubObserver
	{
		// Token: 0x06000386 RID: 902 RVA: 0x00008F30 File Offset: 0x00007130
		public void Clear()
		{
			lock (this.calls)
			{
				this.calls.Clear();
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00008F70 File Offset: 0x00007170
		public StubObservedCall[] GetCalls()
		{
			StubObservedCall[] result;
			lock (this.calls)
			{
				result = this.calls.ToArray();
			}
			return result;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00008FB0 File Offset: 0x000071B0
		void IStubObserver.Enter(Type stubbedType, Delegate stubCall)
		{
			if (stubCall != null)
			{
				this.EnterSynchronized(stubbedType, stubCall, null);
			}
		}

		// Token: 0x06000389 RID: 905 RVA: 0x00008FC0 File Offset: 0x000071C0
		void IStubObserver.Enter(Type stubbedType, Delegate stubCall, object arg1)
		{
			if (stubCall != null)
			{
				this.EnterSynchronized(stubbedType, stubCall, new object[]
				{
					arg1
				});
			}
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00008FE4 File Offset: 0x000071E4
		void IStubObserver.Enter(Type stubbedType, Delegate stubCall, object arg1, object arg2)
		{
			if (stubCall != null)
			{
				this.EnterSynchronized(stubbedType, stubCall, new object[]
				{
					arg1,
					arg2
				});
			}
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00009010 File Offset: 0x00007210
		void IStubObserver.Enter(Type stubbedType, Delegate stubCall, object arg1, object arg2, object arg3)
		{
			if (stubCall != null)
			{
				this.EnterSynchronized(stubbedType, stubCall, new object[]
				{
					arg1,
					arg2,
					arg3
				});
			}
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000903E File Offset: 0x0000723E
		void IStubObserver.Enter(Type stubbedType, Delegate stubCall, params object[] args)
		{
			if (stubCall != null)
			{
				this.EnterSynchronized(stubbedType, stubCall, args);
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000904C File Offset: 0x0000724C
		private void EnterSynchronized(Type stubbedType, Delegate stubCall, object[] args)
		{
			lock (this.calls)
			{
				this.calls.Add(new StubObservedCall(stubbedType, stubCall, args));
			}
		}

		// Token: 0x04000056 RID: 86
		private readonly List<StubObservedCall> calls = new List<StubObservedCall>();
	}
}
