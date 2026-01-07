using System;
using System.Data.ProviderBase;

namespace System.Data.Odbc
{
	// Token: 0x02000294 RID: 660
	internal sealed class OdbcConnectionPoolGroupProviderInfo : DbConnectionPoolGroupProviderInfo
	{
		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06002816 RID: 10262 RVA: 0x0010C8E8 File Offset: 0x0010BCE8
		// (set) Token: 0x06002817 RID: 10263 RVA: 0x0010C8FC File Offset: 0x0010BCFC
		internal string DriverName
		{
			get
			{
				return this._driverName;
			}
			set
			{
				this._driverName = value;
			}
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06002818 RID: 10264 RVA: 0x0010C910 File Offset: 0x0010BD10
		// (set) Token: 0x06002819 RID: 10265 RVA: 0x0010C924 File Offset: 0x0010BD24
		internal string DriverVersion
		{
			get
			{
				return this._driverVersion;
			}
			set
			{
				this._driverVersion = value;
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x0600281A RID: 10266 RVA: 0x0010C938 File Offset: 0x0010BD38
		internal bool HasQuoteChar
		{
			get
			{
				return this._hasQuoteChar;
			}
		}

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x0600281B RID: 10267 RVA: 0x0010C94C File Offset: 0x0010BD4C
		internal bool HasEscapeChar
		{
			get
			{
				return this._hasEscapeChar;
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x0600281C RID: 10268 RVA: 0x0010C960 File Offset: 0x0010BD60
		// (set) Token: 0x0600281D RID: 10269 RVA: 0x0010C974 File Offset: 0x0010BD74
		internal string QuoteChar
		{
			get
			{
				return this._quoteChar;
			}
			set
			{
				this._quoteChar = value;
				this._hasQuoteChar = true;
			}
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x0600281E RID: 10270 RVA: 0x0010C990 File Offset: 0x0010BD90
		// (set) Token: 0x0600281F RID: 10271 RVA: 0x0010C9A4 File Offset: 0x0010BDA4
		internal char EscapeChar
		{
			get
			{
				return this._escapeChar;
			}
			set
			{
				this._escapeChar = value;
				this._hasEscapeChar = true;
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06002820 RID: 10272 RVA: 0x0010C9C0 File Offset: 0x0010BDC0
		// (set) Token: 0x06002821 RID: 10273 RVA: 0x0010C9D4 File Offset: 0x0010BDD4
		internal bool IsV3Driver
		{
			get
			{
				return this._isV3Driver;
			}
			set
			{
				this._isV3Driver = value;
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06002822 RID: 10274 RVA: 0x0010C9E8 File Offset: 0x0010BDE8
		// (set) Token: 0x06002823 RID: 10275 RVA: 0x0010C9FC File Offset: 0x0010BDFC
		internal int SupportedSQLTypes
		{
			get
			{
				return this._supportedSQLTypes;
			}
			set
			{
				this._supportedSQLTypes = value;
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06002824 RID: 10276 RVA: 0x0010CA10 File Offset: 0x0010BE10
		// (set) Token: 0x06002825 RID: 10277 RVA: 0x0010CA24 File Offset: 0x0010BE24
		internal int TestedSQLTypes
		{
			get
			{
				return this._testedSQLTypes;
			}
			set
			{
				this._testedSQLTypes = value;
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06002826 RID: 10278 RVA: 0x0010CA38 File Offset: 0x0010BE38
		// (set) Token: 0x06002827 RID: 10279 RVA: 0x0010CA4C File Offset: 0x0010BE4C
		internal int RestrictedSQLBindTypes
		{
			get
			{
				return this._restrictedSQLBindTypes;
			}
			set
			{
				this._restrictedSQLBindTypes = value;
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06002828 RID: 10280 RVA: 0x0010CA60 File Offset: 0x0010BE60
		// (set) Token: 0x06002829 RID: 10281 RVA: 0x0010CA74 File Offset: 0x0010BE74
		internal bool NoCurrentCatalog
		{
			get
			{
				return this._noCurrentCatalog;
			}
			set
			{
				this._noCurrentCatalog = value;
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x0600282A RID: 10282 RVA: 0x0010CA88 File Offset: 0x0010BE88
		// (set) Token: 0x0600282B RID: 10283 RVA: 0x0010CA9C File Offset: 0x0010BE9C
		internal bool NoConnectionDead
		{
			get
			{
				return this._noConnectionDead;
			}
			set
			{
				this._noConnectionDead = value;
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x0600282C RID: 10284 RVA: 0x0010CAB0 File Offset: 0x0010BEB0
		// (set) Token: 0x0600282D RID: 10285 RVA: 0x0010CAC4 File Offset: 0x0010BEC4
		internal bool NoQueryTimeout
		{
			get
			{
				return this._noQueryTimeout;
			}
			set
			{
				this._noQueryTimeout = value;
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x0600282E RID: 10286 RVA: 0x0010CAD8 File Offset: 0x0010BED8
		// (set) Token: 0x0600282F RID: 10287 RVA: 0x0010CAEC File Offset: 0x0010BEEC
		internal bool NoSqlSoptSSNoBrowseTable
		{
			get
			{
				return this._noSqlSoptSSNoBrowseTable;
			}
			set
			{
				this._noSqlSoptSSNoBrowseTable = value;
			}
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06002830 RID: 10288 RVA: 0x0010CB00 File Offset: 0x0010BF00
		// (set) Token: 0x06002831 RID: 10289 RVA: 0x0010CB14 File Offset: 0x0010BF14
		internal bool NoSqlSoptSSHiddenColumns
		{
			get
			{
				return this._noSqlSoptSSHiddenColumns;
			}
			set
			{
				this._noSqlSoptSSHiddenColumns = value;
			}
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06002832 RID: 10290 RVA: 0x0010CB28 File Offset: 0x0010BF28
		// (set) Token: 0x06002833 RID: 10291 RVA: 0x0010CB3C File Offset: 0x0010BF3C
		internal bool NoSqlCASSColumnKey
		{
			get
			{
				return this._noSqlCASSColumnKey;
			}
			set
			{
				this._noSqlCASSColumnKey = value;
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06002834 RID: 10292 RVA: 0x0010CB50 File Offset: 0x0010BF50
		// (set) Token: 0x06002835 RID: 10293 RVA: 0x0010CB64 File Offset: 0x0010BF64
		internal bool NoSqlPrimaryKeys
		{
			get
			{
				return this._noSqlPrimaryKeys;
			}
			set
			{
				this._noSqlPrimaryKeys = value;
			}
		}

		// Token: 0x04001A65 RID: 6757
		private string _driverName;

		// Token: 0x04001A66 RID: 6758
		private string _driverVersion;

		// Token: 0x04001A67 RID: 6759
		private string _quoteChar;

		// Token: 0x04001A68 RID: 6760
		private char _escapeChar;

		// Token: 0x04001A69 RID: 6761
		private bool _hasQuoteChar;

		// Token: 0x04001A6A RID: 6762
		private bool _hasEscapeChar;

		// Token: 0x04001A6B RID: 6763
		private bool _isV3Driver;

		// Token: 0x04001A6C RID: 6764
		private int _supportedSQLTypes;

		// Token: 0x04001A6D RID: 6765
		private int _testedSQLTypes;

		// Token: 0x04001A6E RID: 6766
		private int _restrictedSQLBindTypes;

		// Token: 0x04001A6F RID: 6767
		private bool _noCurrentCatalog;

		// Token: 0x04001A70 RID: 6768
		private bool _noConnectionDead;

		// Token: 0x04001A71 RID: 6769
		private bool _noQueryTimeout;

		// Token: 0x04001A72 RID: 6770
		private bool _noSqlSoptSSNoBrowseTable;

		// Token: 0x04001A73 RID: 6771
		private bool _noSqlSoptSSHiddenColumns;

		// Token: 0x04001A74 RID: 6772
		private bool _noSqlCASSColumnKey;

		// Token: 0x04001A75 RID: 6773
		private bool _noSqlPrimaryKeys;
	}
}
