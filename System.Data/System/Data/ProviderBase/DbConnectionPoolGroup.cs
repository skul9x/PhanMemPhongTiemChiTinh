using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;

namespace System.Data.ProviderBase
{
	// Token: 0x020002C6 RID: 710
	internal sealed class DbConnectionPoolGroup
	{
		// Token: 0x06002AF3 RID: 10995 RVA: 0x0011A494 File Offset: 0x00119894
		internal DbConnectionPoolGroup(DbConnectionOptions connectionOptions, DbConnectionPoolKey key, DbConnectionPoolGroupOptions poolGroupOptions)
		{
			this._connectionOptions = connectionOptions;
			this._poolKey = key;
			this._poolGroupOptions = poolGroupOptions;
			this._poolCollection = new ConcurrentDictionary<DbConnectionPoolIdentity, DbConnectionPool>();
			this._state = 1;
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06002AF4 RID: 10996 RVA: 0x0011A4E0 File Offset: 0x001198E0
		internal DbConnectionOptions ConnectionOptions
		{
			get
			{
				return this._connectionOptions;
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06002AF5 RID: 10997 RVA: 0x0011A4F4 File Offset: 0x001198F4
		internal DbConnectionPoolKey PoolKey
		{
			get
			{
				return this._poolKey;
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06002AF6 RID: 10998 RVA: 0x0011A508 File Offset: 0x00119908
		// (set) Token: 0x06002AF7 RID: 10999 RVA: 0x0011A51C File Offset: 0x0011991C
		internal DbConnectionPoolGroupProviderInfo ProviderInfo
		{
			get
			{
				return this._providerInfo;
			}
			set
			{
				this._providerInfo = value;
				if (value != null)
				{
					this._providerInfo.PoolGroup = this;
				}
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06002AF8 RID: 11000 RVA: 0x0011A540 File Offset: 0x00119940
		internal bool IsDisabled
		{
			get
			{
				return 4 == this._state;
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06002AF9 RID: 11001 RVA: 0x0011A558 File Offset: 0x00119958
		internal int ObjectID
		{
			get
			{
				return this._objectID;
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06002AFA RID: 11002 RVA: 0x0011A56C File Offset: 0x0011996C
		internal DbConnectionPoolGroupOptions PoolGroupOptions
		{
			get
			{
				return this._poolGroupOptions;
			}
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06002AFB RID: 11003 RVA: 0x0011A580 File Offset: 0x00119980
		// (set) Token: 0x06002AFC RID: 11004 RVA: 0x0011A594 File Offset: 0x00119994
		internal DbMetaDataFactory MetaDataFactory
		{
			get
			{
				return this._metaDataFactory;
			}
			set
			{
				this._metaDataFactory = value;
			}
		}

		// Token: 0x06002AFD RID: 11005 RVA: 0x0011A5A8 File Offset: 0x001199A8
		internal int Clear()
		{
			ConcurrentDictionary<DbConnectionPoolIdentity, DbConnectionPool> concurrentDictionary = null;
			lock (this)
			{
				if (this._poolCollection.Count > 0)
				{
					concurrentDictionary = this._poolCollection;
					this._poolCollection = new ConcurrentDictionary<DbConnectionPoolIdentity, DbConnectionPool>();
				}
			}
			if (concurrentDictionary != null)
			{
				foreach (KeyValuePair<DbConnectionPoolIdentity, DbConnectionPool> keyValuePair in concurrentDictionary)
				{
					DbConnectionPool value = keyValuePair.Value;
					if (value != null)
					{
						DbConnectionFactory connectionFactory = value.ConnectionFactory;
						connectionFactory.PerformanceCounters.NumberOfActiveConnectionPools.Decrement();
						connectionFactory.QueuePoolForRelease(value, true);
					}
				}
			}
			return this._poolCollection.Count;
		}

		// Token: 0x06002AFE RID: 11006 RVA: 0x0011A688 File Offset: 0x00119A88
		internal DbConnectionPool GetConnectionPool(DbConnectionFactory connectionFactory)
		{
			DbConnectionPool dbConnectionPool = null;
			if (this._poolGroupOptions != null)
			{
				DbConnectionPoolIdentity dbConnectionPoolIdentity = DbConnectionPoolIdentity.NoIdentity;
				if (this._poolGroupOptions.PoolByIdentity)
				{
					dbConnectionPoolIdentity = DbConnectionPoolIdentity.GetCurrent();
					if (dbConnectionPoolIdentity.IsRestricted)
					{
						dbConnectionPoolIdentity = null;
					}
				}
				if (dbConnectionPoolIdentity != null && !this._poolCollection.TryGetValue(dbConnectionPoolIdentity, out dbConnectionPool))
				{
					lock (this)
					{
						if (!this._poolCollection.TryGetValue(dbConnectionPoolIdentity, out dbConnectionPool))
						{
							DbConnectionPoolProviderInfo connectionPoolProviderInfo = connectionFactory.CreateConnectionPoolProviderInfo(this.ConnectionOptions);
							DbConnectionPool dbConnectionPool2 = new DbConnectionPool(connectionFactory, this, dbConnectionPoolIdentity, connectionPoolProviderInfo);
							if (this.MarkPoolGroupAsActive())
							{
								dbConnectionPool2.Startup();
								bool flag2 = this._poolCollection.TryAdd(dbConnectionPoolIdentity, dbConnectionPool2);
								connectionFactory.PerformanceCounters.NumberOfActiveConnectionPools.Increment();
								dbConnectionPool = dbConnectionPool2;
							}
							else
							{
								dbConnectionPool2.Shutdown();
							}
						}
					}
				}
			}
			if (dbConnectionPool == null)
			{
				lock (this)
				{
					this.MarkPoolGroupAsActive();
				}
			}
			return dbConnectionPool;
		}

		// Token: 0x06002AFF RID: 11007 RVA: 0x0011A7B4 File Offset: 0x00119BB4
		private bool MarkPoolGroupAsActive()
		{
			if (2 == this._state)
			{
				this._state = 1;
				Bid.Trace("<prov.DbConnectionPoolGroup.ClearInternal|RES|INFO|CPOOL> %d#, Active\n", this.ObjectID);
			}
			return 1 == this._state;
		}

		// Token: 0x06002B00 RID: 11008 RVA: 0x0011A7EC File Offset: 0x00119BEC
		internal bool Prune()
		{
			bool result;
			lock (this)
			{
				if (this._poolCollection.Count > 0)
				{
					ConcurrentDictionary<DbConnectionPoolIdentity, DbConnectionPool> concurrentDictionary = new ConcurrentDictionary<DbConnectionPoolIdentity, DbConnectionPool>();
					foreach (KeyValuePair<DbConnectionPoolIdentity, DbConnectionPool> keyValuePair in this._poolCollection)
					{
						DbConnectionPool value = keyValuePair.Value;
						if (value != null)
						{
							if (!value.ErrorOccurred && value.Count == 0)
							{
								DbConnectionFactory connectionFactory = value.ConnectionFactory;
								connectionFactory.PerformanceCounters.NumberOfActiveConnectionPools.Decrement();
								connectionFactory.QueuePoolForRelease(value, false);
							}
							else
							{
								concurrentDictionary.TryAdd(keyValuePair.Key, keyValuePair.Value);
							}
						}
					}
					this._poolCollection = concurrentDictionary;
				}
				if (this._poolCollection.Count == 0)
				{
					if (1 == this._state)
					{
						this._state = 2;
						Bid.Trace("<prov.DbConnectionPoolGroup.ClearInternal|RES|INFO|CPOOL> %d#, Idle\n", this.ObjectID);
					}
					else if (2 == this._state)
					{
						this._state = 4;
						Bid.Trace("<prov.DbConnectionPoolGroup.ReadyToRemove|RES|INFO|CPOOL> %d#, Disabled\n", this.ObjectID);
					}
				}
				result = (4 == this._state);
			}
			return result;
		}

		// Token: 0x04001B6E RID: 7022
		private readonly DbConnectionOptions _connectionOptions;

		// Token: 0x04001B6F RID: 7023
		private readonly DbConnectionPoolKey _poolKey;

		// Token: 0x04001B70 RID: 7024
		private readonly DbConnectionPoolGroupOptions _poolGroupOptions;

		// Token: 0x04001B71 RID: 7025
		private ConcurrentDictionary<DbConnectionPoolIdentity, DbConnectionPool> _poolCollection;

		// Token: 0x04001B72 RID: 7026
		private int _state;

		// Token: 0x04001B73 RID: 7027
		private DbConnectionPoolGroupProviderInfo _providerInfo;

		// Token: 0x04001B74 RID: 7028
		private DbMetaDataFactory _metaDataFactory;

		// Token: 0x04001B75 RID: 7029
		private static int _objectTypeCount;

		// Token: 0x04001B76 RID: 7030
		internal readonly int _objectID = Interlocked.Increment(ref DbConnectionPoolGroup._objectTypeCount);

		// Token: 0x04001B77 RID: 7031
		private const int PoolGroupStateActive = 1;

		// Token: 0x04001B78 RID: 7032
		private const int PoolGroupStateIdle = 2;

		// Token: 0x04001B79 RID: 7033
		private const int PoolGroupStateDisabled = 4;
	}
}
