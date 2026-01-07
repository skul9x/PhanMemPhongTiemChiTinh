using System;

namespace SolrNet.Impl.QuerySerializers
{
	// Token: 0x020000DC RID: 220
	public class RequiredQuerySerializer : SingleTypeQuerySerializer<SolrRequiredQuery>
	{
		// Token: 0x06000460 RID: 1120 RVA: 0x0000FDB8 File Offset: 0x0000DFB8
		public RequiredQuerySerializer(ISolrQuerySerializer serializer)
		{
			this.serializer = serializer;
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0000FDCC File Offset: 0x0000DFCC
		public override string Serialize(SolrRequiredQuery q)
		{
			return "+" + this.serializer.Serialize(q.Query);
		}

		// Token: 0x040001A5 RID: 421
		private readonly ISolrQuerySerializer serializer;
	}
}
