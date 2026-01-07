using System;

namespace SolrNet.Impl
{
	// Token: 0x020000E8 RID: 232
	[Serializable]
	public class SolrCacheEntity
	{
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x000118B8 File Offset: 0x0000FAB8
		// (set) Token: 0x060004A0 RID: 1184 RVA: 0x000118CF File Offset: 0x0000FACF
		public string Url { get; private set; }

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x000118D8 File Offset: 0x0000FAD8
		// (set) Token: 0x060004A2 RID: 1186 RVA: 0x000118EF File Offset: 0x0000FAEF
		public string ETag { get; private set; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x000118F8 File Offset: 0x0000FAF8
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x0001190F File Offset: 0x0000FB0F
		public string Data { get; private set; }

		// Token: 0x060004A5 RID: 1189 RVA: 0x00011918 File Offset: 0x0000FB18
		public SolrCacheEntity(string url, string eTag, string data)
		{
			this.Url = url;
			this.ETag = eTag;
			this.Data = data;
		}
	}
}
