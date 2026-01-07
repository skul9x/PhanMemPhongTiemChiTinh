using System;

namespace SolrNet.Impl
{
	// Token: 0x02000045 RID: 69
	public class ReplicationStatusResponse
	{
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00003F6C File Offset: 0x0000216C
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00003F83 File Offset: 0x00002183
		public ResponseHeader responseHeader { get; private set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00003F8C File Offset: 0x0000218C
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00003FA3 File Offset: 0x000021A3
		public string status { get; private set; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00003FAC File Offset: 0x000021AC
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00003FC3 File Offset: 0x000021C3
		public string message { get; private set; }

		// Token: 0x0600012C RID: 300 RVA: 0x00003FCC File Offset: 0x000021CC
		public ReplicationStatusResponse(ResponseHeader ResponseHeader, string Status, string Message)
		{
			this.responseHeader = ResponseHeader;
			this.status = Status;
			this.message = Message;
		}
	}
}
