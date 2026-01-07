using System;
using System.Globalization;
using System.Xml.Linq;

namespace SolrNet.Impl.FieldParsers
{
	// Token: 0x020000B5 RID: 181
	public class DoubleFieldParser : ISolrFieldParser
	{
		// Token: 0x060003DE RID: 990 RVA: 0x0000D888 File Offset: 0x0000BA88
		public bool CanHandleSolrType(string solrType)
		{
			return solrType == "float" || solrType == "int";
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0000D8B8 File Offset: 0x0000BAB8
		public bool CanHandleType(Type t)
		{
			return t == typeof(double);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0000D8DC File Offset: 0x0000BADC
		public object Parse(XElement field, Type t)
		{
			return double.Parse(field.Value, CultureInfo.InvariantCulture.NumberFormat);
		}
	}
}
