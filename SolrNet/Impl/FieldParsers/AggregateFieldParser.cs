using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace SolrNet.Impl.FieldParsers
{
	// Token: 0x020000B0 RID: 176
	public class AggregateFieldParser : ISolrFieldParser
	{
		// Token: 0x060003C6 RID: 966 RVA: 0x0000D168 File Offset: 0x0000B368
		public AggregateFieldParser(IEnumerable<ISolrFieldParser> parsers)
		{
			this.parsers = parsers;
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0000D1A4 File Offset: 0x0000B3A4
		public bool CanHandleSolrType(string solrType)
		{
			return this.parsers.Any((ISolrFieldParser p) => p.CanHandleSolrType(solrType));
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0000D204 File Offset: 0x0000B404
		public bool CanHandleType(Type t)
		{
			return this.parsers.Any((ISolrFieldParser p) => p.CanHandleType(t));
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0000D2A4 File Offset: 0x0000B4A4
		public object Parse(XElement field, Type t)
		{
			return (from p in this.parsers
			where p.CanHandleType(t) && p.CanHandleSolrType(field.Name.LocalName)
			select p.Parse(field, t)).FirstOrDefault<object>();
		}

		// Token: 0x04000189 RID: 393
		private readonly IEnumerable<ISolrFieldParser> parsers;
	}
}
