using System;
using System.Collections.Generic;

namespace Microsoft.Practices.Unity
{
	// Token: 0x0200001A RID: 26
	public interface IUnityContainer : IDisposable
	{
		// Token: 0x06000079 RID: 121
		IUnityContainer RegisterType<T>(params InjectionMember[] injectionMembers);

		// Token: 0x0600007A RID: 122
		IUnityContainer RegisterType<TFrom, TTo>(params InjectionMember[] injectionMembers) where TTo : TFrom;

		// Token: 0x0600007B RID: 123
		IUnityContainer RegisterType<TFrom, TTo>(LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers) where TTo : TFrom;

		// Token: 0x0600007C RID: 124
		IUnityContainer RegisterType<TFrom, TTo>(string name, params InjectionMember[] injectionMembers) where TTo : TFrom;

		// Token: 0x0600007D RID: 125
		IUnityContainer RegisterType<TFrom, TTo>(string name, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers) where TTo : TFrom;

		// Token: 0x0600007E RID: 126
		IUnityContainer RegisterType<T>(LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers);

		// Token: 0x0600007F RID: 127
		IUnityContainer RegisterType<T>(string name, params InjectionMember[] injectionMembers);

		// Token: 0x06000080 RID: 128
		IUnityContainer RegisterType<T>(string name, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers);

		// Token: 0x06000081 RID: 129
		IUnityContainer RegisterType(Type t, params InjectionMember[] injectionMembers);

		// Token: 0x06000082 RID: 130
		IUnityContainer RegisterType(Type from, Type to, params InjectionMember[] injectionMembers);

		// Token: 0x06000083 RID: 131
		IUnityContainer RegisterType(Type from, Type to, string name, params InjectionMember[] injectionMembers);

		// Token: 0x06000084 RID: 132
		IUnityContainer RegisterType(Type from, Type to, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers);

		// Token: 0x06000085 RID: 133
		IUnityContainer RegisterType(Type t, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers);

		// Token: 0x06000086 RID: 134
		IUnityContainer RegisterType(Type t, string name, params InjectionMember[] injectionMembers);

		// Token: 0x06000087 RID: 135
		IUnityContainer RegisterType(Type t, string name, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers);

		// Token: 0x06000088 RID: 136
		IUnityContainer RegisterType(Type from, Type to, string name, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers);

		// Token: 0x06000089 RID: 137
		IUnityContainer RegisterInstance<TInterface>(TInterface instance);

		// Token: 0x0600008A RID: 138
		IUnityContainer RegisterInstance<TInterface>(TInterface instance, LifetimeManager lifetimeManager);

		// Token: 0x0600008B RID: 139
		IUnityContainer RegisterInstance<TInterface>(string name, TInterface instance);

		// Token: 0x0600008C RID: 140
		IUnityContainer RegisterInstance<TInterface>(string name, TInterface instance, LifetimeManager lifetimeManager);

		// Token: 0x0600008D RID: 141
		IUnityContainer RegisterInstance(Type t, object instance);

		// Token: 0x0600008E RID: 142
		IUnityContainer RegisterInstance(Type t, object instance, LifetimeManager lifetimeManager);

		// Token: 0x0600008F RID: 143
		IUnityContainer RegisterInstance(Type t, string name, object instance);

		// Token: 0x06000090 RID: 144
		IUnityContainer RegisterInstance(Type t, string name, object instance, LifetimeManager lifetime);

		// Token: 0x06000091 RID: 145
		T Resolve<T>();

		// Token: 0x06000092 RID: 146
		T Resolve<T>(string name);

		// Token: 0x06000093 RID: 147
		object Resolve(Type t);

		// Token: 0x06000094 RID: 148
		object Resolve(Type t, string name);

		// Token: 0x06000095 RID: 149
		IEnumerable<T> ResolveAll<T>();

		// Token: 0x06000096 RID: 150
		IEnumerable<object> ResolveAll(Type t);

		// Token: 0x06000097 RID: 151
		T BuildUp<T>(T existing);

		// Token: 0x06000098 RID: 152
		T BuildUp<T>(T existing, string name);

		// Token: 0x06000099 RID: 153
		object BuildUp(Type t, object existing);

		// Token: 0x0600009A RID: 154
		object BuildUp(Type t, object existing, string name);

		// Token: 0x0600009B RID: 155
		void Teardown(object o);

		// Token: 0x0600009C RID: 156
		IUnityContainer AddExtension(UnityContainerExtension extension);

		// Token: 0x0600009D RID: 157
		IUnityContainer AddNewExtension<TExtension>() where TExtension : UnityContainerExtension, new();

		// Token: 0x0600009E RID: 158
		TConfigurator Configure<TConfigurator>() where TConfigurator : IUnityContainerExtensionConfigurator;

		// Token: 0x0600009F RID: 159
		object Configure(Type configurationInterface);

		// Token: 0x060000A0 RID: 160
		IUnityContainer RemoveAllExtensions();

		// Token: 0x060000A1 RID: 161
		IUnityContainer CreateChildContainer();

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000A2 RID: 162
		IUnityContainer Parent { get; }
	}
}
