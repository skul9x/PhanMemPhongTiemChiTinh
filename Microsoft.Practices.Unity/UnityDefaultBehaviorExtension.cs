using System;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Properties;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000039 RID: 57
	public class UnityDefaultBehaviorExtension : UnityContainerExtension
	{
		// Token: 0x06000168 RID: 360 RVA: 0x00005124 File Offset: 0x00004124
		protected override void Initialize()
		{
			base.Context.Registering += this.OnRegister;
			base.Context.RegisteringInstance += this.OnRegisterInstance;
			base.Container.RegisterInstance<IUnityContainer>(base.Container, new UnityDefaultBehaviorExtension.ContainerLifetimeManager());
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00005176 File Offset: 0x00004176
		public override void Remove()
		{
			base.Context.Registering -= this.OnRegister;
			base.Context.RegisteringInstance -= this.OnRegisterInstance;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x000051A8 File Offset: 0x000041A8
		private void OnRegister(object sender, RegisterEventArgs e)
		{
			base.Context.RegisterNamedType(e.TypeFrom, e.Name);
			if (e.TypeTo != null)
			{
				if (e.TypeFrom.IsGenericTypeDefinition && e.TypeTo.IsGenericTypeDefinition)
				{
					base.Context.Policies.Set<IBuildKeyMappingPolicy>(new GenericTypeBuildKeyMappingPolicy(new NamedTypeBuildKey(e.TypeTo, e.Name)), new NamedTypeBuildKey(e.TypeFrom, e.Name));
				}
				else
				{
					base.Context.Policies.Set<IBuildKeyMappingPolicy>(new BuildKeyMappingPolicy(new NamedTypeBuildKey(e.TypeTo, e.Name)), new NamedTypeBuildKey(e.TypeFrom, e.Name));
				}
			}
			if (e.LifetimeManager != null)
			{
				this.SetLifetimeManager(e.TypeTo ?? e.TypeFrom, e.Name, e.LifetimeManager);
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000052A0 File Offset: 0x000042A0
		private void OnRegisterInstance(object sender, RegisterInstanceEventArgs e)
		{
			base.Context.RegisterNamedType(e.RegisteredType, e.Name);
			this.SetLifetimeManager(e.RegisteredType, e.Name, e.LifetimeManager);
			NamedTypeBuildKey namedTypeBuildKey = new NamedTypeBuildKey(e.RegisteredType, e.Name);
			base.Context.Policies.Set<IBuildKeyMappingPolicy>(new BuildKeyMappingPolicy(namedTypeBuildKey), namedTypeBuildKey);
			e.LifetimeManager.SetValue(e.Instance);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00005324 File Offset: 0x00004324
		private void SetLifetimeManager(Type lifetimeType, string name, LifetimeManager lifetimeManager)
		{
			if (lifetimeManager.InUse)
			{
				throw new InvalidOperationException(Resources.LifetimeManagerInUse);
			}
			if (lifetimeType.IsGenericTypeDefinition)
			{
				LifetimeManagerFactory policy = new LifetimeManagerFactory(base.Context, lifetimeManager.GetType());
				base.Context.Policies.Set<ILifetimeFactoryPolicy>(policy, new NamedTypeBuildKey(lifetimeType, name));
				return;
			}
			lifetimeManager.InUse = true;
			base.Context.Policies.Set<ILifetimePolicy>(lifetimeManager, new NamedTypeBuildKey(lifetimeType, name));
			if (lifetimeManager is IDisposable)
			{
				base.Context.Lifetime.Add(lifetimeManager);
			}
		}

		// Token: 0x0200003A RID: 58
		private class ContainerLifetimeManager : LifetimeManager
		{
			// Token: 0x0600016E RID: 366 RVA: 0x000053C1 File Offset: 0x000043C1
			public override object GetValue()
			{
				return this.value;
			}

			// Token: 0x0600016F RID: 367 RVA: 0x000053C9 File Offset: 0x000043C9
			public override void SetValue(object newValue)
			{
				this.value = newValue;
			}

			// Token: 0x06000170 RID: 368 RVA: 0x000053D2 File Offset: 0x000043D2
			public override void RemoveValue()
			{
			}

			// Token: 0x0400004D RID: 77
			private object value;
		}
	}
}
