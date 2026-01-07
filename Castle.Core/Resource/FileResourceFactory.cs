using System;

namespace Castle.Core.Resource
{
	// Token: 0x0200005B RID: 91
	public class FileResourceFactory : IResourceFactory
	{
		// Token: 0x0600025C RID: 604 RVA: 0x00004B62 File Offset: 0x00003B62
		public bool Accept(CustomUri uri)
		{
			return "file".Equals(uri.Scheme);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00004B74 File Offset: 0x00003B74
		public IResource Create(CustomUri uri)
		{
			return this.Create(uri, null);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00004B7E File Offset: 0x00003B7E
		public IResource Create(CustomUri uri, string basePath)
		{
			if (basePath != null)
			{
				return new FileResource(uri, basePath);
			}
			return new FileResource(uri);
		}
	}
}
