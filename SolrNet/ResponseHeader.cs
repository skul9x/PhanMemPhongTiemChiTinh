using System;
using System.Collections.Generic;

namespace SolrNet
{
	// Token: 0x02000112 RID: 274
	public class ResponseHeader
	{
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00014A70 File Offset: 0x00012C70
		// (set) Token: 0x060005B6 RID: 1462 RVA: 0x00014A87 File Offset: 0x00012C87
		public int Status { get; set; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x00014A90 File Offset: 0x00012C90
		// (set) Token: 0x060005B8 RID: 1464 RVA: 0x00014AA7 File Offset: 0x00012CA7
		public int QTime { get; set; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00014AB0 File Offset: 0x00012CB0
		// (set) Token: 0x060005BA RID: 1466 RVA: 0x00014AC7 File Offset: 0x00012CC7
		public IDictionary<string, string> Params { get; set; }
	}
}
