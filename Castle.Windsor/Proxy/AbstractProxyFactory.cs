using System;
using Castle.Core;
using Castle.Core.Interceptor;
using Castle.MicroKernel;

namespace Castle.Windsor.Proxy
{
	// Token: 0x02000027 RID: 39
	public abstract class AbstractProxyFactory : IProxyFactory
	{
		// Token: 0x06000105 RID: 261
		public abstract object Create(IKernel kernel, object instance, ComponentModel model, params object[] constructorArguments);

		// Token: 0x06000106 RID: 262
		public abstract bool RequiresTargetInstance(IKernel kernel, ComponentModel model);

		// Token: 0x06000107 RID: 263 RVA: 0x00004B44 File Offset: 0x00003B44
		protected IInterceptor[] ObtainInterceptors(IKernel kernel, ComponentModel model)
		{
			IInterceptor[] array = new IInterceptor[model.Interceptors.Count];
			int num = 0;
			foreach (object obj in model.Interceptors)
			{
				InterceptorReference interceptorReference = (InterceptorReference)obj;
				IHandler handler;
				if (interceptorReference.ReferenceType == InterceptorReferenceType.Interface)
				{
					handler = kernel.GetHandler(interceptorReference.ServiceType);
				}
				else
				{
					handler = kernel.GetHandler(interceptorReference.ComponentKey);
				}
				if (handler == null)
				{
					throw new ApplicationException("The interceptor could not be resolved");
				}
				try
				{
					IInterceptor interceptor = (IInterceptor)handler.Resolve(CreationContext.Empty);
					array[num++] = interceptor;
					this.SetOnBehalfAware(interceptor as IOnBehalfAware, model);
				}
				catch (InvalidCastException)
				{
					string message = string.Format("An interceptor registered for {0} doesnt implement the IMethodInterceptor interface", model.Name);
					throw new ApplicationException(message);
				}
			}
			return array;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00004C3C File Offset: 0x00003C3C
		protected void SetOnBehalfAware(IOnBehalfAware onBehalfAware, ComponentModel target)
		{
			if (onBehalfAware != null)
			{
				onBehalfAware.SetInterceptedComponentModel(target);
			}
		}
	}
}
