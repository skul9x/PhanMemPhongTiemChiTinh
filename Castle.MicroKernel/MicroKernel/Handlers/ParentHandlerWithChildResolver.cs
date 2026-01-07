using System;
using Castle.Core;

namespace Castle.MicroKernel.Handlers
{
	// Token: 0x02000038 RID: 56
	public class ParentHandlerWithChildResolver : IHandler, ISubDependencyResolver, IDisposable
	{
		// Token: 0x06000103 RID: 259 RVA: 0x00005804 File Offset: 0x00004804
		public ParentHandlerWithChildResolver(IHandler parentHandler, ISubDependencyResolver childResolver)
		{
			if (parentHandler == null)
			{
				throw new ArgumentNullException("parentHandler");
			}
			if (childResolver == null)
			{
				throw new ArgumentNullException("childResolver");
			}
			this.parentHandler = parentHandler;
			parentHandler.OnHandlerStateChanged += this.RaiseHandlerStateChanged;
			this.childResolver = childResolver;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00005854 File Offset: 0x00004854
		public virtual object Resolve(CreationContext context, ISubDependencyResolver parentResolver, ComponentModel model, DependencyModel dependency)
		{
			object obj = this.childResolver.Resolve(context, null, model, dependency);
			if (obj == null)
			{
				obj = this.parentHandler.Resolve(context, parentResolver, model, dependency);
			}
			return obj;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00005888 File Offset: 0x00004888
		public virtual bool CanResolve(CreationContext context, ISubDependencyResolver parentResolver, ComponentModel model, DependencyModel dependency)
		{
			bool flag = this.childResolver.CanResolve(context, null, model, dependency);
			if (!flag)
			{
				flag = this.parentHandler.CanResolve(context, parentResolver, model, dependency);
			}
			return flag;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000058BB File Offset: 0x000048BB
		public virtual void Init(IKernel kernel)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000107 RID: 263 RVA: 0x000058C2 File Offset: 0x000048C2
		public virtual object Resolve(CreationContext context)
		{
			return this.parentHandler.Resolve(context);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x000058D0 File Offset: 0x000048D0
		public virtual void Release(object instance)
		{
			this.parentHandler.Release(instance);
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000109 RID: 265 RVA: 0x000058DE File Offset: 0x000048DE
		public virtual HandlerState CurrentState
		{
			get
			{
				return this.parentHandler.CurrentState;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600010A RID: 266 RVA: 0x000058EB File Offset: 0x000048EB
		public virtual ComponentModel ComponentModel
		{
			get
			{
				return this.parentHandler.ComponentModel;
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600010B RID: 267 RVA: 0x000058F8 File Offset: 0x000048F8
		// (remove) Token: 0x0600010C RID: 268 RVA: 0x00005911 File Offset: 0x00004911
		public event HandlerStateDelegate OnHandlerStateChanged;

		// Token: 0x0600010D RID: 269 RVA: 0x0000592A File Offset: 0x0000492A
		protected virtual void RaiseHandlerStateChanged(object s, EventArgs e)
		{
			if (this.OnHandlerStateChanged != null)
			{
				this.OnHandlerStateChanged(s, e);
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00005941 File Offset: 0x00004941
		public virtual void AddCustomDependencyValue(string key, object value)
		{
			this.parentHandler.AddCustomDependencyValue(key, value);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00005950 File Offset: 0x00004950
		public virtual void RemoveCustomDependencyValue(string key)
		{
			this.parentHandler.RemoveCustomDependencyValue(key);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x0000595E File Offset: 0x0000495E
		public virtual bool HasCustomParameter(string key)
		{
			return this.parentHandler.HasCustomParameter(key);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000596C File Offset: 0x0000496C
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00005975 File Offset: 0x00004975
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.parentHandler != null)
			{
				this.parentHandler.OnHandlerStateChanged -= this.RaiseHandlerStateChanged;
			}
		}

		// Token: 0x04000047 RID: 71
		private readonly IHandler parentHandler;

		// Token: 0x04000048 RID: 72
		private readonly ISubDependencyResolver childResolver;
	}
}
