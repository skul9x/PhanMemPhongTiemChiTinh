using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000048 RID: 72
	public class TransientLifetimePolicy : ILifetimePolicy, IBuilderPolicy
	{
		// Token: 0x06000159 RID: 345 RVA: 0x00004BC3 File Offset: 0x00003BC3
		public object GetValue()
		{
			return null;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00004BC6 File Offset: 0x00003BC6
		public void SetValue(object newValue)
		{
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00004BC8 File Offset: 0x00003BC8
		public void RemoveValue()
		{
		}
	}
}
