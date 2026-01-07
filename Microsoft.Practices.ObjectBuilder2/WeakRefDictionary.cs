using System;
using System.Collections.Generic;
using Microsoft.Practices.ObjectBuilder2.Properties;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200004D RID: 77
	public class WeakRefDictionary<TKey, TValue>
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000173 RID: 371 RVA: 0x000050F4 File Offset: 0x000040F4
		public int Count
		{
			get
			{
				this.CleanAbandonedItems();
				return this.inner.Count;
			}
		}

		// Token: 0x17000045 RID: 69
		public TValue this[TKey key]
		{
			get
			{
				TValue result;
				if (this.TryGet(key, out result))
				{
					return result;
				}
				throw new KeyNotFoundException();
			}
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00005128 File Offset: 0x00004128
		public void Add(TKey key, TValue value)
		{
			TValue tvalue;
			if (this.TryGet(key, out tvalue))
			{
				throw new ArgumentException(Resources.KeyAlreadyPresent);
			}
			this.inner.Add(key, new WeakReference(WeakRefDictionary<TKey, TValue>.EncodeNullObject(value)));
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00005168 File Offset: 0x00004168
		private void CleanAbandonedItems()
		{
			List<TKey> list = new List<TKey>();
			foreach (KeyValuePair<TKey, WeakReference> keyValuePair in this.inner)
			{
				if (keyValuePair.Value.Target == null)
				{
					list.Add(keyValuePair.Key);
				}
			}
			foreach (TKey key in list)
			{
				this.inner.Remove(key);
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000521C File Offset: 0x0000421C
		public bool ContainsKey(TKey key)
		{
			TValue tvalue;
			return this.TryGet(key, out tvalue);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00005234 File Offset: 0x00004234
		private static TObject DecodeNullObject<TObject>(object innerValue)
		{
			if (innerValue == typeof(WeakRefDictionary<TKey, TValue>.NullObject))
			{
				return default(TObject);
			}
			return (TObject)((object)innerValue);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000525E File Offset: 0x0000425E
		private static object EncodeNullObject(object value)
		{
			if (value == null)
			{
				return typeof(WeakRefDictionary<TKey, TValue>.NullObject);
			}
			return value;
		}

		// Token: 0x0600017A RID: 378 RVA: 0x000053E8 File Offset: 0x000043E8
		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			WeakRefDictionary<TKey, TValue>.<GetEnumerator>d__0 <GetEnumerator>d__ = new WeakRefDictionary<TKey, TValue>.<GetEnumerator>d__0(0);
			<GetEnumerator>d__.<>4__this = this;
			return <GetEnumerator>d__;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00005404 File Offset: 0x00004404
		public bool Remove(TKey key)
		{
			return this.inner.Remove(key);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00005414 File Offset: 0x00004414
		public bool TryGet(TKey key, out TValue value)
		{
			value = default(TValue);
			WeakReference weakReference;
			if (!this.inner.TryGetValue(key, out weakReference))
			{
				return false;
			}
			object target = weakReference.Target;
			if (target == null)
			{
				this.inner.Remove(key);
				return false;
			}
			value = WeakRefDictionary<TKey, TValue>.DecodeNullObject<TValue>(target);
			return true;
		}

		// Token: 0x04000043 RID: 67
		private readonly Dictionary<TKey, WeakReference> inner = new Dictionary<TKey, WeakReference>();

		// Token: 0x0200004E RID: 78
		private class NullObject
		{
		}
	}
}
