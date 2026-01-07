using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.ObjectBuilder;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000037 RID: 55
	public class UnityContainer : UnityContainerBase
	{
		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600013E RID: 318 RVA: 0x0000484C File Offset: 0x0000384C
		// (remove) Token: 0x0600013F RID: 319 RVA: 0x00004865 File Offset: 0x00003865
		private event EventHandler<RegisterEventArgs> registering;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x06000140 RID: 320 RVA: 0x0000487E File Offset: 0x0000387E
		// (remove) Token: 0x06000141 RID: 321 RVA: 0x00004897 File Offset: 0x00003897
		private event EventHandler<RegisterInstanceEventArgs> registeringInstance;

		// Token: 0x06000142 RID: 322 RVA: 0x000048B0 File Offset: 0x000038B0
		public UnityContainer() : this(null)
		{
			base.AddNewExtension<UnityDefaultStrategiesExtension>();
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000048C4 File Offset: 0x000038C4
		private UnityContainer(UnityContainer parent)
		{
			this.parent = parent;
			if (parent != null)
			{
				parent.lifetimeContainer.Add(this);
			}
			this.InitializeBuilderState();
			this.registering = (EventHandler<RegisterEventArgs>)Delegate.Combine(this.registering, new EventHandler<RegisterEventArgs>(delegate(object A_0, RegisterEventArgs A_1)
			{
			}));
			this.registeringInstance = (EventHandler<RegisterInstanceEventArgs>)Delegate.Combine(this.registeringInstance, new EventHandler<RegisterInstanceEventArgs>(delegate(object A_0, RegisterInstanceEventArgs A_1)
			{
			}));
			base.AddNewExtension<UnityDefaultBehaviorExtension>();
			base.AddNewExtension<InjectedMembers>();
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00004968 File Offset: 0x00003968
		public override IUnityContainer RegisterType(Type from, Type to, string name, LifetimeManager lifetimeManager, params InjectionMember[] injectionMembers)
		{
			if (to != null && !from.IsGenericType && !to.IsGenericType)
			{
				Microsoft.Practices.Unity.Utility.Guard.TypeIsAssignable(from, to, "from");
			}
			this.registering(this, new RegisterEventArgs(from, to, name, lifetimeManager));
			if (injectionMembers.Length > 0)
			{
				base.Configure<InjectedMembers>().ConfigureInjectionFor(to ?? from, name, injectionMembers);
			}
			return this;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x000049C8 File Offset: 0x000039C8
		public override IUnityContainer RegisterInstance(Type t, string name, object instance, LifetimeManager lifetime)
		{
			Microsoft.Practices.Unity.Utility.Guard.ArgumentNotNull(instance, "instance");
			Microsoft.Practices.Unity.Utility.Guard.ArgumentNotNull(lifetime, "lifetime");
			Microsoft.Practices.Unity.Utility.Guard.TypeIsAssignable(t, instance.GetType(), "instance");
			this.registeringInstance(this, new RegisterInstanceEventArgs(t, instance, name, lifetime));
			return this;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00004A14 File Offset: 0x00003A14
		public override object Resolve(Type t, string name)
		{
			return this.DoBuildUp(t, name);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00004BD4 File Offset: 0x00003BD4
		public override IEnumerable<object> ResolveAll(Type t)
		{
			UnityContainer.<ResolveAll>d__4 <ResolveAll>d__ = new UnityContainer.<ResolveAll>d__4(-2);
			<ResolveAll>d__.<>4__this = this;
			<ResolveAll>d__.<>3__t = t;
			return <ResolveAll>d__;
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00004BF8 File Offset: 0x00003BF8
		public override object BuildUp(Type t, object existing, string name)
		{
			Microsoft.Practices.Unity.Utility.Guard.ArgumentNotNull(existing, "existing");
			Microsoft.Practices.Unity.Utility.Guard.TypeIsAssignable(t, existing.GetType(), "existing");
			return this.DoBuildUp(t, existing, name);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00004C20 File Offset: 0x00003C20
		public override void Teardown(object o)
		{
			try
			{
				new Builder().TearDown<object>(this.locator, this.lifetimeContainer, this.policies, this.strategies.MakeStrategyChain(), o);
			}
			catch (BuildFailedException innerException)
			{
				throw new ResolutionFailedException(o.GetType(), null, innerException);
			}
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00004C78 File Offset: 0x00003C78
		public override IUnityContainer AddExtension(UnityContainerExtension extension)
		{
			this.extensions.Add(extension);
			extension.InitializeExtension(new UnityContainer.ExtensionContextImpl(this));
			lock (this.cachedStrategiesLock)
			{
				this.cachedStrategies = null;
			}
			return this;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00004CE8 File Offset: 0x00003CE8
		public override object Configure(Type configurationInterface)
		{
			return this.extensions.Find((UnityContainerExtension extension) => configurationInterface.IsAssignableFrom(extension.GetType()));
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00004D1C File Offset: 0x00003D1C
		public override IUnityContainer RemoveAllExtensions()
		{
			List<UnityContainerExtension> list = new List<UnityContainerExtension>(this.extensions);
			list.Reverse();
			foreach (UnityContainerExtension unityContainerExtension in list)
			{
				unityContainerExtension.Remove();
				IDisposable disposable = unityContainerExtension as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			this.extensions.Clear();
			this.strategies.Clear();
			this.policies.ClearAll();
			this.registeredNames.Clear();
			return this;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00004DB8 File Offset: 0x00003DB8
		public override IUnityContainer CreateChildContainer()
		{
			return new UnityContainer(this);
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00004DC0 File Offset: 0x00003DC0
		public override IUnityContainer Parent
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00004DC8 File Offset: 0x00003DC8
		public override void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00004DD4 File Offset: 0x00003DD4
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.lifetimeContainer != null)
				{
					this.lifetimeContainer.Dispose();
					this.lifetimeContainer = null;
					if (this.parent != null && this.parent.lifetimeContainer != null)
					{
						this.parent.lifetimeContainer.Remove(this);
					}
				}
				foreach (IDisposable disposable in Sequence.OfType<IDisposable>(this.extensions))
				{
					disposable.Dispose();
				}
				this.extensions.Clear();
			}
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00004E74 File Offset: 0x00003E74
		private object DoBuildUp(Type t, string name)
		{
			return this.DoBuildUp(t, null, name);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00004E80 File Offset: 0x00003E80
		private object DoBuildUp(Type t, object existing, string name)
		{
			object result;
			try
			{
				result = new Builder().BuildUp(this.locator, this.lifetimeContainer, this.policies, this.GetStrategies(), new NamedTypeBuildKey(t, name), existing);
			}
			catch (BuildFailedException innerException)
			{
				throw new ResolutionFailedException(t, name, innerException);
			}
			return result;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00004EDC File Offset: 0x00003EDC
		private IStrategyChain GetStrategies()
		{
			IStrategyChain strategyChain = this.cachedStrategies;
			if (strategyChain == null)
			{
				lock (this.cachedStrategiesLock)
				{
					if (this.cachedStrategies == null)
					{
						strategyChain = this.strategies.MakeStrategyChain();
						this.cachedStrategies = strategyChain;
					}
					else
					{
						strategyChain = this.cachedStrategies;
					}
				}
			}
			return strategyChain;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00004F40 File Offset: 0x00003F40
		private void InitializeBuilderState()
		{
			this.registeredNames = new NamedTypesRegistry(this.ParentNameRegistry);
			this.extensions = new List<UnityContainerExtension>();
			this.locator = new Locator(this.ParentLocator);
			this.lifetimeContainer = new LifetimeContainer();
			this.strategies = new StagedStrategyChain<UnityBuildStage>(this.ParentStrategies);
			this.buildPlanStrategies = new StagedStrategyChain<UnityBuildStage>(this.ParentBuildPlanStrategies);
			this.policies = new PolicyList(this.ParentPolicies);
			this.cachedStrategies = null;
			this.cachedStrategiesLock = new object();
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00004FCA File Offset: 0x00003FCA
		private StagedStrategyChain<UnityBuildStage> ParentStrategies
		{
			get
			{
				if (this.parent != null)
				{
					return this.parent.strategies;
				}
				return null;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00004FE1 File Offset: 0x00003FE1
		private StagedStrategyChain<UnityBuildStage> ParentBuildPlanStrategies
		{
			get
			{
				if (this.parent != null)
				{
					return this.parent.buildPlanStrategies;
				}
				return null;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00004FF8 File Offset: 0x00003FF8
		private PolicyList ParentPolicies
		{
			get
			{
				if (this.parent != null)
				{
					return this.parent.policies;
				}
				return null;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000158 RID: 344 RVA: 0x0000500F File Offset: 0x0000400F
		private Locator ParentLocator
		{
			get
			{
				if (this.parent != null)
				{
					return this.parent.locator;
				}
				return null;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00005026 File Offset: 0x00004026
		private NamedTypesRegistry ParentNameRegistry
		{
			get
			{
				if (this.parent != null)
				{
					return this.parent.registeredNames;
				}
				return null;
			}
		}

		// Token: 0x0400003E RID: 62
		private UnityContainer parent;

		// Token: 0x0400003F RID: 63
		private Locator locator;

		// Token: 0x04000040 RID: 64
		private LifetimeContainer lifetimeContainer;

		// Token: 0x04000041 RID: 65
		private StagedStrategyChain<UnityBuildStage> strategies;

		// Token: 0x04000042 RID: 66
		private StagedStrategyChain<UnityBuildStage> buildPlanStrategies;

		// Token: 0x04000043 RID: 67
		private PolicyList policies;

		// Token: 0x04000044 RID: 68
		private NamedTypesRegistry registeredNames;

		// Token: 0x04000045 RID: 69
		private List<UnityContainerExtension> extensions;

		// Token: 0x04000046 RID: 70
		private IStrategyChain cachedStrategies;

		// Token: 0x04000047 RID: 71
		private object cachedStrategiesLock;

		// Token: 0x0400004A RID: 74
		[CompilerGenerated]
		private static EventHandler<RegisterEventArgs> <>9__CachedAnonymousMethodDelegate2;

		// Token: 0x0400004B RID: 75
		[CompilerGenerated]
		private static EventHandler<RegisterInstanceEventArgs> <>9__CachedAnonymousMethodDelegate3;

		// Token: 0x02000038 RID: 56
		private class ExtensionContextImpl : ExtensionContext
		{
			// Token: 0x0600015C RID: 348 RVA: 0x0000503D File Offset: 0x0000403D
			public ExtensionContextImpl(UnityContainer container)
			{
				this.container = container;
			}

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x0600015D RID: 349 RVA: 0x0000504C File Offset: 0x0000404C
			public override IUnityContainer Container
			{
				get
				{
					return this.container;
				}
			}

			// Token: 0x17000038 RID: 56
			// (get) Token: 0x0600015E RID: 350 RVA: 0x00005054 File Offset: 0x00004054
			public override StagedStrategyChain<UnityBuildStage> Strategies
			{
				get
				{
					return this.container.strategies;
				}
			}

			// Token: 0x17000039 RID: 57
			// (get) Token: 0x0600015F RID: 351 RVA: 0x00005061 File Offset: 0x00004061
			public override StagedStrategyChain<UnityBuildStage> BuildPlanStrategies
			{
				get
				{
					return this.container.buildPlanStrategies;
				}
			}

			// Token: 0x1700003A RID: 58
			// (get) Token: 0x06000160 RID: 352 RVA: 0x0000506E File Offset: 0x0000406E
			public override IPolicyList Policies
			{
				get
				{
					return this.container.policies;
				}
			}

			// Token: 0x1700003B RID: 59
			// (get) Token: 0x06000161 RID: 353 RVA: 0x0000507B File Offset: 0x0000407B
			public override IReadWriteLocator Locator
			{
				get
				{
					return this.container.locator;
				}
			}

			// Token: 0x1700003C RID: 60
			// (get) Token: 0x06000162 RID: 354 RVA: 0x00005088 File Offset: 0x00004088
			public override ILifetimeContainer Lifetime
			{
				get
				{
					return this.container.lifetimeContainer;
				}
			}

			// Token: 0x06000163 RID: 355 RVA: 0x00005095 File Offset: 0x00004095
			public override void RegisterNamedType(Type t, string name)
			{
				this.container.registeredNames.RegisterType(t, name);
			}

			// Token: 0x14000005 RID: 5
			// (add) Token: 0x06000164 RID: 356 RVA: 0x000050A9 File Offset: 0x000040A9
			// (remove) Token: 0x06000165 RID: 357 RVA: 0x000050C7 File Offset: 0x000040C7
			public override event EventHandler<RegisterEventArgs> Registering
			{
				add
				{
					UnityContainer unityContainer = this.container;
					unityContainer.registering = (EventHandler<RegisterEventArgs>)Delegate.Combine(unityContainer.registering, value);
				}
				remove
				{
					UnityContainer unityContainer = this.container;
					unityContainer.registering = (EventHandler<RegisterEventArgs>)Delegate.Remove(unityContainer.registering, value);
				}
			}

			// Token: 0x14000006 RID: 6
			// (add) Token: 0x06000166 RID: 358 RVA: 0x000050E5 File Offset: 0x000040E5
			// (remove) Token: 0x06000167 RID: 359 RVA: 0x00005103 File Offset: 0x00004103
			public override event EventHandler<RegisterInstanceEventArgs> RegisteringInstance
			{
				add
				{
					UnityContainer unityContainer = this.container;
					unityContainer.registeringInstance = (EventHandler<RegisterInstanceEventArgs>)Delegate.Combine(unityContainer.registeringInstance, value);
				}
				remove
				{
					UnityContainer unityContainer = this.container;
					unityContainer.registeringInstance = (EventHandler<RegisterInstanceEventArgs>)Delegate.Remove(unityContainer.registeringInstance, value);
				}
			}

			// Token: 0x0400004C RID: 76
			private UnityContainer container;
		}
	}
}
