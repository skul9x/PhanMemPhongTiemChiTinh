using System;
using System.Reflection;
using System.Runtime.Serialization;
using Castle.Core;
using Castle.Core.Interceptor;
using Castle.DynamicProxy;
using Castle.MicroKernel;
using Castle.MicroKernel.Proxy;

namespace Castle.Windsor.Proxy
{
	// Token: 0x02000028 RID: 40
	[Serializable]
	public class DefaultProxyFactory : AbstractProxyFactory, IDeserializationCallback
	{
		// Token: 0x0600010A RID: 266 RVA: 0x00004C50 File Offset: 0x00003C50
		public DefaultProxyFactory()
		{
			this.Init();
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00004C60 File Offset: 0x00003C60
		public override object Create(IKernel kernel, object target, ComponentModel model, params object[] constructorArguments)
		{
			IInterceptor[] interceptors = base.ObtainInterceptors(kernel, model);
			ProxyOptions proxyOptions = ProxyUtil.ObtainProxyOptions(model, true);
			ProxyGenerationOptions options = DefaultProxyFactory.CreateProxyGenerationOptionsFrom(proxyOptions);
			this.CustomizeOptions(options, kernel, model, constructorArguments);
			Type[] interfaces = proxyOptions.AdditionalInterfaces;
			object obj;
			if (model.Service.IsInterface)
			{
				if (proxyOptions.OmitTarget)
				{
					obj = this.generator.CreateInterfaceProxyWithoutTarget(model.Service, interfaces, options, interceptors);
				}
				else
				{
					if (!proxyOptions.UseSingleInterfaceProxy)
					{
						interfaces = this.CollectInterfaces(interfaces, model);
					}
					obj = this.generator.CreateInterfaceProxyWithTarget(model.Service, interfaces, target, options, interceptors);
				}
			}
			else
			{
				obj = this.generator.CreateClassProxy(model.Implementation, interfaces, options, constructorArguments, interceptors);
			}
			this.CustomizeProxy(obj, options, kernel, model);
			return obj;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00004D14 File Offset: 0x00003D14
		protected static ProxyGenerationOptions CreateProxyGenerationOptionsFrom(ProxyOptions proxyOptions)
		{
			ProxyGenerationOptions proxyGenerationOptions = new ProxyGenerationOptions();
			if (proxyOptions.Hook != null)
			{
				proxyGenerationOptions.Hook = new ProxyGenerationHookAdapter(proxyOptions.Hook);
			}
			if (proxyOptions.UseMarshalByRefAsBaseClass)
			{
				proxyGenerationOptions.BaseTypeForInterfaceProxy = typeof(MarshalByRefObject);
			}
			return proxyGenerationOptions;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00004D59 File Offset: 0x00003D59
		protected virtual void CustomizeProxy(object proxy, ProxyGenerationOptions options, IKernel kernel, ComponentModel model)
		{
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00004D5B File Offset: 0x00003D5B
		protected virtual void CustomizeOptions(ProxyGenerationOptions options, IKernel kernel, ComponentModel model, object[] arguments)
		{
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00004D60 File Offset: 0x00003D60
		public override bool RequiresTargetInstance(IKernel kernel, ComponentModel model)
		{
			ProxyOptions proxyOptions = ProxyUtil.ObtainProxyOptions(model, true);
			return model.Service.IsInterface && !proxyOptions.OmitTarget;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00004D90 File Offset: 0x00003D90
		protected Type[] CollectInterfaces(Type[] interfaces, ComponentModel model)
		{
			Type[] array = model.Implementation.FindInterfaces(new TypeFilter(this.EmptyTypeFilter), model.Service);
			if (interfaces == null || interfaces.Length == 0)
			{
				interfaces = array;
			}
			else if (array != null && array.Length > 0)
			{
				Type[] array2 = new Type[interfaces.Length + array.Length];
				interfaces.CopyTo(array2, 0);
				array.CopyTo(array2, interfaces.Length);
				interfaces = array2;
			}
			return interfaces;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00004DF4 File Offset: 0x00003DF4
		private bool EmptyTypeFilter(Type type, object criteria)
		{
			Type c = (Type)criteria;
			return !type.IsAssignableFrom(c);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00004E12 File Offset: 0x00003E12
		public void OnDeserialization(object sender)
		{
			this.Init();
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00004E1A File Offset: 0x00003E1A
		private void Init()
		{
			this.generator = new ProxyGenerator();
		}

		// Token: 0x0400003A RID: 58
		[NonSerialized]
		protected ProxyGenerator generator;
	}
}
