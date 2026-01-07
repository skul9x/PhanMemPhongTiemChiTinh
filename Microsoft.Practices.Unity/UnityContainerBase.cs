using System;
using System.Collections.Generic;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000032 RID: 50
	public abstract class UnityContainerBase : IUnityContainer, IDisposable
	{
		// Token: 0x060000F5 RID: 245 RVA: 0x00003E3D File Offset: 0x00002E3D
		public IUnityContainer RegisterType<T>(params InjectionMember[] injectionMembers)
		{
			return this.RegisterType(typeof(T), null, null, null, injectionMembers);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00003E53 File Offset: 0x00002E53
		public IUnityContainer RegisterType<TFrom, TTo>(params InjectionMember[] injectionMembers) where TTo : TFrom
		{
			return this.RegisterType(typeof(TFrom), typeof(TTo), null, null, injectionMembers);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00003E72 File Offset: 0x00002E72
		public IUnityContainer RegisterType<TFrom, TTo>(string name, params InjectionMember[] injectionMembers) where TTo : TFrom
		{
			return this.RegisterType(typeof(TFrom), typeof(TTo), name, null, injectionMembers);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00003E91 File Offset: 0x00002E91
		public IUnityContainer RegisterType<TFrom, TTo>(LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers) where TTo : TFrom
		{
			return this.RegisterType(typeof(TFrom), typeof(TTo), null, lifetimeManager, injectionMembers);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00003EB0 File Offset: 0x00002EB0
		public IUnityContainer RegisterType<TFrom, TTo>(string name, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers) where TTo : TFrom
		{
			return this.RegisterType(typeof(TFrom), typeof(TTo), name, lifetimeManager, injectionMembers);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00003ECF File Offset: 0x00002ECF
		public IUnityContainer RegisterType<T>(LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
		{
			return this.RegisterType(typeof(T), null, null, lifetimeManager, injectionMembers);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00003EE5 File Offset: 0x00002EE5
		public IUnityContainer RegisterType<T>(string name, params InjectionMember[] injectionMembers)
		{
			return this.RegisterType(typeof(T), null, name, null, injectionMembers);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00003EFB File Offset: 0x00002EFB
		public IUnityContainer RegisterType<T>(string name, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
		{
			return this.RegisterType(typeof(T), null, name, lifetimeManager, injectionMembers);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00003F11 File Offset: 0x00002F11
		public IUnityContainer RegisterType(Type t, params InjectionMember[] injectionMembers)
		{
			return this.RegisterType(t, null, null, null, injectionMembers);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00003F1E File Offset: 0x00002F1E
		public IUnityContainer RegisterType(Type from, Type to, params InjectionMember[] injectionMembers)
		{
			this.RegisterType(from, to, null, null, injectionMembers);
			return this;
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00003F2D File Offset: 0x00002F2D
		public IUnityContainer RegisterType(Type from, Type to, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
		{
			return this.RegisterType(from, to, null, lifetimeManager, injectionMembers);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00003F3B File Offset: 0x00002F3B
		public IUnityContainer RegisterType(Type t, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
		{
			return this.RegisterType(t, null, null, lifetimeManager, injectionMembers);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00003F48 File Offset: 0x00002F48
		public IUnityContainer RegisterType(Type t, string name, params InjectionMember[] injectionMembers)
		{
			return this.RegisterType(t, null, name, null, injectionMembers);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00003F55 File Offset: 0x00002F55
		public IUnityContainer RegisterType(Type t, string name, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
		{
			return this.RegisterType(t, null, name, lifetimeManager, injectionMembers);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00003F63 File Offset: 0x00002F63
		public IUnityContainer RegisterType(Type from, Type to, string name, params InjectionMember[] injectionMembers)
		{
			return this.RegisterType(from, to, name, null, injectionMembers);
		}

		// Token: 0x06000104 RID: 260
		public abstract IUnityContainer RegisterType(Type from, Type to, string name, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers);

		// Token: 0x06000105 RID: 261 RVA: 0x00003F71 File Offset: 0x00002F71
		public IUnityContainer RegisterInstance<TInterface>(TInterface instance)
		{
			return this.RegisterInstance(typeof(TInterface), null, instance, new ContainerControlledLifetimeManager());
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00003F8F File Offset: 0x00002F8F
		public IUnityContainer RegisterInstance<TInterface>(TInterface instance, LifetimeManager lifetimeManager)
		{
			return this.RegisterInstance(typeof(TInterface), null, instance, lifetimeManager);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00003FA9 File Offset: 0x00002FA9
		public IUnityContainer RegisterInstance<TInterface>(string name, TInterface instance)
		{
			return this.RegisterInstance(typeof(TInterface), name, instance, new ContainerControlledLifetimeManager());
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00003FC7 File Offset: 0x00002FC7
		public IUnityContainer RegisterInstance<TInterface>(string name, TInterface instance, LifetimeManager lifetimeManager)
		{
			return this.RegisterInstance(typeof(TInterface), name, instance, lifetimeManager);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00003FE1 File Offset: 0x00002FE1
		public IUnityContainer RegisterInstance(Type t, object instance)
		{
			return this.RegisterInstance(t, null, instance, new ContainerControlledLifetimeManager());
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00003FF1 File Offset: 0x00002FF1
		public IUnityContainer RegisterInstance(Type t, object instance, LifetimeManager lifetimeManager)
		{
			return this.RegisterInstance(t, null, instance, lifetimeManager);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00003FFD File Offset: 0x00002FFD
		public IUnityContainer RegisterInstance(Type t, string name, object instance)
		{
			return this.RegisterInstance(t, name, instance, new ContainerControlledLifetimeManager());
		}

		// Token: 0x0600010C RID: 268
		public abstract IUnityContainer RegisterInstance(Type t, string name, object instance, LifetimeManager lifetime);

		// Token: 0x0600010D RID: 269 RVA: 0x0000400D File Offset: 0x0000300D
		public T Resolve<T>()
		{
			return (T)((object)this.Resolve(typeof(T)));
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00004024 File Offset: 0x00003024
		public T Resolve<T>(string name)
		{
			return (T)((object)this.Resolve(typeof(T), name));
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000403C File Offset: 0x0000303C
		public object Resolve(Type t)
		{
			return this.Resolve(t, null);
		}

		// Token: 0x06000110 RID: 272
		public abstract object Resolve(Type t, string name);

		// Token: 0x06000111 RID: 273 RVA: 0x000041DC File Offset: 0x000031DC
		public IEnumerable<T> ResolveAll<T>()
		{
			UnityContainerBase.<ResolveAll>d__0<T> <ResolveAll>d__ = new UnityContainerBase.<ResolveAll>d__0<T>(-2);
			<ResolveAll>d__.<>4__this = this;
			return <ResolveAll>d__;
		}

		// Token: 0x06000112 RID: 274
		public abstract IEnumerable<object> ResolveAll(Type t);

		// Token: 0x06000113 RID: 275 RVA: 0x000041F9 File Offset: 0x000031F9
		public T BuildUp<T>(T existing)
		{
			return (T)((object)this.BuildUp(typeof(T), existing, null));
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00004217 File Offset: 0x00003217
		public T BuildUp<T>(T existing, string name)
		{
			return (T)((object)this.BuildUp(typeof(T), existing, name));
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00004235 File Offset: 0x00003235
		public object BuildUp(Type t, object existing)
		{
			return this.BuildUp(t, existing, null);
		}

		// Token: 0x06000116 RID: 278
		public abstract object BuildUp(Type t, object existing, string name);

		// Token: 0x06000117 RID: 279
		public abstract void Teardown(object o);

		// Token: 0x06000118 RID: 280
		public abstract IUnityContainer AddExtension(UnityContainerExtension extension);

		// Token: 0x06000119 RID: 281 RVA: 0x00004240 File Offset: 0x00003240
		public IUnityContainer AddNewExtension<TExtension>() where TExtension : UnityContainerExtension, new()
		{
			return this.AddExtension(Activator.CreateInstance<TExtension>());
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00004252 File Offset: 0x00003252
		public TConfigurator Configure<TConfigurator>() where TConfigurator : IUnityContainerExtensionConfigurator
		{
			return (TConfigurator)((object)this.Configure(typeof(TConfigurator)));
		}

		// Token: 0x0600011B RID: 283
		public abstract object Configure(Type configurationInterface);

		// Token: 0x0600011C RID: 284
		public abstract IUnityContainer RemoveAllExtensions();

		// Token: 0x0600011D RID: 285
		public abstract IUnityContainer CreateChildContainer();

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600011E RID: 286
		public abstract IUnityContainer Parent { get; }

		// Token: 0x0600011F RID: 287
		public abstract void Dispose();
	}
}
