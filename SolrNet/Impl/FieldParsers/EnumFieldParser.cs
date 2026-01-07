using System;
using System.Xml.Linq;

namespace SolrNet.Impl.FieldParsers
{
	// Token: 0x020000B6 RID: 182
	public class EnumFieldParser : ISolrFieldParser
	{
		// Token: 0x060003E2 RID: 994 RVA: 0x0000D910 File Offset: 0x0000BB10
		public bool CanHandleSolrType(string solrType)
		{
			return solrType == "str" || solrType == "int";
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x0000D940 File Offset: 0x0000BB40
		public bool CanHandleType(Type t)
		{
			return t.IsEnum;
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x0000D958 File Offset: 0x0000BB58
		public object Parse(XElement field, Type t)
		{
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			if (t == null)
			{
				throw new ArgumentNullException("t");
			}
			string value = field.Value;
			object result;
			try
			{
				result = Enum.Parse(t, field.Value);
			}
			catch (Exception innerException)
			{
				throw new Exception(string.Format("Invalid value '{0}' for enum type '{1}'", value, t), innerException);
			}
			return result;
		}
	}
}
