using System;

namespace SolrNet.Impl.QuerySerializers
{
	// Token: 0x020000D7 RID: 215
	public class NotQuerySerializer : SingleTypeQuerySerializer<SolrNotQuery>
	{
		// Token: 0x0600044D RID: 1101 RVA: 0x0000F9A4 File Offset: 0x0000DBA4
		public NotQuerySerializer(ISolrQuerySerializer serializer)
		{
			this.serializer = serializer;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0000F9B8 File Offset: 0x0000DBB8
		public override string Serialize(SolrNotQuery q)
		{
			return "-" + this.serializer.Serialize(q.Query);
		}

		// Token: 0x0400019F RID: 415
		private readonly ISolrQuerySerializer serializer;
	}
}
