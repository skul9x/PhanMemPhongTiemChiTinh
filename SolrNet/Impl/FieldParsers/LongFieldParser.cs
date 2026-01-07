using System;
using System.Globalization;
using System.Xml.Linq;

namespace SolrNet.Impl.FieldParsers
{
	// Token: 0x020000BB RID: 187
	public class LongFieldParser : ISolrFieldParser
	{
		// Token: 0x060003F9 RID: 1017 RVA: 0x0000DCD4 File Offset: 0x0000BED4
		public bool CanHandleSolrType(string solrType)
		{
			return solrType == "long";
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000DCF4 File Offset: 0x0000BEF4
		public bool CanHandleType(Type t)
		{
			return t == typeof(long);
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0000DD18 File Offset: 0x0000BF18
		public object Parse(XElement field, Type t)
		{
			return long.Parse(field.Value, CultureInfo.InvariantCulture.NumberFormat);
		}
	}
}
