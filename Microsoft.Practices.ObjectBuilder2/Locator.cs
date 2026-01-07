using System;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200003F RID: 63
	public class Locator : ReadWriteLocator
	{
		// Token: 0x06000111 RID: 273 RVA: 0x000044A9 File Offset: 0x000034A9
		public Locator() : this(null)
		{
		}

		// Token: 0x06000112 RID: 274 RVA: 0x000044B2 File Offset: 0x000034B2
		public Locator(IReadableLocator parentLocator) : base(parentLocator)
		{
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000113 RID: 275 RVA: 0x000044C6 File Offset: 0x000034C6
		public override int Count
		{
			get
			{
				return this.references.Count;
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000044D3 File Offset: 0x000034D3
		public override void Add(object key, object value)
		{
			Guard.ArgumentNotNull(key, "key");
			Guard.ArgumentNotNull(value, "value");
			this.references.Add(key, value);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x000044F8 File Offset: 0x000034F8
		public override bool Contains(object key)
		{
			Guard.ArgumentNotNull(key, "key");
			return this.references.ContainsKey(key) || (this.ParentLocator != null && this.ParentLocator.Contains(key));
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000452C File Offset: 0x0000352C
		public override object Get(object key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			object result;
			if (this.references.TryGet(key, out result))
			{
				return result;
			}
			if (this.ParentLocator != null)
			{
				return this.ParentLocator.Get(key);
			}
			return null;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x0000456F File Offset: 0x0000356F
		public override IEnumerator<KeyValuePair<object, object>> GetEnumerator()
		{
			return this.references.GetEnumerator();
		}

		// Token: 0x06000118 RID: 280 RVA: 0x0000457C File Offset: 0x0000357C
		public override bool Remove(object key)
		{
			Guard.ArgumentNotNull(key, "key");
			return this.references.Remove(key);
		}

		// Token: 0x04000036 RID: 54
		private readonly WeakRefDictionary<object, object> references = new WeakRefDictionary<object, object>();
	}
}
