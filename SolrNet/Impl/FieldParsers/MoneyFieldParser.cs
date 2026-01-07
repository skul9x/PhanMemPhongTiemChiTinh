using System;
using System.Globalization;
using System.Xml.Linq;

namespace SolrNet.Impl.FieldParsers
{
	// Token: 0x02000053 RID: 83
	public class MoneyFieldParser : ISolrFieldParser
	{
		// Token: 0x0600017A RID: 378 RVA: 0x00005150 File Offset: 0x00003350
		public bool CanHandleSolrType(string solrType)
		{
			return solrType == "str";
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00005170 File Offset: 0x00003370
		public bool CanHandleType(Type t)
		{
			return t == typeof(Money);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00005194 File Offset: 0x00003394
		public static Money Parse(string v)
		{
			Money result;
			if (string.IsNullOrEmpty(v))
			{
				result = null;
			}
			else
			{
				string[] array = v.Split(new char[]
				{
					','
				});
				string currency = (array.Length == 1) ? null : array[1];
				result = new Money(decimal.Parse(array[0], CultureInfo.InvariantCulture), currency);
			}
			return result;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000051F0 File Offset: 0x000033F0
		public object Parse(XElement field, Type t)
		{
			return MoneyFieldParser.Parse(field.Value);
		}
	}
}
