using System;
using System.Threading;
using Microsoft.Practices.ObjectBuilder2;

namespace Microsoft.Practices.Unity
{
	// Token: 0x0200001C RID: 28
	public abstract class SynchronizedLifetimeManager : LifetimeManager, IRequiresRecovery
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x0000314C File Offset: 0x0000214C
		public override object GetValue()
		{
			Monitor.Enter(this.lockObj);
			object obj = this.SynchronizedGetValue();
			if (obj != null)
			{
				Monitor.Exit(this.lockObj);
			}
			return obj;
		}

		// Token: 0x060000AA RID: 170
		protected abstract object SynchronizedGetValue();

		// Token: 0x060000AB RID: 171 RVA: 0x0000317A File Offset: 0x0000217A
		public override void SetValue(object newValue)
		{
			this.SynchronizedSetValue(newValue);
			this.TryExit();
		}

		// Token: 0x060000AC RID: 172
		protected abstract void SynchronizedSetValue(object newValue);

		// Token: 0x060000AD RID: 173 RVA: 0x00003189 File Offset: 0x00002189
		public override void RemoveValue()
		{
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0000318B File Offset: 0x0000218B
		public void Recover()
		{
			this.TryExit();
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00003194 File Offset: 0x00002194
		private void TryExit()
		{
			try
			{
				Monitor.Exit(this.lockObj);
			}
			catch (SynchronizationLockException)
			{
			}
		}

		// Token: 0x0400001D RID: 29
		private object lockObj = new object();
	}
}
