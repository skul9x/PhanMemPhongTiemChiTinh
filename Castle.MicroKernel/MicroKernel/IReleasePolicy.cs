using System;

namespace Castle.MicroKernel
{
	// Token: 0x0200005D RID: 93
	public interface IReleasePolicy : IDisposable
	{
		// Token: 0x060001AB RID: 427
		void Track(object instance, IHandler handler);

		// Token: 0x060001AC RID: 428
		bool HasTrack(object instance);

		// Token: 0x060001AD RID: 429
		void Release(object instance);
	}
}
