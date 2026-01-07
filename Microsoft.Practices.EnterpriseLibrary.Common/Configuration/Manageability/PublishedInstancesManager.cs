using System;
using System.Collections.Generic;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x02000074 RID: 116
	public class PublishedInstancesManager<TSetting, TKey> where TSetting : ConfigurationSetting
	{
		// Token: 0x060002FE RID: 766 RVA: 0x00008A38 File Offset: 0x00007A38
		public void Publish(TSetting setting, TKey key)
		{
			Type type = setting.GetType();
			lock (this.publishedInstancesLock)
			{
				IDictionary<TKey, TSetting> dictionary;
				if (!this.publishedInstances.TryGetValue(type, out dictionary))
				{
					dictionary = new Dictionary<TKey, TSetting>();
					this.publishedInstances[type] = dictionary;
				}
				try
				{
					dictionary.Add(key, setting);
				}
				catch (ArgumentException)
				{
					if (setting != dictionary[key])
					{
						throw;
					}
				}
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x00008ACC File Offset: 0x00007ACC
		public void Revoke(TSetting setting, TKey key)
		{
			Type type = setting.GetType();
			lock (this.publishedInstancesLock)
			{
				IDictionary<TKey, TSetting> dictionary;
				if (this.publishedInstances.TryGetValue(type, out dictionary))
				{
					dictionary.Remove(key);
				}
			}
		}

		// Token: 0x06000300 RID: 768 RVA: 0x00008B28 File Offset: 0x00007B28
		public void ClearPublishedInstances()
		{
			lock (this.publishedInstancesLock)
			{
				this.publishedInstances = new Dictionary<Type, IDictionary<TKey, TSetting>>();
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00008B68 File Offset: 0x00007B68
		public IEnumerable<T> GetInstances<T>() where T : TSetting
		{
			IEnumerable<T> result;
			lock (this.publishedInstancesLock)
			{
				IDictionary<TKey, TSetting> dictionary;
				if (this.publishedInstances.TryGetValue(typeof(T), out dictionary))
				{
					T[] array = new T[dictionary.Count];
					dictionary.Values.CopyTo((TSetting[])array, 0);
					result = array;
				}
				else
				{
					result = new T[0];
				}
			}
			return result;
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00008BE0 File Offset: 0x00007BE0
		public T BindInstance<T>(TKey key) where T : TSetting
		{
			T result;
			lock (this.publishedInstancesLock)
			{
				IDictionary<TKey, TSetting> dictionary;
				if (this.publishedInstances.TryGetValue(typeof(T), out dictionary))
				{
					TSetting tsetting;
					dictionary.TryGetValue(key, out tsetting);
					result = (tsetting as T);
				}
				else
				{
					result = default(T);
				}
			}
			return result;
		}

		// Token: 0x040000D9 RID: 217
		private IDictionary<Type, IDictionary<TKey, TSetting>> publishedInstances = new Dictionary<Type, IDictionary<TKey, TSetting>>();

		// Token: 0x040000DA RID: 218
		private readonly object publishedInstancesLock = new object();
	}
}
