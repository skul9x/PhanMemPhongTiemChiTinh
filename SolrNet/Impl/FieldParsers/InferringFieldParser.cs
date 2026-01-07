using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;

namespace SolrNet.Impl.FieldParsers
{
	// Token: 0x020000B9 RID: 185
	public class InferringFieldParser : ISolrFieldParser
	{
		// Token: 0x060003F0 RID: 1008 RVA: 0x0000DB1E File Offset: 0x0000BD1E
		public InferringFieldParser(ISolrFieldParser parser)
		{
			this.parser = parser;
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0000DB30 File Offset: 0x0000BD30
		public bool CanHandleSolrType(string solrType)
		{
			return true;
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000DB44 File Offset: 0x0000BD44
		public bool CanHandleType(Type t)
		{
			return true;
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0000DC24 File Offset: 0x0000BE24
		public object Parse(XElement field, Type t)
		{
			Type t2 = InferringFieldParser.solrTypes[field.Name.LocalName];
			return this.parser.Parse(field, t2);
		}

		// Token: 0x0400018C RID: 396
		private readonly ISolrFieldParser parser;

		// Token: 0x0400018D RID: 397
		private static readonly IDictionary<string, Type> solrTypes = new Dictionary<string, Type>
		{
			{
				"bool",
				typeof(bool)
			},
			{
				"str",
				typeof(string)
			},
			{
				"int",
				typeof(int)
			},
			{
				"float",
				typeof(float)
			},
			{
				"double",
				typeof(double)
			},
			{
				"long",
				typeof(long)
			},
			{
				"arr",
				typeof(ICollection)
			},
			{
				"date",
				typeof(DateTime)
			}
		};
	}
}
