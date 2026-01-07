using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using MySql.Data.MySqlClient.Properties;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200006E RID: 110
	internal sealed class MySqlPool
	{
		// Token: 0x060005C9 RID: 1481 RVA: 0x00021D34 File Offset: 0x00020D34
		public MySqlPool(MySqlConnectionStringBuilder settings)
		{
			this.minSize = settings.MinimumPoolSize;
			this.maxSize = settings.MaximumPoolSize;
			this.available = (int)this.maxSize;
			this.autoEvent = new AutoResetEvent(false);
			if (this.minSize > this.maxSize)
			{
				this.minSize = this.maxSize;
			}
			this.settings = settings;
			this.inUsePool = new List<Driver>((int)this.maxSize);
			this.idlePool = new Queue<Driver>((int)this.maxSize);
			int num = 0;
			while ((long)num < (long)((ulong)this.minSize))
			{
				this.idlePool.Enqueue(this.CreateNewPooledConnection());
				num++;
			}
			this.procedureCache = new ProcedureCache((int)settings.ProcedureCacheSize);
			this.beingCleared = false;
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x00021DF6 File Offset: 0x00020DF6
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x00021DFE File Offset: 0x00020DFE
		public MySqlConnectionStringBuilder Settings
		{
			get
			{
				return this.settings;
			}
			set
			{
				this.settings = value;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x00021E07 File Offset: 0x00020E07
		public ProcedureCache ProcedureCache
		{
			get
			{
				return this.procedureCache;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x00021E0F File Offset: 0x00020E0F
		private bool HasIdleConnections
		{
			get
			{
				return this.idlePool.Count > 0;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x00021E1F File Offset: 0x00020E1F
		private int NumConnections
		{
			get
			{
				return this.idlePool.Count + this.inUsePool.Count;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x00021E38 File Offset: 0x00020E38
		public bool BeingCleared
		{
			get
			{
				return this.beingCleared;
			}
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x00021E40 File Offset: 0x00020E40
		private Driver CheckoutConnection()
		{
			Driver driver = this.idlePool.Dequeue();
			if (!driver.Ping())
			{
				driver.Close();
				driver = this.CreateNewPooledConnection();
			}
			if (this.settings.ConnectionReset)
			{
				driver.Reset();
			}
			return driver;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00021E84 File Offset: 0x00020E84
		private Driver GetPooledConnection()
		{
			Driver driver = null;
			lock (((ICollection)this.idlePool).SyncRoot)
			{
				if (!this.HasIdleConnections)
				{
					driver = this.CreateNewPooledConnection();
				}
				else
				{
					driver = this.CheckoutConnection();
				}
			}
			lock (((ICollection)this.inUsePool).SyncRoot)
			{
				this.inUsePool.Add(driver);
			}
			return driver;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00021F0C File Offset: 0x00020F0C
		private Driver CreateNewPooledConnection()
		{
			Driver driver = Driver.Create(this.settings);
			driver.Pool = this;
			return driver;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00021F30 File Offset: 0x00020F30
		public void ReleaseConnection(Driver driver)
		{
			lock (((ICollection)this.inUsePool).SyncRoot)
			{
				if (this.inUsePool.Contains(driver))
				{
					this.inUsePool.Remove(driver);
				}
			}
			if (driver.IsTooOld() || this.beingCleared)
			{
				driver.Close();
			}
			else
			{
				lock (((ICollection)this.idlePool).SyncRoot)
				{
					this.idlePool.Enqueue(driver);
				}
			}
			Interlocked.Increment(ref this.available);
			this.autoEvent.Set();
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00021FE8 File Offset: 0x00020FE8
		public void RemoveConnection(Driver driver)
		{
			lock (((ICollection)this.inUsePool).SyncRoot)
			{
				if (this.inUsePool.Contains(driver))
				{
					this.inUsePool.Remove(driver);
					Interlocked.Increment(ref this.available);
					this.autoEvent.Set();
				}
			}
			if (this.beingCleared && this.NumConnections == 0)
			{
				MySqlPoolManager.RemoveClearedPool(this);
			}
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x0002206C File Offset: 0x0002106C
		private Driver TryToGetDriver()
		{
			int num = Interlocked.Decrement(ref this.available);
			if (num < 0)
			{
				Interlocked.Increment(ref this.available);
				return null;
			}
			Driver result;
			try
			{
				Driver pooledConnection = this.GetPooledConnection();
				result = pooledConnection;
			}
			catch (Exception ex)
			{
				if (this.settings.Logging)
				{
					Logger.LogException(ex);
				}
				Interlocked.Increment(ref this.available);
				throw;
			}
			return result;
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x000220D8 File Offset: 0x000210D8
		public Driver GetConnection()
		{
			int num = (int)(this.settings.ConnectionTimeout * 1000U);
			int i = num;
			DateTime now = DateTime.Now;
			while (i > 0)
			{
				Driver driver = this.TryToGetDriver();
				if (driver != null)
				{
					return driver;
				}
				if (!this.autoEvent.WaitOne(i, false))
				{
					break;
				}
				i = num - (int)DateTime.Now.Subtract(now).TotalMilliseconds;
			}
			throw new MySqlException(Resources.TimeoutGettingConnection);
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00022148 File Offset: 0x00021148
		internal void Clear()
		{
			lock (((ICollection)this.idlePool).SyncRoot)
			{
				this.beingCleared = true;
				while (this.idlePool.Count > 0)
				{
					Driver driver = this.idlePool.Dequeue();
					driver.Close();
				}
			}
		}

		// Token: 0x040003A5 RID: 933
		private List<Driver> inUsePool;

		// Token: 0x040003A6 RID: 934
		private Queue<Driver> idlePool;

		// Token: 0x040003A7 RID: 935
		private MySqlConnectionStringBuilder settings;

		// Token: 0x040003A8 RID: 936
		private uint minSize;

		// Token: 0x040003A9 RID: 937
		private uint maxSize;

		// Token: 0x040003AA RID: 938
		private ProcedureCache procedureCache;

		// Token: 0x040003AB RID: 939
		private bool beingCleared;

		// Token: 0x040003AC RID: 940
		private int available;

		// Token: 0x040003AD RID: 941
		private AutoResetEvent autoEvent;
	}
}
