using System;
using System.Linq;

namespace SolrNet.Commands.Cores
{
	// Token: 0x0200001B RID: 27
	public class MergeCommand : CoreCommand
	{
		// Token: 0x06000046 RID: 70 RVA: 0x000029F8 File Offset: 0x00000BF8
		public MergeCommand(string destinationCore, MergeCommand.IndexDir indexDir, params MergeCommand.IndexDir[] indexDirs)
		{
			base.AddParameter("core", destinationCore);
			base.AddParameter("action", "mergeindexes");
			foreach (MergeCommand.IndexDir indexDir2 in new MergeCommand.IndexDir[]
			{
				indexDir
			}.Concat(indexDirs))
			{
				base.AddParameter("indexDir", indexDir2.Dir);
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002A90 File Offset: 0x00000C90
		public MergeCommand(string destinationCore, MergeCommand.SrcCore srcCore, params MergeCommand.SrcCore[] srcCores)
		{
			base.AddParameter("core", destinationCore);
			base.AddParameter("action", "mergeindexes");
			foreach (MergeCommand.SrcCore srcCore2 in new MergeCommand.SrcCore[]
			{
				srcCore
			}.Concat(srcCores))
			{
				base.AddParameter("srcCore", srcCore2.CoreName);
			}
		}

		// Token: 0x0200001C RID: 28
		public sealed class IndexDir
		{
			// Token: 0x06000048 RID: 72 RVA: 0x00002B28 File Offset: 0x00000D28
			public IndexDir(string dir)
			{
				this.Dir = dir;
			}

			// Token: 0x04000015 RID: 21
			public readonly string Dir;
		}

		// Token: 0x0200001D RID: 29
		public sealed class SrcCore
		{
			// Token: 0x06000049 RID: 73 RVA: 0x00002B3A File Offset: 0x00000D3A
			public SrcCore(string coreName)
			{
				this.CoreName = coreName;
			}

			// Token: 0x04000016 RID: 22
			public readonly string CoreName;
		}
	}
}
