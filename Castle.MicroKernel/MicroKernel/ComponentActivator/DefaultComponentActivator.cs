using System;
using System.Reflection;
using System.Runtime.Remoting;
using System.Runtime.Serialization;
using Castle.Core;
using Castle.Core.Interceptor;
using Castle.MicroKernel.LifecycleConcerns;

namespace Castle.MicroKernel.ComponentActivator
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class DefaultComponentActivator : AbstractComponentActivator
	{
		// Token: 0x06000016 RID: 22 RVA: 0x00002267 File Offset: 0x00001267
		public DefaultComponentActivator(ComponentModel model, IKernel kernel, ComponentInstanceDelegate onCreation, ComponentInstanceDelegate onDestruction) : base(model, kernel, onCreation, onDestruction)
		{
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002274 File Offset: 0x00001274
		protected override object InternalCreate(CreationContext context)
		{
			object obj = this.Instantiate(context);
			this.SetUpProperties(obj, context);
			this.ApplyCommissionConcerns(obj);
			return obj;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002299 File Offset: 0x00001299
		protected override void InternalDestroy(object instance)
		{
			this.ApplyDecommissionConcerns(instance);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000022A4 File Offset: 0x000012A4
		protected virtual object Instantiate(CreationContext context)
		{
			ConstructorCandidate constructor = this.SelectEligibleConstructor(context);
			Type[] signature;
			object[] arguments = this.CreateConstructorArguments(constructor, context, out signature);
			return this.CreateInstance(context, arguments, signature);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000022D0 File Offset: 0x000012D0
		protected virtual object CreateInstance(CreationContext context, object[] arguments, Type[] signature)
		{
			object obj = null;
			Type implementation = base.Model.Implementation;
			bool hasInterceptors = base.Model.Interceptors.HasInterceptors;
			bool flag = true;
			if (hasInterceptors)
			{
				flag = base.Kernel.ProxyFactory.RequiresTargetInstance(base.Kernel, base.Model);
			}
			if (flag)
			{
				try
				{
					if (implementation.IsContextful)
					{
						obj = Activator.CreateInstance(implementation, arguments);
					}
					else
					{
						ConstructorInfo constructor = implementation.GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, signature, null);
						obj = FormatterServices.GetUninitializedObject(implementation);
						constructor.Invoke(obj, arguments);
					}
				}
				catch (Exception innerException)
				{
					throw new ComponentActivatorException("ComponentActivator: could not instantiate " + base.Model.Implementation.FullName, innerException);
				}
			}
			if (hasInterceptors)
			{
				try
				{
					obj = base.Kernel.ProxyFactory.Create(base.Kernel, obj, base.Model, arguments);
				}
				catch (Exception innerException2)
				{
					throw new ComponentActivatorException("ComponentActivator: could not proxy " + base.Model.Implementation.FullName, innerException2);
				}
			}
			return obj;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000023DC File Offset: 0x000013DC
		protected virtual void ApplyCommissionConcerns(object instance)
		{
			instance = DefaultComponentActivator.GetUnproxiedInstance(instance);
			object[] commissionSteps = base.Model.LifecycleSteps.GetCommissionSteps();
			this.ApplyConcerns(commissionSteps, instance);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x0000240C File Offset: 0x0000140C
		protected virtual void ApplyDecommissionConcerns(object instance)
		{
			instance = DefaultComponentActivator.GetUnproxiedInstance(instance);
			object[] decommissionSteps = base.Model.LifecycleSteps.GetDecommissionSteps();
			this.ApplyConcerns(decommissionSteps, instance);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000243C File Offset: 0x0000143C
		protected virtual void ApplyConcerns(object[] steps, object instance)
		{
			foreach (ILifecycleConcern lifecycleConcern in steps)
			{
				lifecycleConcern.Apply(base.Model, instance);
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002470 File Offset: 0x00001470
		protected virtual ConstructorCandidate SelectEligibleConstructor(CreationContext context)
		{
			if (base.Model.Constructors.Count == 0)
			{
				return null;
			}
			if (base.Model.Constructors.Count == 1)
			{
				return base.Model.Constructors.FewerArgumentsCandidate;
			}
			ConstructorCandidate constructorCandidate = null;
			int num = 0;
			foreach (object obj in base.Model.Constructors)
			{
				ConstructorCandidate constructorCandidate2 = (ConstructorCandidate)obj;
				int num2 = 0;
				foreach (DependencyModel dep in constructorCandidate2.Dependencies)
				{
					if (this.CanSatisfyDependency(context, dep))
					{
						num2 += 2;
					}
					else
					{
						num2 -= 2;
					}
				}
				if (constructorCandidate == null || num < num2)
				{
					constructorCandidate = constructorCandidate2;
					num = num2;
				}
			}
			if (constructorCandidate == null)
			{
				throw new ComponentActivatorException("Could not find eligible constructor for " + base.Model.Implementation.FullName);
			}
			return constructorCandidate;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002574 File Offset: 0x00001574
		protected virtual bool CanSatisfyDependency(CreationContext context, DependencyModel dep)
		{
			return base.Kernel.Resolver.CanResolve(context, context.Handler, base.Model, dep);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002594 File Offset: 0x00001594
		protected virtual object[] CreateConstructorArguments(ConstructorCandidate constructor, CreationContext context, out Type[] signature)
		{
			signature = null;
			if (constructor == null)
			{
				return new object[0];
			}
			object[] array = new object[constructor.Constructor.GetParameters().Length];
			signature = new Type[array.Length];
			int num = 0;
			foreach (DependencyModel dependencyModel in constructor.Dependencies)
			{
				object obj;
				using (new DependencyTrackingScope(context, base.Model, constructor.Constructor, dependencyModel))
				{
					obj = base.Kernel.Resolver.Resolve(context, context.Handler, base.Model, dependencyModel);
				}
				array[num] = obj;
				signature[num++] = dependencyModel.TargetType;
			}
			return array;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002654 File Offset: 0x00001654
		protected virtual void SetUpProperties(object instance, CreationContext context)
		{
			instance = DefaultComponentActivator.GetUnproxiedInstance(instance);
			foreach (object obj in base.Model.Properties)
			{
				PropertySet propertySet = (PropertySet)obj;
				object obj2 = null;
				using (new DependencyTrackingScope(context, base.Model, propertySet.Property, propertySet.Dependency))
				{
					if (base.Kernel.Resolver.CanResolve(context, context.Handler, base.Model, propertySet.Dependency))
					{
						obj2 = base.Kernel.Resolver.Resolve(context, context.Handler, base.Model, propertySet.Dependency);
					}
				}
				if (obj2 != null)
				{
					MethodInfo setMethod = propertySet.Property.GetSetMethod();
					try
					{
						setMethod.Invoke(instance, new object[]
						{
							obj2
						});
					}
					catch (Exception innerException)
					{
						string message = string.Format("Error setting property {0} on type {1}, Component id is {2}. See inner exception for more information.", setMethod.Name, instance.GetType().FullName, base.Model.Name);
						throw new ComponentActivatorException(message, innerException);
					}
				}
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000027A8 File Offset: 0x000017A8
		private static object GetUnproxiedInstance(object instance)
		{
			if (!RemotingServices.IsTransparentProxy(instance))
			{
				IProxyTargetAccessor proxyTargetAccessor = instance as IProxyTargetAccessor;
				if (proxyTargetAccessor != null)
				{
					instance = proxyTargetAccessor.DynProxyGetTarget();
				}
			}
			return instance;
		}
	}
}
