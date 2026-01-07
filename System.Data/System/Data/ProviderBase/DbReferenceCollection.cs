using System;
using System.Threading;

namespace System.Data.ProviderBase
{
	// Token: 0x020002CC RID: 716
	internal abstract class DbReferenceCollection
	{
		// Token: 0x06002B29 RID: 11049 RVA: 0x0011B8F4 File Offset: 0x0011ACF4
		protected DbReferenceCollection()
		{
			this._items = new DbReferenceCollection.CollectionEntry[20];
			this._itemLock = new object();
			this._optimisticCount = 0;
			this._lastItemIndex = 0;
		}

		// Token: 0x06002B2A RID: 11050
		public abstract void Add(object value, int tag);

		// Token: 0x06002B2B RID: 11051 RVA: 0x0011B930 File Offset: 0x0011AD30
		protected void AddItem(object value, int tag)
		{
			bool flag = false;
			object itemLock = this._itemLock;
			lock (itemLock)
			{
				for (int i = 0; i <= this._lastItemIndex; i++)
				{
					if (this._items[i].Tag == 0)
					{
						this._items[i].NewTarget(tag, value);
						flag = true;
						break;
					}
				}
				if (!flag && this._lastItemIndex + 1 < this._items.Length)
				{
					this._lastItemIndex++;
					this._items[this._lastItemIndex].NewTarget(tag, value);
					flag = true;
				}
				if (!flag)
				{
					for (int j = 0; j <= this._lastItemIndex; j++)
					{
						if (!this._items[j].HasTarget)
						{
							this._items[j].NewTarget(tag, value);
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					Array.Resize<DbReferenceCollection.CollectionEntry>(ref this._items, this._items.Length * 2);
					this._lastItemIndex++;
					this._items[this._lastItemIndex].NewTarget(tag, value);
				}
				this._optimisticCount++;
			}
		}

		// Token: 0x06002B2C RID: 11052 RVA: 0x0011BA7C File Offset: 0x0011AE7C
		internal T FindItem<T>(int tag, Func<T, bool> filterMethod) where T : class
		{
			bool flag = false;
			try
			{
				this.TryEnterItemLock(ref flag);
				if (flag && this._optimisticCount > 0)
				{
					for (int i = 0; i <= this._lastItemIndex; i++)
					{
						if (this._items[i].Tag == tag)
						{
							object target = this._items[i].Target;
							if (target != null)
							{
								T t = target as T;
								if (t != null && filterMethod(t))
								{
									return t;
								}
							}
						}
					}
				}
			}
			finally
			{
				this.ExitItemLockIfNeeded(flag);
			}
			return default(T);
		}

		// Token: 0x06002B2D RID: 11053 RVA: 0x0011BB30 File Offset: 0x0011AF30
		public void Notify(int message)
		{
			bool flag = false;
			try
			{
				this.TryEnterItemLock(ref flag);
				if (flag)
				{
					try
					{
						this._isNotifying = true;
						if (this._optimisticCount > 0)
						{
							for (int i = 0; i <= this._lastItemIndex; i++)
							{
								object target = this._items[i].Target;
								if (target != null)
								{
									this.NotifyItem(message, this._items[i].Tag, target);
									this._items[i].RemoveTarget();
								}
							}
							this._optimisticCount = 0;
						}
						if (this._items.Length > 100)
						{
							this._lastItemIndex = 0;
							this._items = new DbReferenceCollection.CollectionEntry[20];
						}
					}
					finally
					{
						this._isNotifying = false;
					}
				}
			}
			finally
			{
				this.ExitItemLockIfNeeded(flag);
			}
		}

		// Token: 0x06002B2E RID: 11054
		protected abstract void NotifyItem(int message, int tag, object value);

		// Token: 0x06002B2F RID: 11055
		public abstract void Remove(object value);

		// Token: 0x06002B30 RID: 11056 RVA: 0x0011BC20 File Offset: 0x0011B020
		protected void RemoveItem(object value)
		{
			bool flag = false;
			try
			{
				this.TryEnterItemLock(ref flag);
				if (flag && this._optimisticCount > 0)
				{
					for (int i = 0; i <= this._lastItemIndex; i++)
					{
						if (value == this._items[i].Target)
						{
							this._items[i].RemoveTarget();
							this._optimisticCount--;
							break;
						}
					}
				}
			}
			finally
			{
				this.ExitItemLockIfNeeded(flag);
			}
		}

		// Token: 0x06002B31 RID: 11057 RVA: 0x0011BCB0 File Offset: 0x0011B0B0
		private void TryEnterItemLock(ref bool lockObtained)
		{
			lockObtained = false;
			while (!this._isNotifying && !lockObtained)
			{
				Monitor.TryEnter(this._itemLock, 100, ref lockObtained);
			}
		}

		// Token: 0x06002B32 RID: 11058 RVA: 0x0011BCE0 File Offset: 0x0011B0E0
		private void ExitItemLockIfNeeded(bool lockObtained)
		{
			if (lockObtained)
			{
				Monitor.Exit(this._itemLock);
			}
		}

		// Token: 0x04001BA1 RID: 7073
		private const int LockPollTime = 100;

		// Token: 0x04001BA2 RID: 7074
		private const int DefaultCollectionSize = 20;

		// Token: 0x04001BA3 RID: 7075
		private DbReferenceCollection.CollectionEntry[] _items;

		// Token: 0x04001BA4 RID: 7076
		private readonly object _itemLock;

		// Token: 0x04001BA5 RID: 7077
		private int _optimisticCount;

		// Token: 0x04001BA6 RID: 7078
		private int _lastItemIndex;

		// Token: 0x04001BA7 RID: 7079
		private volatile bool _isNotifying;

		// Token: 0x0200042D RID: 1069
		private struct CollectionEntry
		{
			// Token: 0x0600361A RID: 13850 RVA: 0x00148B48 File Offset: 0x00147F48
			public void NewTarget(int tag, object target)
			{
				if (this._weak == null)
				{
					this._weak = new WeakReference(target, false);
				}
				else
				{
					this._weak.Target = target;
				}
				this._tag = tag;
			}

			// Token: 0x0600361B RID: 13851 RVA: 0x00148B80 File Offset: 0x00147F80
			public void RemoveTarget()
			{
				this._tag = 0;
			}

			// Token: 0x17000874 RID: 2164
			// (get) Token: 0x0600361C RID: 13852 RVA: 0x00148B94 File Offset: 0x00147F94
			public bool HasTarget
			{
				get
				{
					return this._tag != 0 && this._weak.IsAlive;
				}
			}

			// Token: 0x17000875 RID: 2165
			// (get) Token: 0x0600361D RID: 13853 RVA: 0x00148BB8 File Offset: 0x00147FB8
			public int Tag
			{
				get
				{
					return this._tag;
				}
			}

			// Token: 0x17000876 RID: 2166
			// (get) Token: 0x0600361E RID: 13854 RVA: 0x00148BCC File Offset: 0x00147FCC
			public object Target
			{
				get
				{
					if (this._tag != 0)
					{
						return this._weak.Target;
					}
					return null;
				}
			}

			// Token: 0x040022F7 RID: 8951
			private int _tag;

			// Token: 0x040022F8 RID: 8952
			private WeakReference _weak;
		}
	}
}
