using System;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000045 RID: 69
	public interface ILifetimePolicy : IBuilderPolicy
	{
		// Token: 0x0600014B RID: 331
		object GetValue();

		// Token: 0x0600014C RID: 332
		void SetValue(object newValue);

		// Token: 0x0600014D RID: 333
		void RemoveValue();
	}
}
