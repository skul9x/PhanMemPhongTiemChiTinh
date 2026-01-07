using System;

namespace Castle.Core.Resource
{
	// Token: 0x02000056 RID: 86
	public class AssemblyResourceFactory : IResourceFactory
	{
		// Token: 0x06000236 RID: 566 RVA: 0x000046D8 File Offset: 0x000036D8
		public bool Accept(CustomUri uri)
		{
			return "assembly".Equals(uri.Scheme);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x000046EA File Offset: 0x000036EA
		public IResource Create(CustomUri uri)
		{
			return this.Create(uri, null);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x000046F4 File Offset: 0x000036F4
		public IResource Create(CustomUri uri, string basePath)
		{
			if (basePath != null)
			{
				return new AssemblyResource(uri, basePath);
			}
			return new AssemblyResource(uri);
		}
	}
}
