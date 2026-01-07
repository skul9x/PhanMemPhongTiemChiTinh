using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	// Token: 0x02000655 RID: 1621
	public class ModelBinderDictionary : IDictionary<Type, IModelBinder>, ICollection<KeyValuePair<Type, IModelBinder>>, IEnumerable<KeyValuePair<Type, IModelBinder>>, IEnumerable
	{
		// Token: 0x06004F9F RID: 20383 RVA: 0x00114488 File Offset: 0x00112688
		public ModelBinderDictionary() : this(ModelBinderProviders.Providers)
		{
		}

		// Token: 0x06004FA0 RID: 20384 RVA: 0x00114495 File Offset: 0x00112695
		internal ModelBinderDictionary(ModelBinderProviderCollection modelBinderProviders)
		{
			this._modelBinderProviders = modelBinderProviders;
		}

		// Token: 0x170016F1 RID: 5873
		// (get) Token: 0x06004FA1 RID: 20385 RVA: 0x001144AF File Offset: 0x001126AF
		public int Count
		{
			get
			{
				return this._innerDictionary.Count;
			}
		}

		// Token: 0x170016F2 RID: 5874
		// (get) Token: 0x06004FA2 RID: 20386 RVA: 0x001144BC File Offset: 0x001126BC
		// (set) Token: 0x06004FA3 RID: 20387 RVA: 0x001144D7 File Offset: 0x001126D7
		public IModelBinder DefaultBinder
		{
			get
			{
				if (this._defaultBinder == null)
				{
					this._defaultBinder = new DefaultModelBinder();
				}
				return this._defaultBinder;
			}
			set
			{
				this._defaultBinder = value;
			}
		}

		// Token: 0x170016F3 RID: 5875
		// (get) Token: 0x06004FA4 RID: 20388 RVA: 0x001144E0 File Offset: 0x001126E0
		public bool IsReadOnly
		{
			get
			{
				return ((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).IsReadOnly;
			}
		}

		// Token: 0x170016F4 RID: 5876
		// (get) Token: 0x06004FA5 RID: 20389 RVA: 0x001144ED File Offset: 0x001126ED
		public ICollection<Type> Keys
		{
			get
			{
				return this._innerDictionary.Keys;
			}
		}

		// Token: 0x170016F5 RID: 5877
		public IModelBinder this[Type key]
		{
			get
			{
				IModelBinder result;
				this._innerDictionary.TryGetValue(key, out result);
				return result;
			}
			set
			{
				this._innerDictionary[key] = value;
			}
		}

		// Token: 0x170016F6 RID: 5878
		// (get) Token: 0x06004FA8 RID: 20392 RVA: 0x00114528 File Offset: 0x00112728
		public ICollection<IModelBinder> Values
		{
			get
			{
				return this._innerDictionary.Values;
			}
		}

		// Token: 0x06004FA9 RID: 20393 RVA: 0x00114535 File Offset: 0x00112735
		public void Add(KeyValuePair<Type, IModelBinder> item)
		{
			((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).Add(item);
		}

		// Token: 0x06004FAA RID: 20394 RVA: 0x00114543 File Offset: 0x00112743
		public void Add(Type key, IModelBinder value)
		{
			this._innerDictionary.Add(key, value);
		}

		// Token: 0x06004FAB RID: 20395 RVA: 0x00114552 File Offset: 0x00112752
		public void Clear()
		{
			this._innerDictionary.Clear();
		}

		// Token: 0x06004FAC RID: 20396 RVA: 0x0011455F File Offset: 0x0011275F
		public bool Contains(KeyValuePair<Type, IModelBinder> item)
		{
			return ((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).Contains(item);
		}

		// Token: 0x06004FAD RID: 20397 RVA: 0x0011456D File Offset: 0x0011276D
		public bool ContainsKey(Type key)
		{
			return this._innerDictionary.ContainsKey(key);
		}

		// Token: 0x06004FAE RID: 20398 RVA: 0x0011457B File Offset: 0x0011277B
		public void CopyTo(KeyValuePair<Type, IModelBinder>[] array, int arrayIndex)
		{
			((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).CopyTo(array, arrayIndex);
		}

		// Token: 0x06004FAF RID: 20399 RVA: 0x0011458A File Offset: 0x0011278A
		public IEnumerator<KeyValuePair<Type, IModelBinder>> GetEnumerator()
		{
			return this._innerDictionary.GetEnumerator();
		}

		// Token: 0x06004FB0 RID: 20400 RVA: 0x0011459C File Offset: 0x0011279C
		public bool Remove(KeyValuePair<Type, IModelBinder> item)
		{
			return ((ICollection<KeyValuePair<Type, IModelBinder>>)this._innerDictionary).Remove(item);
		}

		// Token: 0x06004FB1 RID: 20401 RVA: 0x001145AA File Offset: 0x001127AA
		public bool Remove(Type key)
		{
			return this._innerDictionary.Remove(key);
		}

		// Token: 0x06004FB2 RID: 20402 RVA: 0x001145B8 File Offset: 0x001127B8
		public bool TryGetValue(Type key, out IModelBinder value)
		{
			return this._innerDictionary.TryGetValue(key, out value);
		}

		// Token: 0x06004FB3 RID: 20403 RVA: 0x001145C7 File Offset: 0x001127C7
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable)this._innerDictionary).GetEnumerator();
		}

		// Token: 0x04002A89 RID: 10889
		private IModelBinder _defaultBinder;

		// Token: 0x04002A8A RID: 10890
		private readonly Dictionary<Type, IModelBinder> _innerDictionary = new Dictionary<Type, IModelBinder>();

		// Token: 0x04002A8B RID: 10891
		private ModelBinderProviderCollection _modelBinderProviders;
	}
}
