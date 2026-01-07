using System;
using System.Globalization;
using System.Xml.Linq;

namespace SolrNet.Impl.FieldParsers
{
	// Token: 0x020000B7 RID: 183
	public class FloatFieldParser : ISolrFieldParser
	{
		// Token: 0x060003E6 RID: 998 RVA: 0x0000D9DC File Offset: 0x0000BBDC
		public bool CanHandleSolrType(string solrType)
		{
			return solrType == "float" || solrType == "int";
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0000DA0C File Offset: 0x0000BC0C
		public bool CanHandleType(Type t)
		{
			return t == typeof(float);
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0000DA30 File Offset: 0x0000BC30
		public static float Parse(string value)
		{
			return float.Parse(value, CultureInfo.InvariantCulture.NumberFormat);
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000DA54 File Offset: 0x0000BC54
		public static float Parse(XElement field)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			return FloatFieldParser.Parse(field.Value);
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000DA88 File Offset: 0x0000BC88
		public object Parse(XElement field, Type t)
		{
			return FloatFieldParser.Parse(field);
		}
	}
}
