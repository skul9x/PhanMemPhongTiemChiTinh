using System;

namespace Microsoft.Practices.Unity
{
	// Token: 0x0200001E RID: 30
	public class ExternallyControlledLifetimeManager : LifetimeManager
	{
		// Token: 0x060000B7 RID: 183 RVA: 0x0000322F File Offset: 0x0000222F
		public override object GetValue()
		{
			return this.value.Target;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000323C File Offset: 0x0000223C
		public override void SetValue(object newValue)
		{
			this.value = new WeakReference(newValue);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000324A File Offset: 0x0000224A
		public override void RemoveValue()
		{
		}

		// Token: 0x0400001F RID: 31
		private WeakReference value = new WeakReference(null);
	}
}
