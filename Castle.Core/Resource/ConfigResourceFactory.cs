using System;

namespace Castle.Core.Resource
{
	// Token: 0x02000058 RID: 88
	public class ConfigResourceFactory : IResourceFactory
	{
		// Token: 0x06000242 RID: 578 RVA: 0x000047A9 File Offset: 0x000037A9
		public bool Accept(CustomUri uri)
		{
			return "config".Equals(uri.Scheme);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x000047BB File Offset: 0x000037BB
		public IResource Create(CustomUri uri)
		{
			return new ConfigResource(uri);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x000047C3 File Offset: 0x000037C3
		public IResource Create(CustomUri uri, string basePath)
		{
			return this.Create(uri);
		}
	}
}
