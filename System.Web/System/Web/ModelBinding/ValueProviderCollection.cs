using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x0200066D RID: 1645
	public class ValueProviderCollection : Collection<IValueProvider>, IValueProvider, IUnvalidatedValueProvider
	{
		// Token: 0x0600504F RID: 20559 RVA: 0x0011523A File Offset: 0x0011343A
		public ValueProviderCollection()
		{
		}

		// Token: 0x06005050 RID: 20560 RVA: 0x00115242 File Offset: 0x00113442
		public ValueProviderCollection(IList<IValueProvider> list) : base(list)
		{
		}

		// Token: 0x06005051 RID: 20561 RVA: 0x0011524C File Offset: 0x0011344C
		public virtual bool ContainsPrefix(string prefix)
		{
			return this.Any((IValueProvider vp) => vp.ContainsPrefix(prefix));
		}

		// Token: 0x06005052 RID: 20562 RVA: 0x00115278 File Offset: 0x00113478
		public virtual ValueProviderResult GetValue(string key)
		{
			return this.GetValue(key, false);
		}

		// Token: 0x06005053 RID: 20563 RVA: 0x00115284 File Offset: 0x00113484
		public virtual ValueProviderResult GetValue(string key, bool skipValidation)
		{
			return (from provider in this
			let result = ValueProviderCollection.GetValueFromProvider(provider, key, skipValidation)
			where result != null
			select result).FirstOrDefault<ValueProviderResult>();
		}

		// Token: 0x06005054 RID: 20564 RVA: 0x00115304 File Offset: 0x00113504
		internal static ValueProviderResult GetValueFromProvider(IValueProvider provider, string key, bool skipValidation)
		{
			IUnvalidatedValueProvider unvalidatedValueProvider = provider as IUnvalidatedValueProvider;
			if (unvalidatedValueProvider == null)
			{
				return provider.GetValue(key);
			}
			return unvalidatedValueProvider.GetValue(key, skipValidation);
		}

		// Token: 0x06005055 RID: 20565 RVA: 0x0011532B File Offset: 0x0011352B
		protected override void InsertItem(int index, IValueProvider item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.InsertItem(index, item);
		}

		// Token: 0x06005056 RID: 20566 RVA: 0x00115343 File Offset: 0x00113543
		protected override void SetItem(int index, IValueProvider item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.SetItem(index, item);
		}
	}
}
