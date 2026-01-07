using System;

namespace SolrNet.Impl.QuerySerializers
{
	// Token: 0x020000D5 RID: 213
	public class LocalParamsSerializer : SingleTypeQuerySerializer<LocalParams.LocalParamsQuery>
	{
		// Token: 0x06000449 RID: 1097 RVA: 0x0000F86A File Offset: 0x0000DA6A
		public LocalParamsSerializer(ISolrQuerySerializer serializer)
		{
			this.serializer = serializer;
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x0000F87C File Offset: 0x0000DA7C
		public override string Serialize(LocalParams.LocalParamsQuery q)
		{
			return q.Local + this.serializer.Serialize(q.Query);
		}

		// Token: 0x0400019D RID: 413
		private readonly ISolrQuerySerializer serializer;
	}
}
