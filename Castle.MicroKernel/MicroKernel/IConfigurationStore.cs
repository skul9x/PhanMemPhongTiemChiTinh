using System;
using Castle.Core.Configuration;
using Castle.Core.Resource;

namespace Castle.MicroKernel
{
	// Token: 0x02000066 RID: 102
	public interface IConfigurationStore : ISubSystem
	{
		// Token: 0x060001D7 RID: 471
		void AddFacilityConfiguration(string key, IConfiguration config);

		// Token: 0x060001D8 RID: 472
		void AddComponentConfiguration(string key, IConfiguration config);

		// Token: 0x060001D9 RID: 473
		void AddBootstrapComponentConfiguration(string key, IConfiguration config);

		// Token: 0x060001DA RID: 474
		void AddChildContainerConfiguration(string name, IConfiguration config);

		// Token: 0x060001DB RID: 475
		IConfiguration GetChildContainerConfiguration(string key);

		// Token: 0x060001DC RID: 476
		IConfiguration GetFacilityConfiguration(string key);

		// Token: 0x060001DD RID: 477
		IConfiguration GetComponentConfiguration(string key);

		// Token: 0x060001DE RID: 478
		IConfiguration GetBootstrapComponentConfiguration(string key);

		// Token: 0x060001DF RID: 479
		IConfiguration[] GetFacilities();

		// Token: 0x060001E0 RID: 480
		IConfiguration[] GetComponents();

		// Token: 0x060001E1 RID: 481
		IConfiguration[] GetBootstrapComponents();

		// Token: 0x060001E2 RID: 482
		IConfiguration[] GetConfigurationForChildContainers();

		// Token: 0x060001E3 RID: 483
		IResource GetResource(string resourceUri, IResource resource);
	}
}
