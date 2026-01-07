using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using SolrNet.Utils;

namespace SolrNet.Impl.FieldParsers
{
	// Token: 0x020000B1 RID: 177
	public class CollectionFieldParser : ISolrFieldParser
	{
		// Token: 0x060003CA RID: 970 RVA: 0x0000D2F7 File Offset: 0x0000B4F7
		public CollectionFieldParser(ISolrFieldParser valueParser)
		{
			this.valueParser = valueParser;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0000D30C File Offset: 0x0000B50C
		public bool CanHandleSolrType(string solrType)
		{
			return solrType == "arr";
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0000D32C File Offset: 0x0000B52C
		public bool CanHandleType(Type t)
		{
			return t != typeof(string) && typeof(IEnumerable).IsAssignableFrom(t) && !typeof(IDictionary).IsAssignableFrom(t) && !TypeHelper.IsGenericAssignableFrom(typeof(IDictionary<, >), t);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0000D38C File Offset: 0x0000B58C
		public object Parse(XElement field, Type t)
		{
			Type[] genericArguments = t.GetGenericArguments();
			object result;
			if (genericArguments.Length == 1)
			{
				result = this.GetGenericCollectionProperty(field, genericArguments);
			}
			else if (t.IsArray)
			{
				result = this.GetArrayProperty(field, t);
			}
			else if (t.IsInterface)
			{
				result = this.GetNonGenericCollectionProperty(field);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060003CE RID: 974 RVA: 0x0000D3F0 File Offset: 0x0000B5F0
		public IList GetNonGenericCollectionProperty(XElement field)
		{
			ArrayList arrayList = new ArrayList();
			foreach (XElement field2 in field.Elements())
			{
				arrayList.Add(this.valueParser.Parse(field2, typeof(object)));
			}
			return arrayList;
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0000D470 File Offset: 0x0000B670
		public Array GetArrayProperty(XElement field, Type t)
		{
			Array array = (Array)Activator.CreateInstance(t, new object[]
			{
				field.Elements().Count<XElement>()
			});
			Type type = Type.GetType(t.ToString().Replace("[]", ""));
			int num = 0;
			foreach (XElement field2 in field.Elements())
			{
				array.SetValue(this.valueParser.Parse(field2, type), num);
				num++;
			}
			return array;
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0000D534 File Offset: 0x0000B734
		public IList GetGenericCollectionProperty(XElement field, Type[] genericTypes)
		{
			Type type = genericTypes[0];
			IList list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(new Type[]
			{
				type
			}));
			foreach (XElement field2 in field.Elements())
			{
				list.Add(this.valueParser.Parse(field2, type));
			}
			return list;
		}

		// Token: 0x0400018A RID: 394
		private readonly ISolrFieldParser valueParser;
	}
}
