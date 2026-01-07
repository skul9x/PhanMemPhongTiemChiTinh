using System;
using System.Collections.Generic;
using SolrNet.Commands.Cores;
using SolrNet.Impl;

namespace SolrNet
{
	// Token: 0x0200007D RID: 125
	public interface ISolrCoreAdmin
	{
		// Token: 0x060002BC RID: 700
		ResponseHeader Alias(string coreName, string otherName);

		// Token: 0x060002BD RID: 701
		ResponseHeader Create(string coreName, string instanceDir);

		// Token: 0x060002BE RID: 702
		ResponseHeader Create(string coreName, string instanceDir, string configFile, string schemaFile, string dataDir);

		// Token: 0x060002BF RID: 703
		ResponseHeader Reload(string coreName);

		// Token: 0x060002C0 RID: 704
		ResponseHeader Rename(string coreName, string otherName);

		// Token: 0x060002C1 RID: 705
		List<CoreResult> Status();

		// Token: 0x060002C2 RID: 706
		CoreResult Status(string coreName);

		// Token: 0x060002C3 RID: 707
		ResponseHeader Swap(string coreName, string otherName);

		// Token: 0x060002C4 RID: 708
		ResponseHeader Unload(string coreName);

		// Token: 0x060002C5 RID: 709
		[Obsolete("Use Unload(string coreName, UnloadCommand.Delete delete) instead")]
		ResponseHeader Unload(string coreName, bool deleteIndex);

		// Token: 0x060002C6 RID: 710
		ResponseHeader Unload(string coreName, UnloadCommand.Delete delete);

		// Token: 0x060002C7 RID: 711
		ResponseHeader Merge(string destinationCore, MergeCommand.SrcCore srcCore, params MergeCommand.SrcCore[] srcCores);

		// Token: 0x060002C8 RID: 712
		ResponseHeader Merge(string destinationCore, MergeCommand.IndexDir indexDir, params MergeCommand.IndexDir[] indexDirs);
	}
}
