using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;

namespace RestSharp.Authenticators.OAuth.Extensions
{
	// Token: 0x0200000A RID: 10
	internal static class CollectionExtensions
	{
		// Token: 0x0600004B RID: 75 RVA: 0x00002B84 File Offset: 0x00000D84
		public static IEnumerable<T> AsEnumerable<T>(this T item)
		{
			return new T[]
			{
				item
			};
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00002BA4 File Offset: 0x00000DA4
		public static IEnumerable<T> And<T>(this T item, T other)
		{
			return new T[]
			{
				item,
				other
			};
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002D84 File Offset: 0x00000F84
		public static IEnumerable<T> And<T>(this IEnumerable<T> items, T item)
		{
			foreach (T i in items)
			{
				yield return i;
			}
			yield return item;
			yield break;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00002DA8 File Offset: 0x00000FA8
		public static TK TryWithKey<T, TK>(this IDictionary<T, TK> dictionary, T key)
		{
			if (!dictionary.ContainsKey(key))
			{
				return default(TK);
			}
			return dictionary[key];
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002DDC File Offset: 0x00000FDC
		public static IEnumerable<T> ToEnumerable<T>(this object[] items) where T : class
		{
			return from item in items
			select item as T;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002DF0 File Offset: 0x00000FF0
		public static void ForEach<T>(this IEnumerable<T> items, Action<T> action)
		{
			foreach (T obj in items)
			{
				action(obj);
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002E38 File Offset: 0x00001038
		public static void AddRange(this IDictionary<string, string> collection, NameValueCollection range)
		{
			foreach (string text in range.AllKeys)
			{
				collection.Add(text, range[text]);
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002E6C File Offset: 0x0000106C
		public static string ToQueryString(this NameValueCollection collection)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (collection.Count > 0)
			{
				stringBuilder.Append("?");
			}
			int num = 0;
			foreach (string text in collection.AllKeys)
			{
				stringBuilder.AppendFormat("{0}={1}", text, collection[text].UrlEncode());
				num++;
				if (num < collection.Count)
				{
					stringBuilder.Append("&");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002EEC File Offset: 0x000010EC
		public static string Concatenate(this WebParameterCollection collection, string separator, string spacer)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int count = collection.Count;
			int num = 0;
			foreach (WebPair webPair in collection)
			{
				stringBuilder.Append(webPair.Name);
				stringBuilder.Append(separator);
				stringBuilder.Append(webPair.Value);
				num++;
				if (num < count)
				{
					stringBuilder.Append(spacer);
				}
			}
			return stringBuilder.ToString();
		}
	}
}
