using System;
using System.Collections.Generic;

namespace SolrNet
{
	// Token: 0x020000A3 RID: 163
	public class ExtractResponse
	{
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600038E RID: 910 RVA: 0x0000B990 File Offset: 0x00009B90
		// (set) Token: 0x0600038F RID: 911 RVA: 0x0000B9A7 File Offset: 0x00009BA7
		public ResponseHeader ResponseHeader { get; set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000390 RID: 912 RVA: 0x0000B9B0 File Offset: 0x00009BB0
		// (set) Token: 0x06000391 RID: 913 RVA: 0x0000B9C7 File Offset: 0x00009BC7
		public string Content { get; set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000392 RID: 914 RVA: 0x0000B9D0 File Offset: 0x00009BD0
		// (set) Token: 0x06000393 RID: 915 RVA: 0x0000B9E7 File Offset: 0x00009BE7
		public List<ExtractField> Metadata { get; set; }

		// Token: 0x06000394 RID: 916 RVA: 0x0000B9F0 File Offset: 0x00009BF0
		public ExtractResponse(ResponseHeader responseHeader)
		{
			this.ResponseHeader = responseHeader;
		}
	}
}
