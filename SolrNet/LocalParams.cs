using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SolrNet.Exceptions;

namespace SolrNet
{
	// Token: 0x020000F0 RID: 240
	public class LocalParams : Dictionary<string, string>
	{
		// Token: 0x060004C8 RID: 1224 RVA: 0x00011F44 File Offset: 0x00010144
		public LocalParams()
		{
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00011F4F File Offset: 0x0001014F
		public LocalParams(IDictionary<string, string> dictionary) : base(dictionary)
		{
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00011F8C File Offset: 0x0001018C
		public override string ToString()
		{
			string result;
			if (base.Count == 0)
			{
				result = string.Empty;
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("{!");
				stringBuilder.Append(string.Join(" ", (from kv in this
				select string.Format("{0}={1}", kv.Key, LocalParams.Quote(kv.Value))).ToArray<string>()));
				stringBuilder.Append("}");
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00012018 File Offset: 0x00010218
		private static string Quote(string v)
		{
			if (v == null)
			{
				throw new SolrNetException("Null LocalParam value");
			}
			string result;
			if (!v.Contains(" "))
			{
				result = v;
			}
			else
			{
				result = string.Format("'{0}'", v.Replace("'", "\\'"));
			}
			return result;
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00012070 File Offset: 0x00010270
		public static ISolrQuery operator +(LocalParams p, ISolrQuery q)
		{
			return new LocalParams.LocalParamsQuery(q, p);
		}

		// Token: 0x020000F1 RID: 241
		public class LocalParamsQuery : ISolrQuery
		{
			// Token: 0x060004CE RID: 1230 RVA: 0x00012089 File Offset: 0x00010289
			public LocalParamsQuery(ISolrQuery query, LocalParams local)
			{
				this.query = query;
				this.local = local;
			}

			// Token: 0x17000115 RID: 277
			// (get) Token: 0x060004CF RID: 1231 RVA: 0x000120A4 File Offset: 0x000102A4
			public ISolrQuery Query
			{
				get
				{
					return this.query;
				}
			}

			// Token: 0x17000116 RID: 278
			// (get) Token: 0x060004D0 RID: 1232 RVA: 0x000120BC File Offset: 0x000102BC
			public LocalParams Local
			{
				get
				{
					return this.local;
				}
			}

			// Token: 0x040001C3 RID: 451
			private readonly ISolrQuery query;

			// Token: 0x040001C4 RID: 452
			private readonly LocalParams local;
		}
	}
}
