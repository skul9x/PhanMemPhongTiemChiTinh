using System;
using Castle.Core;
using Castle.Core.Interceptor;
using Castle.MicroKernel;

namespace Castle.Facilities.TypedFactory
{
	// Token: 0x0200002C RID: 44
	[Transient]
	public class FactoryInterceptor : IInterceptor, IOnBehalfAware
	{
		// Token: 0x060000C0 RID: 192 RVA: 0x00004805 File Offset: 0x00003805
		public FactoryInterceptor(IKernel kernel)
		{
			this._kernel = kernel;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00004814 File Offset: 0x00003814
		public void SetInterceptedComponentModel(ComponentModel target)
		{
			this._entry = (FactoryEntry)target.ExtendedProperties["typed.fac.entry"];
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004834 File Offset: 0x00003834
		public void Intercept(IInvocation invocation)
		{
			string name = invocation.Method.Name;
			object[] arguments = invocation.Arguments;
			if (name.Equals(this._entry.CreationMethod))
			{
				if (arguments.Length == 0 || arguments[0] == null)
				{
					invocation.ReturnValue = this._kernel[invocation.Method.ReturnType];
					return;
				}
				invocation.ReturnValue = this._kernel[(string)arguments[0]];
				return;
			}
			else
			{
				if (name.Equals(this._entry.DestructionMethod) && arguments.Length == 1)
				{
					this._kernel.ReleaseComponent(arguments[0]);
					invocation.ReturnValue = null;
					return;
				}
				invocation.Proceed();
				return;
			}
		}

		// Token: 0x04000038 RID: 56
		private FactoryEntry _entry;

		// Token: 0x04000039 RID: 57
		private IKernel _kernel;
	}
}
