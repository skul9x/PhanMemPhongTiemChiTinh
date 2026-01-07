using System;
using System.IO;

namespace Castle.Core.Resource
{
	// Token: 0x0200005A RID: 90
	public class FileResource : AbstractStreamResource
	{
		// Token: 0x06000250 RID: 592 RVA: 0x000049D8 File Offset: 0x000039D8
		public FileResource(CustomUri resource)
		{
			this.stream = this.CreateStreamFromUri(resource, AbstractResource.DefaultBasePath);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x000049F2 File Offset: 0x000039F2
		public FileResource(CustomUri resource, string basePath)
		{
			this.stream = this.CreateStreamFromUri(resource, basePath);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00004A08 File Offset: 0x00003A08
		public FileResource(string resourceName)
		{
			this.stream = this.CreateStreamFromPath(resourceName, AbstractResource.DefaultBasePath);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00004A22 File Offset: 0x00003A22
		public FileResource(string resourceName, string basePath)
		{
			this.stream = this.CreateStreamFromPath(resourceName, basePath);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00004A38 File Offset: 0x00003A38
		public override string ToString()
		{
			return string.Format("FileResource: [{0}] [{1}]", this.filePath, this.basePath);
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000255 RID: 597 RVA: 0x00004A50 File Offset: 0x00003A50
		public override string FileBasePath
		{
			get
			{
				return this.basePath;
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00004A58 File Offset: 0x00003A58
		public override IResource CreateRelative(string resourceName)
		{
			return new FileResource(resourceName, this.basePath);
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000257 RID: 599 RVA: 0x00004A66 File Offset: 0x00003A66
		protected override Stream Stream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00004A70 File Offset: 0x00003A70
		private Stream CreateStreamFromUri(CustomUri resource, string basePath)
		{
			if (resource == null)
			{
				throw new ArgumentNullException("resource");
			}
			if (basePath == null)
			{
				throw new ArgumentNullException("basePath");
			}
			if (!resource.IsFile)
			{
				throw new ArgumentException("The specified resource is not a file", "resource");
			}
			return this.CreateStreamFromPath(resource.Path, basePath);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00004AC0 File Offset: 0x00003AC0
		private Stream CreateStreamFromPath(string filePath, string basePath)
		{
			if (filePath == null)
			{
				throw new ArgumentNullException("filePath");
			}
			if (basePath == null)
			{
				throw new ArgumentNullException("basePath");
			}
			if (!Path.IsPathRooted(filePath) || !File.Exists(filePath))
			{
				filePath = Path.Combine(basePath, filePath);
			}
			this.CheckFileExists(filePath);
			this.filePath = Path.GetFileName(filePath);
			this.basePath = Path.GetDirectoryName(filePath);
			return File.OpenRead(filePath);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00004B28 File Offset: 0x00003B28
		private void CheckFileExists(string path)
		{
			if (!File.Exists(path))
			{
				string message = string.Format("File {0} could not be found", new FileInfo(path).FullName);
				throw new ResourceException(message);
			}
		}

		// Token: 0x04000083 RID: 131
		private readonly Stream stream;

		// Token: 0x04000084 RID: 132
		private string filePath;

		// Token: 0x04000085 RID: 133
		private string basePath;
	}
}
