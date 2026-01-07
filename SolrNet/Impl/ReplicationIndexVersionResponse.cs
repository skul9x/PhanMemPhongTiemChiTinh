using System;

namespace SolrNet.Impl
{
	// Token: 0x02000046 RID: 70
	public class ReplicationIndexVersionResponse
	{
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00003FF0 File Offset: 0x000021F0
		// (set) Token: 0x0600012E RID: 302 RVA: 0x00004007 File Offset: 0x00002207
		public ResponseHeader responseHeader { get; private set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00004010 File Offset: 0x00002210
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00004027 File Offset: 0x00002227
		public long indexversion { get; private set; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00004030 File Offset: 0x00002230
		// (set) Token: 0x06000132 RID: 306 RVA: 0x00004047 File Offset: 0x00002247
		public long generation { get; private set; }

		// Token: 0x06000133 RID: 307 RVA: 0x00004050 File Offset: 0x00002250
		public ReplicationIndexVersionResponse(ResponseHeader ResponseHeader, long IndexVersion, long Generation)
		{
			this.responseHeader = ResponseHeader;
			this.indexversion = IndexVersion;
			this.generation = Generation;
		}
	}
}
