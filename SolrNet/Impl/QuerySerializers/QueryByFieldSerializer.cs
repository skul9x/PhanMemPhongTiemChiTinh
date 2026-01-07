using System;
using System.Text.RegularExpressions;

namespace SolrNet.Impl.QuerySerializers
{
	// Token: 0x020000D9 RID: 217
	public class QueryByFieldSerializer : SingleTypeQuerySerializer<SolrQueryByField>
	{
		// Token: 0x06000452 RID: 1106 RVA: 0x0000FA80 File Offset: 0x0000DC80
		public override string Serialize(SolrQueryByField q)
		{
			string result;
			if (q.FieldName == null || q.FieldValue == null)
			{
				result = null;
			}
			else
			{
				result = (q.Quoted ? string.Format("{0}:({1})", QueryByFieldSerializer.EscapeSpaces(q.FieldName), QueryByFieldSerializer.Quote(q.FieldValue)) : string.Format("{0}:({1})", q.FieldName, q.FieldValue));
			}
			return result;
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0000FAF4 File Offset: 0x0000DCF4
		public static string EscapeSpaces(string value)
		{
			return value.Replace(" ", "\\ ");
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x0000FB18 File Offset: 0x0000DD18
		public static string Quote(string value)
		{
			string text = QueryByFieldSerializer.SpecialCharactersRx.Replace(value, "\\$1");
			if (text.IndexOf(' ') != -1 || text == "")
			{
				text = string.Format("\"{0}\"", text);
			}
			return text;
		}

		// Token: 0x040001A1 RID: 417
		public static readonly Regex SpecialCharactersRx = new Regex("(\\+|\\-|\\&\\&|\\|\\||\\!|\\{|\\}|\\[|\\]|\\^|\\(|\\)|\\\"|\\~|\\:|\\;|\\\\|\\?|\\*|\\/)", RegexOptions.Compiled);
	}
}
