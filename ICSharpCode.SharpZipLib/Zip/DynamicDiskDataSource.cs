using System;
using System.IO;

namespace ICSharpCode.SharpZipLib.Zip
{
	// Token: 0x02000070 RID: 112
	public class DynamicDiskDataSource : IDynamicDataSource
	{
		// Token: 0x0600044A RID: 1098 RVA: 0x000157A4 File Offset: 0x000147A4
		public Stream GetSource(ZipEntry entry, string name)
		{
			Stream result = null;
			if (name != null)
			{
				result = File.OpenRead(name);
			}
			return result;
		}
	}
}
