using System;

namespace Microsoft.Practices.Unity
{
	// Token: 0x0200001D RID: 29
	public class ContainerControlledLifetimeManager : SynchronizedLifetimeManager, IDisposable
	{
		// Token: 0x060000B1 RID: 177 RVA: 0x000031D7 File Offset: 0x000021D7
		protected override object SynchronizedGetValue()
		{
			return this.value;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000031DF File Offset: 0x000021DF
		protected override void SynchronizedSetValue(object newValue)
		{
			this.value = newValue;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x000031E8 File Offset: 0x000021E8
		public override void RemoveValue()
		{
			this.Dispose();
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000031F0 File Offset: 0x000021F0
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000031F9 File Offset: 0x000021F9
		protected void Dispose(bool disposing)
		{
			if (this.value != null)
			{
				if (this.value is IDisposable)
				{
					((IDisposable)this.value).Dispose();
				}
				this.value = null;
			}
		}

		// Token: 0x0400001E RID: 30
		private object value;
	}
}
