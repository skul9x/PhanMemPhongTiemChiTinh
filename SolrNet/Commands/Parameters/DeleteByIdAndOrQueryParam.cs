using System;
using System.Collections.Generic;
using System.Xml.Linq;
using SolrNet.Impl;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x02000067 RID: 103
	public class DeleteByIdAndOrQueryParam
	{
		// Token: 0x060001DD RID: 477 RVA: 0x00005F26 File Offset: 0x00004126
		public DeleteByIdAndOrQueryParam(IEnumerable<string> ids, ISolrQuery query, ISolrQuerySerializer querySerializer)
		{
			this.ids = ids;
			this.query = query;
			this.querySerializer = querySerializer;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x000061E4 File Offset: 0x000043E4
		public IEnumerable<XElement> ToXmlNode()
		{
			if (this.ids != null)
			{
				foreach (string i in this.ids)
				{
					yield return new XElement("id", i);
				}
			}
			if (this.query != null)
			{
				string value = this.querySerializer.Serialize(this.query);
				yield return new XElement("query", value);
			}
			yield break;
		}

		// Token: 0x040000CA RID: 202
		private readonly IEnumerable<string> ids;

		// Token: 0x040000CB RID: 203
		private readonly ISolrQuery query;

		// Token: 0x040000CC RID: 204
		private readonly ISolrQuerySerializer querySerializer;
	}
}
