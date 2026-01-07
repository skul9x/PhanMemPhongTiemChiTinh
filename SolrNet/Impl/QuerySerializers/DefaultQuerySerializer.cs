using System;

namespace SolrNet.Impl.QuerySerializers
{
	// Token: 0x020000D3 RID: 211
	public class DefaultQuerySerializer : ISolrQuerySerializer
	{
		// Token: 0x06000444 RID: 1092 RVA: 0x0000F748 File Offset: 0x0000D948
		public DefaultQuerySerializer(ISolrFieldSerializer fieldSerializer)
		{
			this.serializer = new AggregateQuerySerializer(new ISolrQuerySerializer[]
			{
				new QueryByFieldSerializer(),
				new QueryByFieldRegexSerializer(),
				new LocalParamsSerializer(this),
				new BoostQuerySerializer(this),
				new HasValueQuerySerializer(this),
				new NotQuerySerializer(this),
				new RequiredQuerySerializer(this),
				new QueryInListSerializer(this),
				new NullableDateTimeRangeQuerySerializer(fieldSerializer),
				new DateTimeRangeQuerySerializer(fieldSerializer),
				new RangeQuerySerializer(fieldSerializer),
				new MultipleCriteriaQuerySerializer(this),
				new SelfSerializingQuerySerializer()
			});
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x0000F7E8 File Offset: 0x0000D9E8
		public bool CanHandleType(Type t)
		{
			return this.serializer.CanHandleType(t);
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x0000F808 File Offset: 0x0000DA08
		public string Serialize(object q)
		{
			return this.serializer.Serialize(q);
		}

		// Token: 0x0400019B RID: 411
		private readonly AggregateQuerySerializer serializer;
	}
}
