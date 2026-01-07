using System;
using System.Linq;

namespace SolrNet.Impl.QuerySerializers
{
	// Token: 0x020000D8 RID: 216
	public class NullableDateTimeRangeQuerySerializer : SingleTypeQuerySerializer<SolrQueryByRange<DateTime?>>
	{
		// Token: 0x0600044F RID: 1103 RVA: 0x0000F9E5 File Offset: 0x0000DBE5
		public NullableDateTimeRangeQuerySerializer(ISolrFieldSerializer fieldSerializer)
		{
			this.fieldSerializer = fieldSerializer;
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0000F9F8 File Offset: 0x0000DBF8
		public string SerializeSingle(object o)
		{
			string result;
			if (o == null)
			{
				result = "*";
			}
			else
			{
				result = this.fieldSerializer.Serialize(o).First<PropertyNode>().FieldValue;
			}
			return result;
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0000FA34 File Offset: 0x0000DC34
		public override string Serialize(SolrQueryByRange<DateTime?> q)
		{
			return RangeQuerySerializer.BuildRange(q.FieldName, this.SerializeSingle(q.From), this.SerializeSingle(q.To), q.InclusiveFrom, q.InclusiveTo);
		}

		// Token: 0x040001A0 RID: 416
		private readonly ISolrFieldSerializer fieldSerializer;
	}
}
