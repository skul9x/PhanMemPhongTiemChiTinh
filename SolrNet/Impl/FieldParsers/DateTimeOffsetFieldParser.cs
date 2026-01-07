using System;
using System.Xml.Linq;

namespace SolrNet.Impl.FieldParsers
{
	// Token: 0x02000051 RID: 81
	public class DateTimeOffsetFieldParser : ISolrFieldParser
	{
		// Token: 0x06000170 RID: 368 RVA: 0x00004F90 File Offset: 0x00003190
		public bool CanHandleSolrType(string solrType)
		{
			return solrType == "date";
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00004FB0 File Offset: 0x000031B0
		public bool CanHandleType(Type t)
		{
			return t == typeof(DateTimeOffset);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00004FD4 File Offset: 0x000031D4
		public object Parse(XElement field, Type t)
		{
			return DateTimeOffsetFieldParser.Parse(field.Value);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00004FF8 File Offset: 0x000031F8
		public static DateTimeOffset Parse(string s)
		{
			DateTime dateTime = DateTimeFieldParser.ParseDate(s);
			return new DateTimeOffset(dateTime, TimeSpan.Zero);
		}
	}
}
