using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.CompilerServices;
using Castle.Core.Configuration;
using Castle.Core.Resource;
using Castle.MicroKernel.SubSystems.Resource;

namespace Castle.MicroKernel.SubSystems.Configuration
{
	// Token: 0x02000067 RID: 103
	[Serializable]
	public class DefaultConfigurationStore : AbstractSubSystem, IConfigurationStore, ISubSystem
	{
		// Token: 0x060001E5 RID: 485 RVA: 0x00007BF3 File Offset: 0x00006BF3
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void AddFacilityConfiguration(string key, IConfiguration config)
		{
			this.facilitiesList.Add(config);
			this.facilities[key] = config;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00007C0F File Offset: 0x00006C0F
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void AddComponentConfiguration(string key, IConfiguration config)
		{
			this.componentsList.Add(config);
			this.components[key] = config;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00007C2B File Offset: 0x00006C2B
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void AddBootstrapComponentConfiguration(string key, IConfiguration config)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00007C32 File Offset: 0x00006C32
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void AddChildContainerConfiguration(string key, IConfiguration config)
		{
			this.childContainersList.Add(config);
			this.childContainers[key] = config;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00007C4E File Offset: 0x00006C4E
		[MethodImpl(MethodImplOptions.Synchronized)]
		public IConfiguration GetFacilityConfiguration(string key)
		{
			return this.facilities[key] as IConfiguration;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00007C61 File Offset: 0x00006C61
		[MethodImpl(MethodImplOptions.Synchronized)]
		public IConfiguration GetChildContainerConfiguration(string key)
		{
			return this.childContainers[key] as IConfiguration;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00007C74 File Offset: 0x00006C74
		[MethodImpl(MethodImplOptions.Synchronized)]
		public IConfiguration GetComponentConfiguration(string key)
		{
			return this.components[key] as IConfiguration;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00007C87 File Offset: 0x00006C87
		[MethodImpl(MethodImplOptions.Synchronized)]
		public IConfiguration GetBootstrapComponentConfiguration(string key)
		{
			return this.bootstrapcomponents[key] as IConfiguration;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00007C9A File Offset: 0x00006C9A
		[MethodImpl(MethodImplOptions.Synchronized)]
		public IConfiguration[] GetFacilities()
		{
			return (IConfiguration[])this.facilitiesList.ToArray(typeof(IConfiguration));
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00007CB6 File Offset: 0x00006CB6
		[MethodImpl(MethodImplOptions.Synchronized)]
		public IConfiguration[] GetBootstrapComponents()
		{
			return (IConfiguration[])this.bootstrapComponentsList.ToArray(typeof(IConfiguration));
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00007CD2 File Offset: 0x00006CD2
		[MethodImpl(MethodImplOptions.Synchronized)]
		public IConfiguration[] GetConfigurationForChildContainers()
		{
			return (IConfiguration[])this.childContainersList.ToArray(typeof(IConfiguration));
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00007CEE File Offset: 0x00006CEE
		[MethodImpl(MethodImplOptions.Synchronized)]
		public IConfiguration[] GetComponents()
		{
			return (IConfiguration[])this.componentsList.ToArray(typeof(IConfiguration));
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00007D0C File Offset: 0x00006D0C
		public IResource GetResource(string resourceUri, IResource resource)
		{
			if (resourceUri.IndexOf(Uri.SchemeDelimiter) == -1)
			{
				return resource.CreateRelative(resourceUri);
			}
			IResourceSubSystem resourceSubSystem = (IResourceSubSystem)base.Kernel.GetSubSystem(SubSystemConstants.ResourceKey);
			return resourceSubSystem.CreateResource(resourceUri, resource.FileBasePath);
		}

		// Token: 0x04000075 RID: 117
		private readonly IDictionary childContainers = new HybridDictionary();

		// Token: 0x04000076 RID: 118
		private readonly IDictionary facilities = new HybridDictionary();

		// Token: 0x04000077 RID: 119
		private readonly IDictionary components = new HybridDictionary();

		// Token: 0x04000078 RID: 120
		private readonly IDictionary bootstrapcomponents = new HybridDictionary();

		// Token: 0x04000079 RID: 121
		private readonly ArrayList childContainersList = new ArrayList();

		// Token: 0x0400007A RID: 122
		private readonly ArrayList facilitiesList = new ArrayList();

		// Token: 0x0400007B RID: 123
		private readonly ArrayList componentsList = new ArrayList();

		// Token: 0x0400007C RID: 124
		private readonly ArrayList bootstrapComponentsList = new ArrayList();
	}
}
