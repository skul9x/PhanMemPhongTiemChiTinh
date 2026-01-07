using System;
using System.Threading;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000047 RID: 71
	public class SingletonLifetimePolicy : ILifetimePolicy, IBuilderPolicy, IRequiresRecovery
	{
		// Token: 0x06000153 RID: 339 RVA: 0x00004B1B File Offset: 0x00003B1B
		public object GetValue()
		{
			Monitor.Enter(this.lockObject);
			if (this.value != null)
			{
				Monitor.Exit(this.lockObject);
			}
			return this.value;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00004B41 File Offset: 0x00003B41
		public void SetValue(object newValue)
		{
			this.value = newValue;
			this.TryExit();
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00004B50 File Offset: 0x00003B50
		public void RemoveValue()
		{
			if (this.value is IDisposable)
			{
				((IDisposable)this.value).Dispose();
			}
			this.value = null;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00004B76 File Offset: 0x00003B76
		public void Recover()
		{
			this.TryExit();
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00004B80 File Offset: 0x00003B80
		private void TryExit()
		{
			try
			{
				Monitor.Exit(this.lockObject);
			}
			catch (SynchronizationLockException)
			{
			}
		}

		// Token: 0x0400003D RID: 61
		private object value;

		// Token: 0x0400003E RID: 62
		private object lockObject = new object();
	}
}
