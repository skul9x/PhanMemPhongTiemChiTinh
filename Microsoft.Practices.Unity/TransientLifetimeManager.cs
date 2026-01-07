using System;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000021 RID: 33
	public class TransientLifetimeManager : LifetimeManager
	{
		// Token: 0x060000C2 RID: 194 RVA: 0x0000332B File Offset: 0x0000232B
		public override object GetValue()
		{
			return null;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000332E File Offset: 0x0000232E
		public override void SetValue(object newValue)
		{
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00003330 File Offset: 0x00002330
		public override void RemoveValue()
		{
		}
	}
}
