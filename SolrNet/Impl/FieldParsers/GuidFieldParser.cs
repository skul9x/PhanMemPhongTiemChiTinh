using System;
using System.Xml.Linq;

namespace SolrNet.Impl.FieldParsers
{
	// Token: 0x020000B8 RID: 184
	public class GuidFieldParser : ISolrFieldParser
	{
		// Token: 0x060003EC RID: 1004 RVA: 0x0000DAB0 File Offset: 0x0000BCB0
		public bool CanHandleSolrType(string solrType)
		{
			return solrType == "str";
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0000DAD0 File Offset: 0x0000BCD0
		public bool CanHandleType(Type t)
		{
			return t == typeof(Guid);
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0000DAF4 File Offset: 0x0000BCF4
		public object Parse(XElement field, Type t)
		{
			return new Guid(field.Value);
		}
	}
}
