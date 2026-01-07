using System;
using Castle.Core;

namespace Castle.MicroKernel
{
	// Token: 0x0200002E RID: 46
	public interface IHandler : ISubDependencyResolver
	{
		// Token: 0x060000C7 RID: 199
		void Init(IKernel kernel);

		// Token: 0x060000C8 RID: 200
		object Resolve(CreationContext context);

		// Token: 0x060000C9 RID: 201
		void Release(object instance);

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000CA RID: 202
		HandlerState CurrentState { get; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000CB RID: 203
		ComponentModel ComponentModel { get; }

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060000CC RID: 204
		// (remove) Token: 0x060000CD RID: 205
		event HandlerStateDelegate OnHandlerStateChanged;

		// Token: 0x060000CE RID: 206
		void AddCustomDependencyValue(string key, object value);

		// Token: 0x060000CF RID: 207
		void RemoveCustomDependencyValue(string key);

		// Token: 0x060000D0 RID: 208
		bool HasCustomParameter(string key);
	}
}
