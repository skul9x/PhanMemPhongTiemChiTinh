using System;
using System.Linq;

namespace SolrNet.Impl.QuerySerializers
{
	// Token: 0x020000DB RID: 219
	public class RangeQuerySerializer : ISolrQuerySerializer
	{
		// Token: 0x0600045A RID: 1114 RVA: 0x0000FC6D File Offset: 0x0000DE6D
		public RangeQuerySerializer(ISolrFieldSerializer fieldSerializer)
		{
			this.fieldSerializer = fieldSerializer;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0000FC80 File Offset: 0x0000DE80
		public bool CanHandleType(Type t)
		{
			return typeof(ISolrQueryByRange).IsAssignableFrom(t);
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0000FCA4 File Offset: 0x0000DEA4
		public static string BuildRange(string fieldName, string from, string to, bool inclusive)
		{
			return RangeQuerySerializer.BuildRange(fieldName, from, to, inclusive, inclusive);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0000FCC0 File Offset: 0x0000DEC0
		public static string BuildRange(string fieldName, string from, string to, bool inclusiveFrom, bool inclusiveTo)
		{
			return "$field:$ii$from TO $to$if".Replace("$field", QueryByFieldSerializer.EscapeSpaces(fieldName)).Replace("$ii", inclusiveFrom ? "[" : "{").Replace("$if", inclusiveTo ? "]" : "}").Replace("$from", from).Replace("$to", to);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0000FD34 File Offset: 0x0000DF34
		public string SerializeValue(object o)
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

		// Token: 0x0600045F RID: 1119 RVA: 0x0000FD70 File Offset: 0x0000DF70
		public string Serialize(object q)
		{
			ISolrQueryByRange solrQueryByRange = (ISolrQueryByRange)q;
			return RangeQuerySerializer.BuildRange(solrQueryByRange.FieldName, this.SerializeValue(solrQueryByRange.From), this.SerializeValue(solrQueryByRange.To), solrQueryByRange.InclusiveFrom, solrQueryByRange.InclusiveTo);
		}

		// Token: 0x040001A4 RID: 420
		private readonly ISolrFieldSerializer fieldSerializer;
	}
}
