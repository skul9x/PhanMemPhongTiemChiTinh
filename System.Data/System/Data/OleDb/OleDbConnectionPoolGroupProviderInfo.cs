using System;
using System.Data.ProviderBase;

namespace System.Data.OleDb
{
	// Token: 0x02000246 RID: 582
	internal sealed class OleDbConnectionPoolGroupProviderInfo : DbConnectionPoolGroupProviderInfo
	{
		// Token: 0x060024C7 RID: 9415 RVA: 0x000FAE9C File Offset: 0x000FA29C
		internal OleDbConnectionPoolGroupProviderInfo()
		{
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x060024C8 RID: 9416 RVA: 0x000FAEB0 File Offset: 0x000FA2B0
		internal bool HasQuoteFix
		{
			get
			{
				return this._hasQuoteFix;
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060024C9 RID: 9417 RVA: 0x000FAEC4 File Offset: 0x000FA2C4
		internal string QuotePrefix
		{
			get
			{
				return this._quotePrefix;
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x060024CA RID: 9418 RVA: 0x000FAED8 File Offset: 0x000FA2D8
		internal string QuoteSuffix
		{
			get
			{
				return this._quoteSuffix;
			}
		}

		// Token: 0x060024CB RID: 9419 RVA: 0x000FAEEC File Offset: 0x000FA2EC
		internal void SetQuoteFix(string prefix, string suffix)
		{
			this._quotePrefix = prefix;
			this._quoteSuffix = suffix;
			this._hasQuoteFix = true;
		}

		// Token: 0x040015A4 RID: 5540
		private bool _hasQuoteFix;

		// Token: 0x040015A5 RID: 5541
		private string _quotePrefix;

		// Token: 0x040015A6 RID: 5542
		private string _quoteSuffix;
	}
}
