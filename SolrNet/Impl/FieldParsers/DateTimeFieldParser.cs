using System;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;

namespace SolrNet.Impl.FieldParsers
{
	// Token: 0x020000B2 RID: 178
	public class DateTimeFieldParser : ISolrFieldParser
	{
		// Token: 0x060003D1 RID: 977 RVA: 0x0000D5D8 File Offset: 0x0000B7D8
		public bool CanHandleSolrType(string solrType)
		{
			return solrType == "date";
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0000D5F8 File Offset: 0x0000B7F8
		public bool CanHandleType(Type t)
		{
			return t == typeof(DateTime);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0000D61C File Offset: 0x0000B81C
		public object Parse(XElement field, Type t)
		{
			return DateTimeFieldParser.ParseDate(field.Value);
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0000D640 File Offset: 0x0000B840
		public static DateTime ParseDate(string s)
		{
			string[] array = s.Split(new char[]
			{
				'-'
			});
			s = array[0].PadLeft(4, '0') + '-' + string.Join("-", array.Skip(1).ToArray<string>());
			DateTime dateTime;
			if (!DateTime.TryParseExact(s, "yyyy-MM-dd'T'HH:mm:ss.FFF'Z'", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
			{
				dateTime = DateTime.Parse(s, CultureInfo.InvariantCulture);
			}
			if (dateTime.Kind == DateTimeKind.Unspecified)
			{
				dateTime = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
			}
			return dateTime;
		}
	}
}
