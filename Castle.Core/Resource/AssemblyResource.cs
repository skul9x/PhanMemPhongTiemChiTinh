using System;
using System.IO;
using System.Reflection;

namespace Castle.Core.Resource
{
	// Token: 0x02000054 RID: 84
	public class AssemblyResource : AbstractStreamResource
	{
		// Token: 0x06000226 RID: 550 RVA: 0x000044B4 File Offset: 0x000034B4
		public AssemblyResource(CustomUri resource)
		{
			this.stream = this.CreateResourceFromUri(resource, null);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x000044CA File Offset: 0x000034CA
		public AssemblyResource(CustomUri resource, string basePath)
		{
			this.stream = this.CreateResourceFromUri(resource, basePath);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x000044E0 File Offset: 0x000034E0
		public AssemblyResource(string resource)
		{
			this.stream = this.CreateResourceFromPath(resource, this.basePath);
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000229 RID: 553 RVA: 0x000044FB File Offset: 0x000034FB
		protected override Stream Stream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00004503 File Offset: 0x00003503
		public override IResource CreateRelative(string resourceName)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000450A File Offset: 0x0000350A
		public override string ToString()
		{
			return string.Format("AssemblyResource: [{0}] [{1}]", this.assemblyName, this.resourcePath);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00004522 File Offset: 0x00003522
		private Stream CreateResourceFromPath(string resource, string path)
		{
			if (!resource.StartsWith("assembly" + CustomUri.SchemeDelimiter))
			{
				resource = "assembly" + CustomUri.SchemeDelimiter + resource;
			}
			return this.CreateResourceFromUri(new CustomUri(resource), path);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000455C File Offset: 0x0000355C
		private Stream CreateResourceFromUri(CustomUri resourcex, string basePath)
		{
			if (resourcex == null)
			{
				throw new ArgumentNullException("resourcex");
			}
			this.assemblyName = resourcex.Host;
			this.resourcePath = this.ConvertToResourceName(this.assemblyName, resourcex.Path, basePath);
			Assembly assembly = this.ObtainAssembly(this.assemblyName);
			string[] manifestResourceNames = assembly.GetManifestResourceNames();
			string nameFound = this.GetNameFound(manifestResourceNames);
			if (nameFound == null)
			{
				this.resourcePath = resourcex.Path.Replace('/', '.').Substring(1);
				nameFound = this.GetNameFound(manifestResourceNames);
			}
			if (nameFound == null)
			{
				string message = string.Format("The assembly resource {0} could not be located", this.resourcePath);
				throw new ResourceException(message);
			}
			this.basePath = this.ConvertToPath(this.resourcePath);
			return assembly.GetManifestResourceStream(nameFound);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00004614 File Offset: 0x00003614
		private string GetNameFound(string[] names)
		{
			string result = null;
			foreach (string text in names)
			{
				if (string.Compare(this.resourcePath, text, true) == 0)
				{
					result = text;
					break;
				}
			}
			return result;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000464B File Offset: 0x0000364B
		private string ConvertToResourceName(string assemblyName, string resource, string basePath)
		{
			return string.Format("{0}{1}", assemblyName, resource.Replace('/', '.'));
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00004664 File Offset: 0x00003664
		private string ConvertToPath(string resource)
		{
			string text = resource.Replace('.', '/');
			if (text[0] != '/')
			{
				text = string.Format("/{0}", text);
			}
			return text;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00004694 File Offset: 0x00003694
		private Assembly ObtainAssembly(string assemblyName)
		{
			Assembly result;
			try
			{
				result = Assembly.Load(assemblyName);
			}
			catch (Exception innerException)
			{
				string message = string.Format("The assembly {0} could not be loaded", assemblyName);
				throw new ResourceException(message, innerException);
			}
			return result;
		}

		// Token: 0x04000074 RID: 116
		private readonly Stream stream;

		// Token: 0x04000075 RID: 117
		private string assemblyName;

		// Token: 0x04000076 RID: 118
		private string resourcePath;

		// Token: 0x04000077 RID: 119
		private string basePath;
	}
}
