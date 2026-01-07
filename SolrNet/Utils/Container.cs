using System;
using System.Collections.Generic;
using Microsoft.Practices.ServiceLocation;

namespace SolrNet.Utils
{
	// Token: 0x02000144 RID: 324
	public class Container : ServiceLocatorImplBase, IContainer, IServiceLocator, IServiceProvider
	{
		// Token: 0x06000721 RID: 1825 RVA: 0x0001E45B File Offset: 0x0001C65B
		public Container()
		{
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0001E47C File Offset: 0x0001C67C
		public Container(Container c)
		{
			this.componentsByName = new Dictionary<string, Converter<IContainer, object>>(c.componentsByName);
			foreach (KeyValuePair<Type, List<Converter<IContainer, object>>> keyValuePair in c.componentsByType)
			{
				this.componentsByType[keyValuePair.Key] = new List<Converter<IContainer, object>>(keyValuePair.Value);
			}
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0001E51C File Offset: 0x0001C71C
		protected override object DoGetInstance(Type serviceType, string key)
		{
			object result;
			if (key == null)
			{
				result = this.componentsByType[serviceType][0](this);
			}
			else
			{
				result = this.componentsByName[key](this);
			}
			return result;
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x0001E794 File Offset: 0x0001C994
		protected override IEnumerable<object> DoGetAllInstances(Type serviceType)
		{
			if (this.componentsByType.ContainsKey(serviceType))
			{
				foreach (Converter<IContainer, object> c in this.componentsByType[serviceType])
				{
					yield return c(this);
				}
			}
			yield break;
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x0001E7E8 File Offset: 0x0001C9E8
		public void Register<T>(Converter<IContainer, T> factory)
		{
			this.Register(typeof(T).FullName, typeof(T), (IContainer c) => factory(c));
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x0001E85C File Offset: 0x0001CA5C
		public void Register<T>(string key, Converter<IContainer, T> factory)
		{
			this.Register(key, typeof(T), (IContainer c) => factory(c));
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0001E898 File Offset: 0x0001CA98
		public void Register(string key, Type serviceType, Converter<IContainer, object> factory)
		{
			if (this.componentsByName.ContainsKey(key))
			{
				throw new ApplicationException(string.Format("Key '{0}' already registered in container", key));
			}
			this.componentsByName[key] = factory;
			if (!this.componentsByType.ContainsKey(serviceType))
			{
				this.componentsByType[serviceType] = new List<Converter<IContainer, object>>();
			}
			this.componentsByType[serviceType].Add(factory);
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x0001E91C File Offset: 0x0001CB1C
		public void RemoveAll<T>()
		{
			if (this.componentsByType.ContainsKey(typeof(T)))
			{
				foreach (Converter<IContainer, object> d in this.componentsByType[typeof(T)])
				{
					List<string> list = new List<string>();
					foreach (KeyValuePair<string, Converter<IContainer, object>> keyValuePair in this.componentsByName)
					{
						if (keyValuePair.Value == d)
						{
							list.Add(keyValuePair.Key);
						}
					}
					list.ForEach(delegate(string k)
					{
						this.componentsByName.Remove(k);
					});
				}
				this.componentsByType[typeof(T)].Clear();
			}
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x0001EA50 File Offset: 0x0001CC50
		public void Remove<T>()
		{
			this.Remove(typeof(T).FullName, typeof(T));
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x0001EA73 File Offset: 0x0001CC73
		public void Remove<T>(string key)
		{
			this.Remove(key, typeof(T));
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x0001EA88 File Offset: 0x0001CC88
		public void Remove(string key, Type serviceType)
		{
			Converter<IContainer, object> item = this.componentsByName[key];
			this.componentsByName.Remove(key);
			this.componentsByType[serviceType].Remove(item);
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0001EAC3 File Offset: 0x0001CCC3
		public void Clear()
		{
			this.componentsByType.Clear();
			this.componentsByName.Clear();
		}

		// Token: 0x0400029D RID: 669
		public readonly Dictionary<string, Converter<IContainer, object>> componentsByName = new Dictionary<string, Converter<IContainer, object>>();

		// Token: 0x0400029E RID: 670
		public readonly Dictionary<Type, List<Converter<IContainer, object>>> componentsByType = new Dictionary<Type, List<Converter<IContainer, object>>>();
	}
}
