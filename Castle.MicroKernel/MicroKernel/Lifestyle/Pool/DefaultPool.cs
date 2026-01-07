using System;
using System.Collections;
using System.Threading;
using Castle.Core;

namespace Castle.MicroKernel.Lifestyle.Pool
{
	// Token: 0x0200003D RID: 61
	[Serializable]
	public class DefaultPool : IPool, IDisposable
	{
		// Token: 0x06000121 RID: 289 RVA: 0x00005A20 File Offset: 0x00004A20
		public DefaultPool(int initialsize, int maxsize, IComponentActivator componentActivator)
		{
			this.initialsize = initialsize;
			this.maxsize = maxsize;
			this.componentActivator = componentActivator;
			this.rwlock = new ReaderWriterLock();
			this.InitPool();
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00005A7C File Offset: 0x00004A7C
		public virtual object Request(CreationContext context)
		{
			this.rwlock.AcquireWriterLock(-1);
			object obj = null;
			try
			{
				if (this.available.Count != 0)
				{
					obj = this.available.Pop();
					if (obj == null)
					{
						throw new PoolException("Invalid instance on the pool stack");
					}
				}
				else
				{
					obj = this.componentActivator.Create(context);
					if (obj == null)
					{
						throw new PoolException("Activator didn't return a valid instance");
					}
				}
				this.inUse.Add(obj);
			}
			finally
			{
				this.rwlock.ReleaseWriterLock();
			}
			return obj;
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00005B08 File Offset: 0x00004B08
		public virtual void Release(object instance)
		{
			this.rwlock.AcquireWriterLock(-1);
			try
			{
				if (!this.inUse.Contains(instance))
				{
					throw new PoolException("Trying to release a component that does not belong to this pool");
				}
				this.inUse.Remove(instance);
				if (this.available.Count < this.maxsize)
				{
					if (instance is IRecyclable)
					{
						(instance as IRecyclable).Recycle();
					}
					this.available.Push(instance);
				}
				else
				{
					this.componentActivator.Destroy(instance);
				}
			}
			finally
			{
				this.rwlock.ReleaseWriterLock();
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00005BA4 File Offset: 0x00004BA4
		public virtual void Dispose()
		{
			foreach (object instance in this.available)
			{
				this.componentActivator.Destroy(instance);
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00005C00 File Offset: 0x00004C00
		private void InitPool()
		{
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < this.initialsize; i++)
			{
				arrayList.Add(this.Request(CreationContext.Empty));
			}
			for (int j = 0; j < this.initialsize; j++)
			{
				this.Release(arrayList[j]);
			}
		}

		// Token: 0x0400004D RID: 77
		private readonly Stack available = Stack.Synchronized(new Stack());

		// Token: 0x0400004E RID: 78
		private readonly IList inUse = ArrayList.Synchronized(new ArrayList());

		// Token: 0x0400004F RID: 79
		private readonly int initialsize;

		// Token: 0x04000050 RID: 80
		private readonly int maxsize;

		// Token: 0x04000051 RID: 81
		private readonly ReaderWriterLock rwlock;

		// Token: 0x04000052 RID: 82
		private readonly IComponentActivator componentActivator;
	}
}
