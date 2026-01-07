using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Serialization;
using Castle.Core;
using Castle.Core.Internal;
using Castle.MicroKernel.ComponentActivator;
using Castle.MicroKernel.Handlers;
using Castle.MicroKernel.ModelBuilder;
using Castle.MicroKernel.Proxy;
using Castle.MicroKernel.Releasers;
using Castle.MicroKernel.Resolvers;
using Castle.MicroKernel.SubSystems.Configuration;
using Castle.MicroKernel.SubSystems.Conversion;
using Castle.MicroKernel.SubSystems.Naming;
using Castle.MicroKernel.SubSystems.Resource;

namespace Castle.MicroKernel
{
	// Token: 0x02000090 RID: 144
	[Serializable]
	public class DefaultKernel : KernelEventSupport, IKernel, IServiceProviderEx, IServiceProvider, IKernelEvents, IDisposable, IDeserializationCallback
	{
		// Token: 0x06000343 RID: 835 RVA: 0x0000AAAB File Offset: 0x00009AAB
		public DefaultKernel() : this(new NotSupportedProxyFactory())
		{
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000AAB8 File Offset: 0x00009AB8
		public DefaultKernel(IDependencyResolver resolver, IProxyFactory proxyFactory) : this(proxyFactory)
		{
			this.resolver = resolver;
			this.resolver.Initialize(new DependencyDelegate(this.RaiseDependencyResolving));
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000AAE0 File Offset: 0x00009AE0
		public DefaultKernel(IProxyFactory proxyFactory)
		{
			this.proxyFactory = proxyFactory;
			this.childKernels = new ArrayList();
			this.facilities = new ArrayList();
			this.subsystems = new Hashtable();
			this.RegisterSubSystems();
			this.releaserPolicy = new LifecycledComponentsReleasePolicy();
			this.handlerFactory = new DefaultHandlerFactory(this);
			this.modelBuilder = new DefaultComponentModelBuilder(this);
			this.resolver = new DefaultDependencyResolver(this);
			this.resolver.Initialize(new DependencyDelegate(this.RaiseDependencyResolving));
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000AB68 File Offset: 0x00009B68
		public DefaultKernel(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			MemberInfo[] serializableMembers = FormatterServices.GetSerializableMembers(base.GetType(), context);
			object[] data = (object[])info.GetValue("members", typeof(object[]));
			FormatterServices.PopulateObjectMembers(this, serializableMembers, data);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0000ABB0 File Offset: 0x00009BB0
		protected virtual void RegisterSubSystems()
		{
			this.AddSubSystem(SubSystemConstants.ConfigurationStoreKey, new DefaultConfigurationStore());
			this.AddSubSystem(SubSystemConstants.ConversionManagerKey, new DefaultConversionManager());
			this.AddSubSystem(SubSystemConstants.NamingKey, new DefaultNamingSubSystem());
			this.AddSubSystem(SubSystemConstants.ResourceKey, new DefaultResourceSubSystem());
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0000ABFD File Offset: 0x00009BFD
		public virtual void AddComponent(string key, Type classType)
		{
			this.AddComponent(key, classType, classType);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0000AC08 File Offset: 0x00009C08
		public void AddComponent(string key, Type classType, LifestyleType lifestyle)
		{
			this.AddComponent(key, classType, classType, lifestyle);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0000AC14 File Offset: 0x00009C14
		public void AddComponent(string key, Type classType, LifestyleType lifestyle, bool overwriteLifestyle)
		{
			this.AddComponent(key, classType, classType, lifestyle, overwriteLifestyle);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0000AC22 File Offset: 0x00009C22
		public virtual void AddComponent(string key, Type serviceType, Type classType)
		{
			this.AddComponent(key, serviceType, classType, LifestyleType.Singleton);
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000AC2E File Offset: 0x00009C2E
		public void AddComponent(string key, Type serviceType, Type classType, LifestyleType lifestyle)
		{
			this.AddComponent(key, serviceType, classType, lifestyle, false);
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0000AC3C File Offset: 0x00009C3C
		public void AddComponent(string key, Type serviceType, Type classType, LifestyleType lifestyle, bool overwriteLifestyle)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (serviceType == null)
			{
				throw new ArgumentNullException("serviceType");
			}
			if (classType == null)
			{
				throw new ArgumentNullException("classType");
			}
			if (lifestyle == LifestyleType.Undefined)
			{
				throw new ArgumentException("The specified lifestyle must be Thread, Transient, or Singleton.", "lifestyle");
			}
			ComponentModel componentModel = this.ComponentModelBuilder.BuildModel(key, serviceType, classType, null);
			if (overwriteLifestyle || componentModel.LifestyleType == LifestyleType.Undefined)
			{
				componentModel.LifestyleType = lifestyle;
			}
			this.RaiseComponentModelCreated(componentModel);
			IHandler handler = this.HandlerFactory.Create(componentModel);
			this.RegisterHandler(key, handler);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000ACC8 File Offset: 0x00009CC8
		public virtual void AddComponentWithExtendedProperties(string key, Type classType, IDictionary parameters)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			if (classType == null)
			{
				throw new ArgumentNullException("classType");
			}
			ComponentModel model = this.ComponentModelBuilder.BuildModel(key, classType, classType, parameters);
			this.RaiseComponentModelCreated(model);
			IHandler handler = this.HandlerFactory.Create(model);
			this.RegisterHandler(key, handler);
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0000AD2C File Offset: 0x00009D2C
		public virtual void AddComponentWithExtendedProperties(string key, Type serviceType, Type classType, IDictionary parameters)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (parameters == null)
			{
				throw new ArgumentNullException("parameters");
			}
			if (serviceType == null)
			{
				throw new ArgumentNullException("serviceType");
			}
			if (classType == null)
			{
				throw new ArgumentNullException("classType");
			}
			ComponentModel model = this.ComponentModelBuilder.BuildModel(key, serviceType, classType, parameters);
			this.RaiseComponentModelCreated(model);
			IHandler handler = this.HandlerFactory.Create(model);
			this.RegisterHandler(key, handler);
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0000ADA0 File Offset: 0x00009DA0
		public virtual void AddCustomComponent(ComponentModel model)
		{
			if (model == null)
			{
				throw new ArgumentNullException("model");
			}
			this.RaiseComponentModelCreated(model);
			IHandler handler = this.HandlerFactory.Create(model);
			object obj = model.ExtendedProperties["skip.registration"];
			if (obj != null)
			{
				this.RegisterHandler(model.Name, handler, (bool)obj);
				return;
			}
			this.RegisterHandler(model.Name, handler);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0000AE04 File Offset: 0x00009E04
		public void AddComponentInstance(string key, object instance)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			Type type = instance.GetType();
			ComponentModel componentModel = new ComponentModel(key, type, type);
			componentModel.CustomComponentActivator = typeof(ExternalInstanceActivator);
			componentModel.ExtendedProperties["instance"] = instance;
			this.RaiseComponentModelCreated(componentModel);
			IHandler handler = this.HandlerFactory.Create(componentModel);
			this.RegisterHandler(key, handler);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000AE7C File Offset: 0x00009E7C
		public void AddComponentInstance(string key, Type serviceType, object instance)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (serviceType == null)
			{
				throw new ArgumentNullException("serviceType");
			}
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			Type type = instance.GetType();
			ComponentModel componentModel = new ComponentModel(key, serviceType, type);
			componentModel.CustomComponentActivator = typeof(ExternalInstanceActivator);
			componentModel.ExtendedProperties["instance"] = instance;
			this.RaiseComponentModelCreated(componentModel);
			IHandler handler = this.HandlerFactory.Create(componentModel);
			this.RegisterHandler(key, handler);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000AF00 File Offset: 0x00009F00
		public void AddComponent<T>()
		{
			Type typeFromHandle = typeof(T);
			this.AddComponent(typeFromHandle.FullName, typeFromHandle);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0000AF28 File Offset: 0x00009F28
		public void AddComponent<T>(LifestyleType lifestyle)
		{
			Type typeFromHandle = typeof(T);
			this.AddComponent(typeFromHandle.FullName, typeFromHandle, lifestyle);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000AF50 File Offset: 0x00009F50
		public void AddComponent<T>(LifestyleType lifestyle, bool overwriteLifestyle)
		{
			Type typeFromHandle = typeof(T);
			this.AddComponent(typeFromHandle.FullName, typeFromHandle, lifestyle, overwriteLifestyle);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000AF78 File Offset: 0x00009F78
		public void AddComponent<T>(Type serviceType)
		{
			Type typeFromHandle = typeof(T);
			this.AddComponent(typeFromHandle.FullName, serviceType, typeFromHandle);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0000AFA0 File Offset: 0x00009FA0
		public void AddComponent<T>(Type serviceType, LifestyleType lifestyle)
		{
			Type typeFromHandle = typeof(T);
			this.AddComponent(typeFromHandle.FullName, serviceType, typeFromHandle, lifestyle);
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0000AFC8 File Offset: 0x00009FC8
		public void AddComponent<T>(Type serviceType, LifestyleType lifestyle, bool overwriteLifestyle)
		{
			Type typeFromHandle = typeof(T);
			this.AddComponent(typeFromHandle.FullName, serviceType, typeFromHandle, lifestyle, overwriteLifestyle);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0000AFF0 File Offset: 0x00009FF0
		public void AddComponentInstance<T>(object instance)
		{
			Type typeFromHandle = typeof(T);
			this.AddComponentInstance(typeFromHandle.FullName, instance);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0000B018 File Offset: 0x0000A018
		public void AddComponentInstance<T>(Type serviceType, object instance)
		{
			Type typeFromHandle = typeof(T);
			this.AddComponentInstance(typeFromHandle.FullName, serviceType, instance);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0000B040 File Offset: 0x0000A040
		public T Resolve<T>(IDictionary arguments)
		{
			Type typeFromHandle = typeof(T);
			return (T)((object)this.Resolve(typeFromHandle, arguments));
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0000B068 File Offset: 0x0000A068
		public T Resolve<T>()
		{
			Type typeFromHandle = typeof(T);
			return (T)((object)this.Resolve(typeFromHandle));
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0000B08C File Offset: 0x0000A08C
		public virtual bool RemoveComponent(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (!this.NamingSubSystem.Contains(key))
			{
				return this.Parent != null && this.Parent.RemoveComponent(key);
			}
			IHandler handler = this.GetHandler(key);
			if (handler.ComponentModel.Dependers.Length == 0)
			{
				this.NamingSubSystem.UnRegister(key);
				IHandler[] assignableHandlers = this.GetAssignableHandlers(handler.ComponentModel.Service);
				if (assignableHandlers.Length > 0)
				{
					this.NamingSubSystem[handler.ComponentModel.Service] = assignableHandlers[0];
				}
				else
				{
					this.NamingSubSystem.UnRegister(handler.ComponentModel.Service);
				}
				foreach (ComponentModel componentModel in handler.ComponentModel.Dependents)
				{
					componentModel.RemoveDepender(handler.ComponentModel);
				}
				this.RaiseComponentUnregistered(key, handler);
				this.DisposeHandler(handler);
				return true;
			}
			return false;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0000B184 File Offset: 0x0000A184
		public virtual bool HasComponent(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return this.NamingSubSystem.Contains(key) || (this.Parent != null && this.Parent.HasComponent(key));
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0000B1BC File Offset: 0x0000A1BC
		public virtual bool HasComponent(Type serviceType)
		{
			if (serviceType == null)
			{
				throw new ArgumentNullException("serviceType");
			}
			return this.NamingSubSystem.Contains(serviceType) || (serviceType.IsGenericType && this.NamingSubSystem.Contains(serviceType.GetGenericTypeDefinition())) || (this.Parent != null && this.Parent.HasComponent(serviceType));
		}

		// Token: 0x1700005C RID: 92
		public virtual object this[string key]
		{
			get
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				if (!this.HasComponent(key))
				{
					throw new ComponentNotFoundException(key);
				}
				IHandler handler = this.GetHandler(key);
				return this.ResolveComponent(handler);
			}
		}

		// Token: 0x1700005D RID: 93
		public virtual object this[Type service]
		{
			get
			{
				if (service == null)
				{
					throw new ArgumentNullException("service");
				}
				if (!this.HasComponent(service))
				{
					throw new ComponentNotFoundException(service);
				}
				IHandler handler = this.GetHandler(service);
				return this.ResolveComponent(handler, service);
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000B293 File Offset: 0x0000A293
		public object Resolve(Type service)
		{
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			return this[service];
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000B2AC File Offset: 0x0000A2AC
		public object Resolve(Type service, IDictionary arguments)
		{
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			if (arguments == null)
			{
				throw new ArgumentNullException("arguments");
			}
			if (!this.HasComponent(service))
			{
				throw new ComponentNotFoundException(service);
			}
			IHandler handler = this.GetHandler(service);
			return this.ResolveComponent(handler, service, arguments);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000B2F8 File Offset: 0x0000A2F8
		public object Resolve(string key, IDictionary arguments)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (arguments == null)
			{
				throw new ArgumentNullException("arguments");
			}
			if (!this.HasComponent(key))
			{
				throw new ComponentNotFoundException(key);
			}
			IHandler handler = this.GetHandler(key);
			return this.ResolveComponent(handler, arguments);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000B344 File Offset: 0x0000A344
		public void RegisterCustomDependencies(Type service, IDictionary dependencies)
		{
			IHandler handler = this.GetHandler(service);
			foreach (object obj in dependencies)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				handler.AddCustomDependencyValue(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
			}
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0000B3B4 File Offset: 0x0000A3B4
		public void RegisterCustomDependencies(string key, IDictionary dependencies)
		{
			IHandler handler = this.GetHandler(key);
			foreach (object obj in dependencies)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				handler.AddCustomDependencyValue(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
			}
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0000B424 File Offset: 0x0000A424
		public virtual object Resolve(string key, Type service)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			if (!this.HasComponent(key))
			{
				throw new ComponentNotFoundException(key);
			}
			IHandler handler = this.GetHandler(key);
			return this.ResolveComponent(handler, service);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0000B470 File Offset: 0x0000A470
		public TService[] ResolveServices<TService>()
		{
			List<TService> list = new List<TService>();
			IHandler[] handlers = this.GetHandlers(typeof(TService));
			foreach (IHandler handler in handlers)
			{
				if (handler.CurrentState == HandlerState.Valid)
				{
					list.Add((TService)((object)this.ResolveComponent(handler)));
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0000B4D0 File Offset: 0x0000A4D0
		public virtual object Resolve(string key, Type service, IDictionary arguments)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			if (!this.HasComponent(key))
			{
				throw new ComponentNotFoundException(key);
			}
			IHandler handler = this.GetHandler(key);
			return this.ResolveComponent(handler, service, arguments);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0000B51A File Offset: 0x0000A51A
		public virtual void ReleaseComponent(object instance)
		{
			if (this.ReleasePolicy.HasTrack(instance))
			{
				this.ReleasePolicy.Release(instance);
				return;
			}
			if (this.Parent != null)
			{
				this.Parent.ReleaseComponent(instance);
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600036B RID: 875 RVA: 0x0000B54B File Offset: 0x0000A54B
		public IHandlerFactory HandlerFactory
		{
			get
			{
				return this.handlerFactory;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0000B553 File Offset: 0x0000A553
		// (set) Token: 0x0600036D RID: 877 RVA: 0x0000B55B File Offset: 0x0000A55B
		public IComponentModelBuilder ComponentModelBuilder
		{
			get
			{
				return this.modelBuilder;
			}
			set
			{
				this.modelBuilder = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600036E RID: 878 RVA: 0x0000B564 File Offset: 0x0000A564
		// (set) Token: 0x0600036F RID: 879 RVA: 0x0000B56C File Offset: 0x0000A56C
		public IProxyFactory ProxyFactory
		{
			get
			{
				return this.proxyFactory;
			}
			set
			{
				this.proxyFactory = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000370 RID: 880 RVA: 0x0000B575 File Offset: 0x0000A575
		// (set) Token: 0x06000371 RID: 881 RVA: 0x0000B587 File Offset: 0x0000A587
		public virtual IConfigurationStore ConfigurationStore
		{
			get
			{
				return this.GetSubSystem(SubSystemConstants.ConfigurationStoreKey) as IConfigurationStore;
			}
			set
			{
				this.AddSubSystem(SubSystemConstants.ConfigurationStoreKey, value);
			}
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000B598 File Offset: 0x0000A598
		public virtual IHandler GetHandler(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			IHandler handler = this.NamingSubSystem.GetHandler(key);
			if (handler == null && this.Parent != null)
			{
				handler = this.WrapParentHandler(this.Parent.GetHandler(key));
			}
			return handler;
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000B5E0 File Offset: 0x0000A5E0
		public virtual IHandler GetHandler(Type service)
		{
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			IHandler handler = this.NamingSubSystem.GetHandler(service);
			if (handler == null && service.IsGenericType)
			{
				handler = this.NamingSubSystem.GetHandler(service.GetGenericTypeDefinition());
			}
			if (handler == null && this.Parent != null)
			{
				handler = this.WrapParentHandler(this.Parent.GetHandler(service));
			}
			return handler;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0000B644 File Offset: 0x0000A644
		public virtual IHandler[] GetHandlers(Type service)
		{
			IHandler[] array = this.NamingSubSystem.GetHandlers(service);
			if (service.IsGenericType && !service.IsGenericTypeDefinition)
			{
				IHandler[] handlers = this.NamingSubSystem.GetHandlers(service.GetGenericTypeDefinition());
				if (array.Length == 0)
				{
					array = handlers;
				}
				else
				{
					IHandler[] array2 = new IHandler[array.Length + handlers.Length];
					array.CopyTo(array2, 0);
					handlers.CopyTo(array2, array.Length);
					array = array2;
				}
			}
			if (this.Parent != null)
			{
				IHandler[] handlers2 = this.Parent.GetHandlers(service);
				if (handlers2.Length != 0)
				{
					IHandler[] array3 = new IHandler[array.Length + handlers2.Length];
					Array.Copy(array, array3, array.Length);
					Array.Copy(handlers2, 0, array3, array.Length, handlers2.Length);
					array = array3;
				}
			}
			return array;
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0000B6F0 File Offset: 0x0000A6F0
		public virtual IHandler[] GetAssignableHandlers(Type service)
		{
			return this.NamingSubSystem.GetAssignableHandlers(service);
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000376 RID: 886 RVA: 0x0000B6FE File Offset: 0x0000A6FE
		// (set) Token: 0x06000377 RID: 887 RVA: 0x0000B706 File Offset: 0x0000A706
		public virtual IReleasePolicy ReleasePolicy
		{
			get
			{
				return this.releaserPolicy;
			}
			set
			{
				this.releaserPolicy = value;
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0000B70F File Offset: 0x0000A70F
		public virtual void AddFacility(string key, IFacility facility)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (facility == null)
			{
				throw new ArgumentNullException("facility");
			}
			facility.Init(this, this.ConfigurationStore.GetFacilityConfiguration(key));
			this.facilities.Add(facility);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0000B750 File Offset: 0x0000A750
		public virtual IFacility[] GetFacilities()
		{
			IFacility[] array = new IFacility[this.facilities.Count];
			this.facilities.CopyTo(array, 0);
			return array;
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0000B77C File Offset: 0x0000A77C
		public virtual void AddSubSystem(string key, ISubSystem subsystem)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (subsystem == null)
			{
				throw new ArgumentNullException("facility");
			}
			subsystem.Init(this);
			this.subsystems[key] = subsystem;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0000B7AE File Offset: 0x0000A7AE
		public virtual ISubSystem GetSubSystem(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return this.subsystems[key] as ISubSystem;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0000B7CF File Offset: 0x0000A7CF
		public virtual void AddChildKernel(IKernel childKernel)
		{
			if (childKernel == null)
			{
				throw new ArgumentNullException("childKernel");
			}
			childKernel.Parent = this;
			this.childKernels.Add(childKernel);
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600037D RID: 893 RVA: 0x0000B7F3 File Offset: 0x0000A7F3
		// (set) Token: 0x0600037E RID: 894 RVA: 0x0000B7FC File Offset: 0x0000A7FC
		public virtual IKernel Parent
		{
			get
			{
				return this.parentKernel;
			}
			set
			{
				if (value == null)
				{
					if (this.parentKernel != null)
					{
						this.UnsubscribeFromParentKernel();
						this.RaiseRemovedAsChildKernel();
					}
					this.parentKernel = null;
					return;
				}
				if (this.parentKernel != value && this.parentKernel != null)
				{
					throw new KernelException("You can not change the kernel parent once set, use the RemoveChildKernel and AddChildKernel methods together to achieve this.");
				}
				this.parentKernel = value;
				this.SubscribeToParentKernel();
				this.RaiseAddedAsChildKernel();
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600037F RID: 895 RVA: 0x0000B857 File Offset: 0x0000A857
		public IDependencyResolver Resolver
		{
			get
			{
				return this.resolver;
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0000B860 File Offset: 0x0000A860
		public virtual IComponentActivator CreateComponentActivator(ComponentModel model)
		{
			if (model == null)
			{
				throw new ArgumentNullException("model");
			}
			IComponentActivator result;
			if (model.CustomComponentActivator == null)
			{
				result = new DefaultComponentActivator(model, this, new ComponentInstanceDelegate(this.RaiseComponentCreated), new ComponentInstanceDelegate(this.RaiseComponentDestroyed));
			}
			else
			{
				try
				{
					result = (IComponentActivator)Activator.CreateInstance(model.CustomComponentActivator, new object[]
					{
						model,
						this,
						new ComponentInstanceDelegate(this.RaiseComponentCreated),
						new ComponentInstanceDelegate(this.RaiseComponentDestroyed)
					});
				}
				catch (Exception innerException)
				{
					throw new KernelException("Could not instantiate custom activator", innerException);
				}
			}
			return result;
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000381 RID: 897 RVA: 0x0000B908 File Offset: 0x0000A908
		public GraphNode[] GraphNodes
		{
			get
			{
				GraphNode[] array = new GraphNode[this.NamingSubSystem.ComponentCount];
				int num = 0;
				IHandler[] handlers = this.NamingSubSystem.GetHandlers();
				foreach (IHandler handler in handlers)
				{
					array[num++] = handler.ComponentModel;
				}
				return array;
			}
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0000B95E File Offset: 0x0000A95E
		public virtual void RemoveChildKernel(IKernel childKernel)
		{
			if (childKernel == null)
			{
				throw new ArgumentNullException("childKernel");
			}
			childKernel.Parent = null;
			this.childKernels.Remove(childKernel);
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0000B981 File Offset: 0x0000A981
		public object GetService(Type serviceType)
		{
			return this.Resolve(serviceType);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0000B98C File Offset: 0x0000A98C
		public T GetService<T>()
		{
			Type typeFromHandle = typeof(T);
			return (T)((object)this.Resolve(typeFromHandle));
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0000B9B0 File Offset: 0x0000A9B0
		public virtual void Dispose()
		{
			this.DisposeSubKernels();
			this.TerminateFacilities();
			this.DisposeComponentsInstancesWithinTracker();
			this.DisposeHandlers();
			this.UnsubscribeFromParentKernel();
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0000B9D0 File Offset: 0x0000A9D0
		private void TerminateFacilities()
		{
			foreach (object obj in this.facilities)
			{
				IFacility facility = (IFacility)obj;
				facility.Terminate();
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0000BA28 File Offset: 0x0000AA28
		private void DisposeHandlers()
		{
			GraphNode[] graphNodes = this.GraphNodes;
			foreach (ComponentModel componentModel in TopologicalSortAlgo.Sort(graphNodes))
			{
				if (this.NamingSubSystem.Contains(componentModel.Name))
				{
					this.RemoveComponent(componentModel.Name);
				}
			}
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000BA7C File Offset: 0x0000AA7C
		private void UnsubscribeFromParentKernel()
		{
			if (this.parentKernel != null)
			{
				this.parentKernel.HandlerRegistered -= this.HandlerRegisteredOnParentKernel;
				this.parentKernel.ComponentRegistered -= this.RaiseComponentRegistered;
				this.parentKernel.ComponentUnregistered -= this.RaiseComponentUnregistered;
			}
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0000BAD8 File Offset: 0x0000AAD8
		private void SubscribeToParentKernel()
		{
			if (this.parentKernel != null)
			{
				this.parentKernel.HandlerRegistered += this.HandlerRegisteredOnParentKernel;
				this.parentKernel.ComponentRegistered += this.RaiseComponentRegistered;
				this.parentKernel.ComponentUnregistered += this.RaiseComponentUnregistered;
			}
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0000BB34 File Offset: 0x0000AB34
		private void HandlerRegisteredOnParentKernel(IHandler handler, ref bool stateChanged)
		{
			this.RaiseHandlerRegistered(handler);
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0000BB3D File Offset: 0x0000AB3D
		private void DisposeComponentsInstancesWithinTracker()
		{
			this.ReleasePolicy.Dispose();
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000BB4C File Offset: 0x0000AB4C
		private void DisposeSubKernels()
		{
			foreach (object obj in this.childKernels)
			{
				IKernel kernel = (IKernel)obj;
				kernel.Dispose();
			}
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000BBA4 File Offset: 0x0000ABA4
		protected void DisposeHandler(IHandler handler)
		{
			if (handler == null)
			{
				return;
			}
			if (handler is IDisposable)
			{
				((IDisposable)handler).Dispose();
			}
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000BBBD File Offset: 0x0000ABBD
		protected virtual IHandler WrapParentHandler(IHandler parentHandler)
		{
			if (parentHandler == null)
			{
				return null;
			}
			return parentHandler;
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600038F RID: 911 RVA: 0x0000BBC5 File Offset: 0x0000ABC5
		protected INamingSubSystem NamingSubSystem
		{
			get
			{
				return this.GetSubSystem(SubSystemConstants.NamingKey) as INamingSubSystem;
			}
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000BBD7 File Offset: 0x0000ABD7
		protected void RegisterHandler(string key, IHandler handler)
		{
			this.RegisterHandler(key, handler, false);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0000BBE2 File Offset: 0x0000ABE2
		protected void RegisterHandler(string key, IHandler handler, bool skipRegistration)
		{
			if (!skipRegistration)
			{
				this.NamingSubSystem.Register(key, handler);
			}
			base.RaiseHandlerRegistered(handler);
			base.RaiseComponentRegistered(key, handler);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000BC03 File Offset: 0x0000AC03
		protected object ResolveComponent(IHandler handler)
		{
			return this.ResolveComponent(handler, handler.ComponentModel.Service);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0000BC17 File Offset: 0x0000AC17
		protected object ResolveComponent(IHandler handler, Type service)
		{
			return this.ResolveComponent(handler, service, null);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0000BC22 File Offset: 0x0000AC22
		protected object ResolveComponent(IHandler handler, IDictionary additionalArguments)
		{
			return this.ResolveComponent(handler, handler.ComponentModel.Service, additionalArguments);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0000BC38 File Offset: 0x0000AC38
		protected object ResolveComponent(IHandler handler, Type service, IDictionary additionalArguments)
		{
			CreationContext context = this.CreateCreationContext(handler, service, additionalArguments);
			object obj = handler.Resolve(context);
			this.ReleasePolicy.Track(obj, handler);
			return obj;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0000BC65 File Offset: 0x0000AC65
		protected CreationContext CreateCreationContext(IHandler handler, Type typeToExtractGenericArguments, IDictionary additionalArguments)
		{
			return new CreationContext(handler, typeToExtractGenericArguments, additionalArguments);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0000BC70 File Offset: 0x0000AC70
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			MemberInfo[] serializableMembers = FormatterServices.GetSerializableMembers(base.GetType(), context);
			object[] objectData = FormatterServices.GetObjectData(this, serializableMembers);
			info.AddValue("members", objectData, typeof(object[]));
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0000BCB0 File Offset: 0x0000ACB0
		void IDeserializationCallback.OnDeserialization(object sender)
		{
		}

		// Token: 0x040000A9 RID: 169
		private IKernel parentKernel;

		// Token: 0x040000AA RID: 170
		private IHandlerFactory handlerFactory;

		// Token: 0x040000AB RID: 171
		private IComponentModelBuilder modelBuilder;

		// Token: 0x040000AC RID: 172
		private IDependencyResolver resolver;

		// Token: 0x040000AD RID: 173
		private IReleasePolicy releaserPolicy;

		// Token: 0x040000AE RID: 174
		private IProxyFactory proxyFactory;

		// Token: 0x040000AF RID: 175
		private IList facilities;

		// Token: 0x040000B0 RID: 176
		private IDictionary subsystems;

		// Token: 0x040000B1 RID: 177
		private IList childKernels;
	}
}
