using System;

namespace SolrNet.Impl
{
	// Token: 0x020000CD RID: 205
	public interface ISolrQueryByRange
	{
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600042E RID: 1070
		string FieldName { get; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600042F RID: 1071
		object From { get; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000430 RID: 1072
		object To { get; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000431 RID: 1073
		bool Inclusive { get; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000432 RID: 1074
		bool InclusiveFrom { get; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000433 RID: 1075
		bool InclusiveTo { get; }
	}
}
