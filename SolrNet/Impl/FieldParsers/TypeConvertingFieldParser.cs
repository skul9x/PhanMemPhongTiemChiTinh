using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Linq;

namespace SolrNet.Impl.FieldParsers
{
	// Token: 0x020000BD RID: 189
	public class TypeConvertingFieldParser : ISolrFieldParser
	{
		// Token: 0x06000401 RID: 1025 RVA: 0x0000DDFC File Offset: 0x0000BFFC
		public bool CanHandleSolrType(string solrType)
		{
			return TypeConvertingFieldParser.solrTypes.ContainsKey(solrType);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0000DE1C File Offset: 0x0000C01C
		public bool CanHandleType(Type t)
		{
			return TypeConvertingFieldParser.solrTypes.Values.Contains(t);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0000DEE0 File Offset: 0x0000C0E0
		public Type GetUnderlyingType(XElement field, Type t)
		{
			Type result;
			if (t != typeof(object))
			{
				result = t;
			}
			else
			{
				result = TypeConvertingFieldParser.solrTypes[field.Name.LocalName];
			}
			return result;
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0000DF24 File Offset: 0x0000C124
		public object Parse(XElement field, Type t)
		{
			TypeConverter converter = TypeDescriptor.GetConverter(this.GetUnderlyingType(field, t));
			object result;
			if (converter != null && converter.CanConvertFrom(typeof(string)))
			{
				result = converter.ConvertFromInvariantString(field.Value);
			}
			else
			{
				result = Convert.ChangeType(field.Value, t);
			}
			return result;
		}

		// Token: 0x0400018F RID: 399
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
			}
		};
	}
}
