using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200003D RID: 61
	public abstract class ReadableLocator : IReadableLocator, IEnumerable<KeyValuePair<object, object>>, IEnumerable
	{
		// Token: 0x060000FF RID: 255 RVA: 0x00004397 File Offset: 0x00003397
		protected ReadableLocator()
		{
		}

		// Token: 0x06000100 RID: 256 RVA: 0x0000439F File Offset: 0x0000339F
		protected ReadableLocator(IReadableLocator parentLocator)
		{
			this.parentLocator = parentLocator;
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000101 RID: 257
		public abstract int Count { get; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000102 RID: 258 RVA: 0x000043AE File Offset: 0x000033AE
		public virtual IReadableLocator ParentLocator
		{
			get
			{
				return this.parentLocator;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000103 RID: 259
		public abstract bool ReadOnly { get; }

		// Token: 0x06000104 RID: 260
		public abstract bool Contains(object key);

		// Token: 0x06000105 RID: 261 RVA: 0x000043B8 File Offset: 0x000033B8
		public IReadableLocator FindBy(Predicate<KeyValuePair<object, object>> predicate)
		{
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			Locator locator = new Locator();
			for (IReadableLocator readableLocator = this; readableLocator != null; readableLocator = readableLocator.ParentLocator)
			{
				ReadableLocator.FindInLocator(predicate, locator, readableLocator);
			}
			return new ReadOnlyLocator(locator);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000043F8 File Offset: 0x000033F8
		private static void FindInLocator(Predicate<KeyValuePair<object, object>> predicate, IReadWriteLocator results, IEnumerable<KeyValuePair<object, object>> currentLocator)
		{
			foreach (KeyValuePair<object, object> obj in currentLocator)
			{
				if (!results.Contains(obj.Key) && predicate(obj))
				{
					results.Add(obj.Key, obj.Value);
				}
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00004468 File Offset: 0x00003468
		public TItem Get<TItem>()
		{
			return (TItem)((object)this.Get(typeof(TItem)));
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000447F File Offset: 0x0000347F
		public TItem Get<TItem>(object key)
		{
			return (TItem)((object)this.Get(key));
		}

		// Token: 0x06000109 RID: 265
		public abstract object Get(object key);

		// Token: 0x0600010A RID: 266
		public abstract IEnumerator<KeyValuePair<object, object>> GetEnumerator();

		// Token: 0x0600010B RID: 267 RVA: 0x0000448D File Offset: 0x0000348D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000035 RID: 53
		private readonly IReadableLocator parentLocator;
	}
}
