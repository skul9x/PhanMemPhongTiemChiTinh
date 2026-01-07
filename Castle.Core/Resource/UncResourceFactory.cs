using System;

namespace Castle.Core.Resource
{
	// Token: 0x0200005F RID: 95
	public class UncResourceFactory : IResourceFactory
	{
		// Token: 0x06000272 RID: 626 RVA: 0x00004D20 File Offset: 0x00003D20
		public bool Accept(CustomUri uri)
		{
			return uri.IsUnc;
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00004D28 File Offset: 0x00003D28
		public IResource Create(CustomUri uri)
		{
			return new UncResource(uri);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00004D30 File Offset: 0x00003D30
		public IResource Create(CustomUri uri, string basePath)
		{
			return new UncResource(uri, basePath);
		}
	}
}
