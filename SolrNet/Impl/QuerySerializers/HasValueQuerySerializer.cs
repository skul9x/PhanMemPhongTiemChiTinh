using System;

namespace SolrNet.Impl.QuerySerializers
{
	// Token: 0x020000D4 RID: 212
	public class HasValueQuerySerializer : SingleTypeQuerySerializer<SolrHasValueQuery>
	{
		// Token: 0x06000447 RID: 1095 RVA: 0x0000F826 File Offset: 0x0000DA26
		public HasValueQuerySerializer(ISolrQuerySerializer serializer)
		{
			this.serializer = serializer;
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0000F838 File Offset: 0x0000DA38
		public override string Serialize(SolrHasValueQuery q)
		{
			return this.serializer.Serialize(new SolrQueryByRange<string>(q.Field, "*", "*"));
		}

		// Token: 0x0400019C RID: 412
		private readonly ISolrQuerySerializer serializer;
	}
}
