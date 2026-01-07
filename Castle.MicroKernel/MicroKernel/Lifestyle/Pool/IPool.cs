using System;

namespace Castle.MicroKernel.Lifestyle.Pool
{
	// Token: 0x0200003C RID: 60
	public interface IPool : IDisposable
	{
		// Token: 0x0600011F RID: 287
		object Request(CreationContext context);

		// Token: 0x06000120 RID: 288
		void Release(object instance);
	}
}
