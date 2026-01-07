using System;
using System.Xml.Linq;
using SolrNet.Utils;

namespace SolrNet.Impl.FieldParsers
{
	// Token: 0x020000BC RID: 188
	public class NullableFieldParser : ISolrFieldParser
	{
		// Token: 0x060003FD RID: 1021 RVA: 0x0000DD4C File Offset: 0x0000BF4C
		public NullableFieldParser(ISolrFieldParser parser)
		{
			this.parser = parser;
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0000DD60 File Offset: 0x0000BF60
		public bool CanHandleSolrType(string solrType)
		{
			return this.parser.CanHandleSolrType(solrType);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0000DD80 File Offset: 0x0000BF80
		public bool CanHandleType(Type t)
		{
			return this.parser.CanHandleType(t) || this.parser.CanHandleType(TypeHelper.GetUnderlyingNullableType(t));
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0000DDB8 File Offset: 0x0000BFB8
		public object Parse(XElement field, Type t)
		{
			object result;
			if (string.IsNullOrEmpty(field.Value) && TypeHelper.IsNullableType(t))
			{
				result = null;
			}
			else
			{
				result = this.parser.Parse(field, t);
			}
			return result;
		}

		// Token: 0x0400018E RID: 398
		private readonly ISolrFieldParser parser;
	}
}
