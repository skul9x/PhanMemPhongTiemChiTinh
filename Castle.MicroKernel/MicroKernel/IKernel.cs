using System;
using System.Collections;
using Castle.Core;

namespace Castle.MicroKernel
{
	// Token: 0x0200008F RID: 143
	public interface IKernel : IServiceProviderEx, IServiceProvider, IKernelEvents, IDisposable
	{
		// Token: 0x06000308 RID: 776
		void AddComponent(string key, Type classType);

		// Token: 0x06000309 RID: 777
		void AddComponent(string key, Type classType, LifestyleType lifestyle);

		// Token: 0x0600030A RID: 778
		void AddComponent(string key, Type classType, LifestyleType lifestyle, bool overwriteLifestyle);

		// Token: 0x0600030B RID: 779
		void AddComponent(string key, Type serviceType, Type classType);

		// Token: 0x0600030C RID: 780
		void AddComponent(string key, Type serviceType, Type classType, LifestyleType lifestyle);

		// Token: 0x0600030D RID: 781
		void AddComponent(string key, Type serviceType, Type classType, LifestyleType lifestyle, bool overwriteLifestyle);

		// Token: 0x0600030E RID: 782
		void AddComponent<T>();

		// Token: 0x0600030F RID: 783
		void AddComponent<T>(LifestyleType lifestyle);

		// Token: 0x06000310 RID: 784
		void AddComponent<T>(LifestyleType lifestyle, bool overwriteLifestyle);

		// Token: 0x06000311 RID: 785
		void AddComponent<T>(Type serviceType);

		// Token: 0x06000312 RID: 786
		void AddComponent<T>(Type serviceType, LifestyleType lifestyle);

		// Token: 0x06000313 RID: 787
		void AddComponent<T>(Type serviceType, LifestyleType lifestyle, bool overwriteLifestyle);

		// Token: 0x06000314 RID: 788
		void AddComponentInstance<T>(object instance);

		// Token: 0x06000315 RID: 789
		void AddComponentInstance<T>(Type serviceType, object instance);

		// Token: 0x06000316 RID: 790
		void AddComponentWithExtendedProperties(string key, Type classType, IDictionary extendedProperties);

		// Token: 0x06000317 RID: 791
		void AddComponentWithExtendedProperties(string key, Type serviceType, Type classType, IDictionary extendedProperties);

		// Token: 0x06000318 RID: 792
		void AddCustomComponent(ComponentModel model);

		// Token: 0x06000319 RID: 793
		void AddComponentInstance(string key, object instance);

		// Token: 0x0600031A RID: 794
		void AddComponentInstance(string key, Type serviceType, object instance);

		// Token: 0x0600031B RID: 795
		bool RemoveComponent(string key);

		// Token: 0x0600031C RID: 796
		bool HasComponent(string key);

		// Token: 0x0600031D RID: 797
		bool HasComponent(Type service);

		// Token: 0x17000052 RID: 82
		object this[string key]
		{
			get;
		}

		// Token: 0x17000053 RID: 83
		object this[Type service]
		{
			get;
		}

		// Token: 0x06000320 RID: 800
		object Resolve(Type service);

		// Token: 0x06000321 RID: 801
		object Resolve(Type service, IDictionary arguments);

		// Token: 0x06000322 RID: 802
		object Resolve(string key, IDictionary arguments);

		// Token: 0x06000323 RID: 803
		object Resolve(string key, Type service);

		// Token: 0x06000324 RID: 804
		T Resolve<T>(IDictionary arguments);

		// Token: 0x06000325 RID: 805
		T Resolve<T>();

		// Token: 0x06000326 RID: 806
		TService[] ResolveServices<TService>();

		// Token: 0x06000327 RID: 807
		object Resolve(string key, Type service, IDictionary arguments);

		// Token: 0x06000328 RID: 808
		void RegisterCustomDependencies(Type service, IDictionary dependencies);

		// Token: 0x06000329 RID: 809
		void RegisterCustomDependencies(string key, IDictionary dependencies);

		// Token: 0x0600032A RID: 810
		void ReleaseComponent(object instance);

		// Token: 0x0600032B RID: 811
		IComponentActivator CreateComponentActivator(ComponentModel model);

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600032C RID: 812
		IComponentModelBuilder ComponentModelBuilder { get; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600032D RID: 813
		IHandlerFactory HandlerFactory { get; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600032E RID: 814
		// (set) Token: 0x0600032F RID: 815
		IConfigurationStore ConfigurationStore { get; set; }

		// Token: 0x06000330 RID: 816
		IHandler GetHandler(string key);

		// Token: 0x06000331 RID: 817
		IHandler GetHandler(Type service);

		// Token: 0x06000332 RID: 818
		IHandler[] GetHandlers(Type service);

		// Token: 0x06000333 RID: 819
		IHandler[] GetAssignableHandlers(Type service);

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000334 RID: 820
		// (set) Token: 0x06000335 RID: 821
		IReleasePolicy ReleasePolicy { get; set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000336 RID: 822
		IDependencyResolver Resolver { get; }

		// Token: 0x06000337 RID: 823
		void AddFacility(string key, IFacility facility);

		// Token: 0x06000338 RID: 824
		IFacility[] GetFacilities();

		// Token: 0x06000339 RID: 825
		void AddSubSystem(string key, ISubSystem subsystem);

		// Token: 0x0600033A RID: 826
		ISubSystem GetSubSystem(string key);

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600033B RID: 827
		// (set) Token: 0x0600033C RID: 828
		IProxyFactory ProxyFactory { get; set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600033D RID: 829
		// (set) Token: 0x0600033E RID: 830
		IKernel Parent { get; set; }

		// Token: 0x0600033F RID: 831
		void AddChildKernel(IKernel kernel);

		// Token: 0x06000340 RID: 832
		void RemoveChildKernel(IKernel kernel);

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000341 RID: 833
		GraphNode[] GraphNodes { get; }

		// Token: 0x06000342 RID: 834
		void RaiseHandlerRegistered(IHandler handler);
	}
}
