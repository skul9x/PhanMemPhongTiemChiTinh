using System;
using System.Configuration;
using Castle.Core;
using Castle.Core.Configuration;
using Castle.MicroKernel.Util;

namespace Castle.MicroKernel.ModelBuilder.Inspectors
{
	// Token: 0x02000050 RID: 80
	[Serializable]
	public class InterceptorInspector : IContributeComponentModelConstruction
	{
		// Token: 0x06000169 RID: 361 RVA: 0x000066F1 File Offset: 0x000056F1
		public virtual void ProcessModel(IKernel kernel, ComponentModel model)
		{
			this.CollectFromAttributes(model);
			this.CollectFromConfiguration(model);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00006704 File Offset: 0x00005704
		protected virtual void CollectFromConfiguration(ComponentModel model)
		{
			if (model.Configuration == null)
			{
				return;
			}
			IConfiguration configuration = model.Configuration.Children["interceptors"];
			if (configuration == null)
			{
				return;
			}
			foreach (object obj in configuration.Children)
			{
				IConfiguration configuration2 = (IConfiguration)obj;
				string value = configuration2.Value;
				if (!ReferenceExpressionUtil.IsReference(value))
				{
					string message = string.Format("The value for the interceptor must be a reference to a component (Currently {0})", value);
					throw new ConfigurationErrorsException(message);
				}
				InterceptorReference interceptor = new InterceptorReference(ReferenceExpressionUtil.ExtractComponentKey(value));
				model.Interceptors.Add(interceptor);
				model.Dependencies.Add(this.CreateDependencyModel(interceptor));
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000067D0 File Offset: 0x000057D0
		protected virtual void CollectFromAttributes(ComponentModel model)
		{
			if (!model.Implementation.IsDefined(typeof(InterceptorAttribute), true))
			{
				return;
			}
			object[] customAttributes = model.Implementation.GetCustomAttributes(true);
			foreach (object obj in customAttributes)
			{
				if (obj is InterceptorAttribute)
				{
					InterceptorAttribute interceptorAttribute = obj as InterceptorAttribute;
					this.AddInterceptor(interceptorAttribute.Interceptor, model.Interceptors);
					model.Dependencies.Add(this.CreateDependencyModel(interceptorAttribute.Interceptor));
				}
			}
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00006854 File Offset: 0x00005854
		protected DependencyModel CreateDependencyModel(InterceptorReference interceptor)
		{
			return new DependencyModel(DependencyType.Service, interceptor.ComponentKey, interceptor.ServiceType, false);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00006869 File Offset: 0x00005869
		protected void AddInterceptor(InterceptorReference interceptorRef, InterceptorReferenceCollection interceptors)
		{
			interceptors.Add(interceptorRef);
		}
	}
}
