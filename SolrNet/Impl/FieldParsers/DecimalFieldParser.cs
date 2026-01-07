using System;
using System.Globalization;
using System.Xml.Linq;

namespace SolrNet.Impl.FieldParsers
{
	// Token: 0x020000B3 RID: 179
	public class DecimalFieldParser : ISolrFieldParser
	{
		// Token: 0x060003D6 RID: 982 RVA: 0x0000D6E4 File Offset: 0x0000B8E4
		public bool CanHandleSolrType(string solrType)
		{
			return true;
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0000D6F8 File Offset: 0x0000B8F8
		public bool CanHandleType(Type t)
		{
			return t == typeof(decimal);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0000D71C File Offset: 0x0000B91C
		public object Parse(XElement field, Type t)
		{
			return decimal.Parse(field.Value, NumberStyles.Any, CultureInfo.InvariantCulture.NumberFormat);
		}
	}
}
