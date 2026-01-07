using System;
using Castle.Core.Resource;

namespace Castle.MicroKernel.SubSystems.Resource
{
	// Token: 0x02000086 RID: 134
	public interface IResourceSubSystem : ISubSystem
	{
		// Token: 0x060002BE RID: 702
		IResource CreateResource(CustomUri uri);

		// Token: 0x060002BF RID: 703
		IResource CreateResource(CustomUri uri, string basePath);

		// Token: 0x060002C0 RID: 704
		IResource CreateResource(string resource);

		// Token: 0x060002C1 RID: 705
		IResource CreateResource(string resource, string basePath);

		// Token: 0x060002C2 RID: 706
		void RegisterResourceFactory(IResourceFactory resourceFactory);
	}
}
