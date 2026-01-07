using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002C9 RID: 713
	internal sealed class DbConnectionPoolGroupOptions
	{
		// Token: 0x06002B0F RID: 11023 RVA: 0x0011AD10 File Offset: 0x0011A110
		public DbConnectionPoolGroupOptions(bool poolByIdentity, int minPoolSize, int maxPoolSize, int creationTimeout, int loadBalanceTimeout, bool hasTransactionAffinity)
		{
			this._poolByIdentity = poolByIdentity;
			this._minPoolSize = minPoolSize;
			this._maxPoolSize = maxPoolSize;
			this._creationTimeout = creationTimeout;
			if (loadBalanceTimeout != 0)
			{
				this._loadBalanceTimeout = new TimeSpan(0, 0, loadBalanceTimeout);
				this._useLoadBalancing = true;
			}
			this._hasTransactionAffinity = hasTransactionAffinity;
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06002B10 RID: 11024 RVA: 0x0011AD64 File Offset: 0x0011A164
		public int CreationTimeout
		{
			get
			{
				return this._creationTimeout;
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06002B11 RID: 11025 RVA: 0x0011AD78 File Offset: 0x0011A178
		public bool HasTransactionAffinity
		{
			get
			{
				return this._hasTransactionAffinity;
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06002B12 RID: 11026 RVA: 0x0011AD8C File Offset: 0x0011A18C
		public TimeSpan LoadBalanceTimeout
		{
			get
			{
				return this._loadBalanceTimeout;
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06002B13 RID: 11027 RVA: 0x0011ADA0 File Offset: 0x0011A1A0
		public int MaxPoolSize
		{
			get
			{
				return this._maxPoolSize;
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06002B14 RID: 11028 RVA: 0x0011ADB4 File Offset: 0x0011A1B4
		public int MinPoolSize
		{
			get
			{
				return this._minPoolSize;
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06002B15 RID: 11029 RVA: 0x0011ADC8 File Offset: 0x0011A1C8
		public bool PoolByIdentity
		{
			get
			{
				return this._poolByIdentity;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06002B16 RID: 11030 RVA: 0x0011ADDC File Offset: 0x0011A1DC
		public bool UseLoadBalancing
		{
			get
			{
				return this._useLoadBalancing;
			}
		}

		// Token: 0x04001B88 RID: 7048
		private readonly bool _poolByIdentity;

		// Token: 0x04001B89 RID: 7049
		private readonly int _minPoolSize;

		// Token: 0x04001B8A RID: 7050
		private readonly int _maxPoolSize;

		// Token: 0x04001B8B RID: 7051
		private readonly int _creationTimeout;

		// Token: 0x04001B8C RID: 7052
		private readonly TimeSpan _loadBalanceTimeout;

		// Token: 0x04001B8D RID: 7053
		private readonly bool _hasTransactionAffinity;

		// Token: 0x04001B8E RID: 7054
		private readonly bool _useLoadBalancing;
	}
}
