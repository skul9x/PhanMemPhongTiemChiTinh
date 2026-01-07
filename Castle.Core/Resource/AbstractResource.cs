using System;
using System.IO;
using System.Text;

namespace Castle.Core.Resource
{
	// Token: 0x02000051 RID: 81
	public abstract class AbstractResource : IResource, IDisposable
	{
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000203 RID: 515 RVA: 0x000042EC File Offset: 0x000032EC
		public virtual string FileBasePath
		{
			get
			{
				return AbstractResource.DefaultBasePath;
			}
		}

		// Token: 0x06000204 RID: 516
		public abstract TextReader GetStreamReader();

		// Token: 0x06000205 RID: 517
		public abstract TextReader GetStreamReader(Encoding encoding);

		// Token: 0x06000206 RID: 518
		public abstract IResource CreateRelative(string relativePath);

		// Token: 0x06000207 RID: 519
		public abstract void Dispose();

		// Token: 0x04000072 RID: 114
		protected static readonly string DefaultBasePath = AppDomain.CurrentDomain.BaseDirectory;
	}
}
