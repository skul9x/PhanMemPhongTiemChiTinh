using System;
using System.Collections;
using Castle.Core;
using Castle.MicroKernel.SubSystems.Conversion;
using Castle.MicroKernel.Util;

namespace Castle.MicroKernel.Resolvers
{
	// Token: 0x02000062 RID: 98
	[Serializable]
	public class DefaultDependencyResolver : IDependencyResolver, ISubDependencyResolver
	{
		// Token: 0x060001BD RID: 445 RVA: 0x0000752F File Offset: 0x0000652F
		public DefaultDependencyResolver(IKernel kernel)
		{
			this.kernel = kernel;
			this.converter = (ITypeConverter)kernel.GetSubSystem(SubSystemConstants.ConversionManagerKey);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000755F File Offset: 0x0000655F
		public void Initialize(DependencyDelegate dependencyDelegate)
		{
			this.dependencyResolvingDelegate = dependencyDelegate;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00007568 File Offset: 0x00006568
		public void AddSubResolver(ISubDependencyResolver subResolver)
		{
			if (subResolver == null)
			{
				throw new ArgumentNullException("subResolver");
			}
			this.subResolvers.Add(subResolver);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00007585 File Offset: 0x00006585
		public void RemoveSubResolver(ISubDependencyResolver subResolver)
		{
			if (subResolver == null)
			{
				throw new ArgumentNullException("subResolver");
			}
			this.subResolvers.Remove(subResolver);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x000075A4 File Offset: 0x000065A4
		public bool CanResolve(CreationContext context, ISubDependencyResolver parentResolver, ComponentModel model, DependencyModel dependency)
		{
			if (context != null && context.CanResolve(context, parentResolver, model, dependency))
			{
				return true;
			}
			IHandler handler = this.kernel.GetHandler(model.Name);
			if (handler != null && handler != parentResolver && handler.CanResolve(context, parentResolver, model, dependency))
			{
				return true;
			}
			if (parentResolver != null && parentResolver.CanResolve(context, parentResolver, model, dependency))
			{
				return true;
			}
			foreach (object obj in this.subResolvers)
			{
				ISubDependencyResolver subDependencyResolver = (ISubDependencyResolver)obj;
				if (subDependencyResolver.CanResolve(context, parentResolver, model, dependency))
				{
					return true;
				}
			}
			if (dependency.DependencyType == DependencyType.Service || dependency.DependencyType == DependencyType.ServiceOverride)
			{
				return this.CanResolveServiceDependency(context, model, dependency);
			}
			return this.CanResolveParameterDependency(model, dependency);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00007680 File Offset: 0x00006680
		public object Resolve(CreationContext context, ISubDependencyResolver parentResolver, ComponentModel model, DependencyModel dependency)
		{
			object obj = null;
			bool flag = false;
			if (context != null && context.CanResolve(context, parentResolver, model, dependency))
			{
				obj = context.Resolve(context, parentResolver, model, dependency);
				flag = true;
			}
			IHandler handler = this.kernel.GetHandler(model.Name);
			if (!flag && handler != parentResolver && handler.CanResolve(context, parentResolver, model, dependency))
			{
				obj = handler.Resolve(context, parentResolver, model, dependency);
				flag = true;
			}
			if (!flag && parentResolver != null && parentResolver.CanResolve(context, parentResolver, model, dependency))
			{
				obj = parentResolver.Resolve(context, parentResolver, model, dependency);
				flag = true;
			}
			if (!flag)
			{
				foreach (object obj2 in this.subResolvers)
				{
					ISubDependencyResolver subDependencyResolver = (ISubDependencyResolver)obj2;
					if (subDependencyResolver.CanResolve(context, parentResolver, model, dependency))
					{
						obj = subDependencyResolver.Resolve(context, parentResolver, model, dependency);
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				if (dependency.DependencyType == DependencyType.Service || dependency.DependencyType == DependencyType.ServiceOverride)
				{
					obj = this.ResolveServiceDependency(context, model, dependency);
				}
				else
				{
					obj = this.ResolveParameterDependency(context, model, dependency);
				}
			}
			if (obj == null && !dependency.IsOptional)
			{
				string text = string.Empty;
				if (model.Implementation != null)
				{
					text = model.Implementation.FullName;
				}
				string message = string.Format("Could not resolve non-optional dependency for '{0}' ({1}). Parameter '{2}' type '{3}'", new object[]
				{
					model.Name,
					text,
					dependency.DependencyKey,
					dependency.TargetType.FullName
				});
				throw new DependencyResolverException(message);
			}
			this.RaiseDependencyResolving(model, dependency, obj);
			return obj;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000781C File Offset: 0x0000681C
		protected virtual bool CanResolveServiceDependency(CreationContext context, ComponentModel model, DependencyModel dependency)
		{
			if (dependency.DependencyType == DependencyType.ServiceOverride)
			{
				return this.HasComponentInValidState(dependency.DependencyKey);
			}
			ParameterModel parameterModel = this.ObtainParameterModelMatchingDependency(dependency, model);
			if (parameterModel != null)
			{
				string key = this.ExtractComponentKey(parameterModel.Value, parameterModel.Name);
				return this.HasComponentInValidState(key);
			}
			if (dependency.TargetType == typeof(IKernel))
			{
				return true;
			}
			if (dependency.TargetType != null)
			{
				return this.HasComponentInValidState(context, dependency.TargetType);
			}
			return this.HasComponentInValidState(dependency.DependencyKey);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000789C File Offset: 0x0000689C
		protected virtual bool CanResolveParameterDependency(ComponentModel model, DependencyModel dependency)
		{
			ParameterModel parameterModel = this.ObtainParameterModelMatchingDependency(dependency, model);
			return parameterModel != null;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x000078BC File Offset: 0x000068BC
		protected virtual object ResolveServiceDependency(CreationContext context, ComponentModel model, DependencyModel dependency)
		{
			IHandler handler = null;
			if (dependency.DependencyType == DependencyType.Service)
			{
				ParameterModel parameterModel = this.ObtainParameterModelMatchingDependency(dependency, model);
				if (parameterModel != null)
				{
					dependency.DependencyKey = this.ExtractComponentKey(parameterModel.Value, parameterModel.Name);
					dependency.DependencyType = DependencyType.ServiceOverride;
				}
			}
			if (dependency.TargetType == typeof(IKernel))
			{
				return this.kernel;
			}
			if (dependency.DependencyType == DependencyType.ServiceOverride)
			{
				handler = this.kernel.GetHandler(dependency.DependencyKey);
			}
			else
			{
				IHandler[] handlers = this.kernel.GetHandlers(dependency.TargetType);
				foreach (IHandler handler2 in handlers)
				{
					if (!context.HandlerIsCurrentlyBeingResolved(handler2))
					{
						handler = handler2;
						break;
					}
				}
				if (handler == null)
				{
					throw new DependencyResolverException(string.Concat(new object[]
					{
						"Cycle detected in configuration.\r\nComponent ",
						model.Name,
						" has a dependency on ",
						dependency.TargetType,
						", but it doesn't provide an override.\r\nYou must provide an override if a component has a dependency on a service that it - itself - provides"
					}));
				}
			}
			if (handler == null)
			{
				return null;
			}
			context = this.RebuildContextForParameter(context, dependency.TargetType);
			return handler.Resolve(context);
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x000079D4 File Offset: 0x000069D4
		protected virtual object ResolveParameterDependency(CreationContext context, ComponentModel model, DependencyModel dependency)
		{
			ParameterModel parameterModel = this.ObtainParameterModelMatchingDependency(dependency, model);
			if (parameterModel != null)
			{
				this.converter.Context.PushModel(model);
				try
				{
					if (parameterModel.Value != null || parameterModel.ConfigValue == null)
					{
						return this.converter.PerformConversion(parameterModel.Value, dependency.TargetType);
					}
					return this.converter.PerformConversion(parameterModel.ConfigValue, dependency.TargetType);
				}
				finally
				{
					this.converter.Context.PopModel();
				}
			}
			return null;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00007A68 File Offset: 0x00006A68
		protected virtual ParameterModel ObtainParameterModelMatchingDependency(DependencyModel dependency, ComponentModel model)
		{
			string dependencyKey = dependency.DependencyKey;
			if (dependencyKey == null)
			{
				return null;
			}
			return model.Parameters[dependencyKey];
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00007A8D File Offset: 0x00006A8D
		protected virtual string ExtractComponentKey(string keyValue, string name)
		{
			if (!ReferenceExpressionUtil.IsReference(keyValue))
			{
				throw new DependencyResolverException(string.Format("Key invalid for parameter {0}. Thus the kernel was unable to override the service dependency", name));
			}
			return ReferenceExpressionUtil.ExtractComponentKey(keyValue);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00007AAE File Offset: 0x00006AAE
		private void RaiseDependencyResolving(ComponentModel model, DependencyModel dependency, object value)
		{
			this.dependencyResolvingDelegate(model, dependency, value);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00007AC0 File Offset: 0x00006AC0
		private bool HasComponentInValidState(string key)
		{
			IHandler handler = this.kernel.GetHandler(key);
			return DefaultDependencyResolver.IsHandlerInValidState(handler);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00007AE0 File Offset: 0x00006AE0
		private bool HasComponentInValidState(CreationContext context, Type service)
		{
			IHandler[] handlers = this.kernel.GetHandlers(service);
			foreach (IHandler handler in handlers)
			{
				if (context == null || !context.HandlerIsCurrentlyBeingResolved(handler))
				{
					return DefaultDependencyResolver.IsHandlerInValidState(handler);
				}
			}
			return false;
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00007B2B File Offset: 0x00006B2B
		private static bool IsHandlerInValidState(IHandler handler)
		{
			return handler != null && handler.CurrentState == HandlerState.Valid;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00007B3B File Offset: 0x00006B3B
		private CreationContext RebuildContextForParameter(CreationContext current, Type parameterType)
		{
			if (parameterType.ContainsGenericParameters)
			{
				return current;
			}
			return new CreationContext(current.Handler, parameterType, current);
		}

		// Token: 0x04000070 RID: 112
		private readonly IKernel kernel;

		// Token: 0x04000071 RID: 113
		private readonly ITypeConverter converter;

		// Token: 0x04000072 RID: 114
		private DependencyDelegate dependencyResolvingDelegate;

		// Token: 0x04000073 RID: 115
		private IList subResolvers = new ArrayList();
	}
}
