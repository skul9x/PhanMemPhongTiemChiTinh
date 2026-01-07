using System;
using System.Globalization;
using System.Xml.Linq;

namespace SolrNet.Impl.FieldParsers
{
	// Token: 0x020000BA RID: 186
	public class IntFieldParser : ISolrFieldParser
	{
		// Token: 0x060003F5 RID: 1013 RVA: 0x0000DC5C File Offset: 0x0000BE5C
		public bool CanHandleSolrType(string solrType)
		{
			return solrType == "int";
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000DC7C File Offset: 0x0000BE7C
		public bool CanHandleType(Type t)
		{
			return typeof(int) == t;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000DCA0 File Offset: 0x0000BEA0
		public object Parse(XElement field, Type t)
		{
			return int.Parse(field.Value, CultureInfo.InvariantCulture.NumberFormat);
		}
	}
}
