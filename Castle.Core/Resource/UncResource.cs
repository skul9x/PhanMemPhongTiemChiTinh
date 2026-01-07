using System;
using System.IO;

namespace Castle.Core.Resource
{
	// Token: 0x0200005E RID: 94
	public class UncResource : AbstractStreamResource
	{
		// Token: 0x06000267 RID: 615 RVA: 0x00004BDA File Offset: 0x00003BDA
		public UncResource(CustomUri resource)
		{
			this.stream = this.CreateStreamFromUri(resource, AbstractResource.DefaultBasePath);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00004BF4 File Offset: 0x00003BF4
		public UncResource(CustomUri resource, string basePath)
		{
			this.stream = this.CreateStreamFromUri(resource, basePath);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00004C0A File Offset: 0x00003C0A
		public UncResource(string resourceName) : this(new CustomUri(resourceName))
		{
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00004C18 File Offset: 0x00003C18
		public UncResource(string resourceName, string basePath) : this(new CustomUri(resourceName), basePath)
		{
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00004C27 File Offset: 0x00003C27
		public override string FileBasePath
		{
			get
			{
				return this.basePath;
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00004C2F File Offset: 0x00003C2F
		public override IResource CreateRelative(string resourceName)
		{
			return new UncResource(Path.Combine(this.basePath, resourceName));
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00004C42 File Offset: 0x00003C42
		public override string ToString()
		{
			return string.Format("UncResource: [{0}] [{1}]", this.filePath, this.basePath);
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00004C5A File Offset: 0x00003C5A
		protected override Stream Stream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00004C64 File Offset: 0x00003C64
		private Stream CreateStreamFromUri(CustomUri resource, string basePath)
		{
			if (resource == null)
			{
				throw new ArgumentNullException("resource");
			}
			if (!resource.IsUnc)
			{
				throw new ArgumentException("Resource must be an Unc", "resource");
			}
			if (!resource.IsFile)
			{
				throw new ArgumentException("The specified resource is not a file", "resource");
			}
			string text = resource.Path;
			if (!File.Exists(text) && basePath != null)
			{
				text = Path.Combine(basePath, text);
			}
			this.filePath = Path.GetFileName(text);
			this.basePath = Path.GetDirectoryName(text);
			this.CheckFileExists(text);
			return File.OpenRead(text);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00004CF0 File Offset: 0x00003CF0
		private void CheckFileExists(string path)
		{
			if (!File.Exists(path))
			{
				string message = string.Format("File {0} could not be found", path);
				throw new ResourceException(message);
			}
		}

		// Token: 0x04000087 RID: 135
		private readonly Stream stream;

		// Token: 0x04000088 RID: 136
		private string basePath;

		// Token: 0x04000089 RID: 137
		private string filePath;
	}
}
