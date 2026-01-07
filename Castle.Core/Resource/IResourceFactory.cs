using System;

namespace Castle.Core.Resource
{
	// Token: 0x02000055 RID: 85
	public interface IResourceFactory
	{
		// Token: 0x06000232 RID: 562
		bool Accept(CustomUri uri);

		// Token: 0x06000233 RID: 563
		IResource Create(CustomUri uri);

		// Token: 0x06000234 RID: 564
		IResource Create(CustomUri uri, string basePath);
	}
}
