using System;
using System.Globalization;

namespace SolrNet.Impl.QuerySerializers
{
	// Token: 0x020000D1 RID: 209
	public class BoostQuerySerializer : SingleTypeQuerySerializer<SolrQueryBoost>
	{
		// Token: 0x0600043F RID: 1087 RVA: 0x0000F66A File Offset: 0x0000D86A
		public BoostQuerySerializer(ISolrQuerySerializer serializer)
		{
			this.serializer = serializer;
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x0000F67C File Offset: 0x0000D87C
		public override string Serialize(SolrQueryBoost q)
		{
			return string.Format("({0})^{1}", this.serializer.Serialize(q.Query), q.Factor.ToString(CultureInfo.InvariantCulture.NumberFormat));
		}

		// Token: 0x04000199 RID: 409
		private readonly ISolrQuerySerializer serializer;
	}
}
