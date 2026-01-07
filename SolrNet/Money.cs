using System;
using System.Globalization;

namespace SolrNet
{
	// Token: 0x0200005B RID: 91
	[Serializable]
	public class Money
	{
		// Token: 0x06000199 RID: 409 RVA: 0x0000576C File Offset: 0x0000396C
		public Money(decimal value, string currency)
		{
			this.Value = value;
			this.Currency = currency;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00005788 File Offset: 0x00003988
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[]
			{
				this.Value,
				string.IsNullOrEmpty(this.Currency) ? "" : ",",
				this.Currency
			});
		}

		// Token: 0x040000A3 RID: 163
		public readonly decimal Value;

		// Token: 0x040000A4 RID: 164
		public readonly string Currency;
	}
}
