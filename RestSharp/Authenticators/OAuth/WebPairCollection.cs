using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;

namespace RestSharp.Authenticators.OAuth
{
	// Token: 0x02000019 RID: 25
	internal class WebPairCollection : IList<WebPair>, ICollection<WebPair>, IEnumerable<WebPair>, IEnumerable
	{
		// Token: 0x1700003A RID: 58
		public virtual WebPair this[string name]
		{
			get
			{
				return this.SingleOrDefault((WebPair p) => p.Name.Equals(name));
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x0000445C File Offset: 0x0000265C
		public virtual IEnumerable<string> Names
		{
			get
			{
				return from p in this.parameters
				select p.Name;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x0000448E File Offset: 0x0000268E
		public virtual IEnumerable<string> Values
		{
			get
			{
				return from p in this.parameters
				select p.Value;
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000044B8 File Offset: 0x000026B8
		public WebPairCollection(IEnumerable<WebPair> parameters)
		{
			this.parameters = new List<WebPair>(parameters);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000044CC File Offset: 0x000026CC
		public WebPairCollection(NameValueCollection collection) : this()
		{
			this.AddCollection(collection);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000044DB File Offset: 0x000026DB
		public virtual void AddRange(NameValueCollection collection)
		{
			this.AddCollection(collection);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00004500 File Offset: 0x00002700
		private void AddCollection(NameValueCollection collection)
		{
			this.parameters.AddRange(from key in collection.AllKeys
			select new WebPair(key, collection[key]));
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00004541 File Offset: 0x00002741
		public WebPairCollection(IDictionary<string, string> collection) : this()
		{
			this.AddCollection(collection);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000456C File Offset: 0x0000276C
		public void AddCollection(IDictionary<string, string> collection)
		{
			this.parameters.AddRange(from key in collection.Keys
			select new WebPair(key, collection[key]));
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000045AD File Offset: 0x000027AD
		public WebPairCollection()
		{
			this.parameters = new List<WebPair>(0);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000045C1 File Offset: 0x000027C1
		public WebPairCollection(int capacity)
		{
			this.parameters = new List<WebPair>(capacity);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000045E8 File Offset: 0x000027E8
		private void AddCollection(IEnumerable<WebPair> collection)
		{
			this.parameters.AddRange(from parameter in collection
			select new WebPair(parameter.Name, parameter.Value));
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00004618 File Offset: 0x00002818
		public virtual void AddRange(WebPairCollection collection)
		{
			this.AddCollection(collection);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00004621 File Offset: 0x00002821
		public virtual void AddRange(IEnumerable<WebPair> collection)
		{
			this.AddCollection(collection);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000462C File Offset: 0x0000282C
		public virtual void Sort(Comparison<WebPair> comparison)
		{
			List<WebPair> list = new List<WebPair>(this.parameters);
			list.Sort(comparison);
			this.parameters = list;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00004664 File Offset: 0x00002864
		public virtual bool RemoveAll(IEnumerable<WebPair> parametersToRemove)
		{
			WebPair[] array = parametersToRemove.ToArray<WebPair>();
			bool flag = array.Aggregate(true, (bool current, WebPair parameter) => current & this.parameters.Remove(parameter));
			return flag && array.Length > 0;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00004698 File Offset: 0x00002898
		public virtual void Add(string name, string value)
		{
			WebPair item = new WebPair(name, value);
			this.parameters.Add(item);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000046B9 File Offset: 0x000028B9
		public virtual IEnumerator<WebPair> GetEnumerator()
		{
			return this.parameters.GetEnumerator();
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000046CB File Offset: 0x000028CB
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000046D3 File Offset: 0x000028D3
		public virtual void Add(WebPair parameter)
		{
			this.parameters.Add(parameter);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000046E1 File Offset: 0x000028E1
		public virtual void Clear()
		{
			this.parameters.Clear();
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x000046EE File Offset: 0x000028EE
		public virtual bool Contains(WebPair parameter)
		{
			return this.parameters.Contains(parameter);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x000046FC File Offset: 0x000028FC
		public virtual void CopyTo(WebPair[] parametersArray, int arrayIndex)
		{
			this.parameters.CopyTo(parametersArray, arrayIndex);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000470B File Offset: 0x0000290B
		public virtual bool Remove(WebPair parameter)
		{
			return this.parameters.Remove(parameter);
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00004719 File Offset: 0x00002919
		public virtual int Count
		{
			get
			{
				return this.parameters.Count;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00004726 File Offset: 0x00002926
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00004729 File Offset: 0x00002929
		public virtual int IndexOf(WebPair parameter)
		{
			return this.parameters.IndexOf(parameter);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00004737 File Offset: 0x00002937
		public virtual void Insert(int index, WebPair parameter)
		{
			this.parameters.Insert(index, parameter);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00004746 File Offset: 0x00002946
		public virtual void RemoveAt(int index)
		{
			this.parameters.RemoveAt(index);
		}

		// Token: 0x1700003F RID: 63
		public virtual WebPair this[int index]
		{
			get
			{
				return this.parameters[index];
			}
			set
			{
				this.parameters[index] = value;
			}
		}

		// Token: 0x04000070 RID: 112
		private List<WebPair> parameters;
	}
}
