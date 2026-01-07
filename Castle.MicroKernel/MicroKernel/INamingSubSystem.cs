using System;
using System.Collections;

namespace Castle.MicroKernel
{
	// Token: 0x02000082 RID: 130
	public interface INamingSubSystem : ISubSystem
	{
		// Token: 0x0600028B RID: 651
		void Register(string key, IHandler handler);

		// Token: 0x0600028C RID: 652
		void UnRegister(string key);

		// Token: 0x0600028D RID: 653
		void UnRegister(Type service);

		// Token: 0x0600028E RID: 654
		bool Contains(string key);

		// Token: 0x0600028F RID: 655
		bool Contains(Type service);

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000290 RID: 656
		int ComponentCount { get; }

		// Token: 0x06000291 RID: 657
		IHandler GetHandler(string key);

		// Token: 0x06000292 RID: 658
		IHandler[] GetHandlers(string query);

		// Token: 0x06000293 RID: 659
		IHandler GetHandler(Type service);

		// Token: 0x06000294 RID: 660
		IHandler GetHandler(string key, Type service);

		// Token: 0x06000295 RID: 661
		IHandler[] GetHandlers(Type service);

		// Token: 0x06000296 RID: 662
		IHandler[] GetHandlers();

		// Token: 0x06000297 RID: 663
		IHandler[] GetAssignableHandlers(Type service);

		// Token: 0x1700004B RID: 75
		IHandler this[Type service]
		{
			set;
		}

		// Token: 0x1700004C RID: 76
		IHandler this[string key]
		{
			set;
		}

		// Token: 0x0600029A RID: 666
		IDictionary GetKey2Handler();

		// Token: 0x0600029B RID: 667
		IDictionary GetService2Handler();
	}
}
