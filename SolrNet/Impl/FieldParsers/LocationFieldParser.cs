using System;
using System.Globalization;
using System.Xml.Linq;
using SolrNet.Exceptions;

namespace SolrNet.Impl.FieldParsers
{
	// Token: 0x02000052 RID: 82
	public class LocationFieldParser : ISolrFieldParser
	{
		// Token: 0x06000175 RID: 373 RVA: 0x00005024 File Offset: 0x00003224
		public bool CanHandleSolrType(string solrType)
		{
			return solrType == "str";
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00005044 File Offset: 0x00003244
		public bool CanHandleType(Type t)
		{
			return t == typeof(Location);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00005068 File Offset: 0x00003268
		public static Location Parse(string v)
		{
			Location result;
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
				if (array.Length != 2)
				{
					throw new SolrNetException(string.Format("Invalid Location '{0}'", v));
				}
				double latitude;
				if (!double.TryParse(array[0], NumberStyles.Any, CultureInfo.InvariantCulture, out latitude))
				{
					throw new SolrNetException(string.Format("Invalid Location '{0}'", v));
				}
				double longitude;
				if (!double.TryParse(array[1], NumberStyles.Any, CultureInfo.InvariantCulture, out longitude))
				{
					throw new SolrNetException(string.Format("Invalid Location '{0}'", v));
				}
				result = new Location(latitude, longitude);
			}
			return result;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00005128 File Offset: 0x00003328
		public object Parse(XElement field, Type t)
		{
			return LocationFieldParser.Parse(field.Value);
		}
	}
}
