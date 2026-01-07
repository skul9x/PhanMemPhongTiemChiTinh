using System;

namespace SolrNet.Impl
{
	// Token: 0x02000041 RID: 65
	public class ReplicationDetailsResponse
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00003DBC File Offset: 0x00001FBC
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00003DD3 File Offset: 0x00001FD3
		public ResponseHeader responseHeader { get; private set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00003DDC File Offset: 0x00001FDC
		// (set) Token: 0x06000111 RID: 273 RVA: 0x00003DF3 File Offset: 0x00001FF3
		public string indexSize { get; private set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000112 RID: 274 RVA: 0x00003DFC File Offset: 0x00001FFC
		// (set) Token: 0x06000113 RID: 275 RVA: 0x00003E13 File Offset: 0x00002013
		public string indexPath { get; private set; }

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00003E1C File Offset: 0x0000201C
		// (set) Token: 0x06000115 RID: 277 RVA: 0x00003E33 File Offset: 0x00002033
		public string isMaster { get; private set; }

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00003E3C File Offset: 0x0000203C
		// (set) Token: 0x06000117 RID: 279 RVA: 0x00003E53 File Offset: 0x00002053
		public string isSlave { get; private set; }

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00003E5C File Offset: 0x0000205C
		// (set) Token: 0x06000119 RID: 281 RVA: 0x00003E73 File Offset: 0x00002073
		public long indexVersion { get; private set; }

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00003E7C File Offset: 0x0000207C
		// (set) Token: 0x0600011B RID: 283 RVA: 0x00003E93 File Offset: 0x00002093
		public long generation { get; private set; }

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00003E9C File Offset: 0x0000209C
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00003EB3 File Offset: 0x000020B3
		public string isReplicating { get; private set; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00003EBC File Offset: 0x000020BC
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00003ED3 File Offset: 0x000020D3
		public string totalPercent { get; private set; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00003EDC File Offset: 0x000020DC
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00003EF3 File Offset: 0x000020F3
		public string timeRemaining { get; private set; }

		// Token: 0x06000122 RID: 290 RVA: 0x00003EFC File Offset: 0x000020FC
		public ReplicationDetailsResponse(ResponseHeader ResponseHeader, string IndexSize, string IndexPath, string IsMaster, string IsSlave, long IndexVersion, long Generation, string IsReplicating, string TotalPercent, string TimeRemaining)
		{
			this.responseHeader = ResponseHeader;
			this.indexSize = IndexSize;
			this.indexPath = IndexPath;
			this.isMaster = IsMaster;
			this.isSlave = IsSlave;
			this.indexVersion = IndexVersion;
			this.generation = Generation;
			this.isReplicating = IsReplicating;
			this.totalPercent = TotalPercent;
			this.timeRemaining = TimeRemaining;
		}
	}
}
