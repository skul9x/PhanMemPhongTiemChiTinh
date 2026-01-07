using System;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x020000F7 RID: 247
	public class CommitOptions
	{
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x00012828 File Offset: 0x00010A28
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x0001283F File Offset: 0x00010A3F
		public bool? WaitSearcher { get; set; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x00012848 File Offset: 0x00010A48
		// (set) Token: 0x06000512 RID: 1298 RVA: 0x0001285F File Offset: 0x00010A5F
		public bool? WaitFlush { get; set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x00012868 File Offset: 0x00010A68
		// (set) Token: 0x06000514 RID: 1300 RVA: 0x0001287F File Offset: 0x00010A7F
		public int? MaxSegments { get; set; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x00012888 File Offset: 0x00010A88
		// (set) Token: 0x06000516 RID: 1302 RVA: 0x0001289F File Offset: 0x00010A9F
		public bool? ExpungeDeletes { get; set; }
	}
}
