using System;
using System.IO;
using System.Text;

namespace Castle.Core.Resource
{
	// Token: 0x02000050 RID: 80
	public interface IResource : IDisposable
	{
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001FF RID: 511
		string FileBasePath { get; }

		// Token: 0x06000200 RID: 512
		TextReader GetStreamReader();

		// Token: 0x06000201 RID: 513
		TextReader GetStreamReader(Encoding encoding);

		// Token: 0x06000202 RID: 514
		IResource CreateRelative(string relativePath);
	}
}
