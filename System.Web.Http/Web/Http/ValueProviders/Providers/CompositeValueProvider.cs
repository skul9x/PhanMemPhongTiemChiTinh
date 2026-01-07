using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Web.Http.ValueProviders.Providers
{
	/// <summary>Represents a value provider whose values come from a list of value providers that implements the <see cref="T:System.Collections.IEnumerable" /> interface.</summary>
	// Token: 0x02000110 RID: 272
	public class CompositeValueProvider : Collection<IValueProvider>, IEnumerableValueProvider, IValueProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ValueProviders.Providers.CompositeValueProvider" /> class.</summary>
		// Token: 0x060006AF RID: 1711 RVA: 0x00018995 File Offset: 0x00016B95
		public CompositeValueProvider()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ValueProviders.Providers.CompositeValueProvider" /> class.</summary>
		/// <param name="list">The list of value providers.</param>
		// Token: 0x060006B0 RID: 1712 RVA: 0x0001899D File Offset: 0x00016B9D
		public CompositeValueProvider(IList<IValueProvider> list) : base(list)
		{
		}

		/// <summary>Determines whether the collection contains the specified <paramref name="prefix" />.</summary>
		/// <returns>true if the collection contains the specified <paramref name="prefix" />; otherwise, false.</returns>
		/// <param name="prefix">The prefix to search for.</param>
		// Token: 0x060006B1 RID: 1713 RVA: 0x000189A8 File Offset: 0x00016BA8
		public virtual bool ContainsPrefix(string prefix)
		{
			foreach (IValueProvider valueProvider in this)
			{
				if (valueProvider.ContainsPrefix(prefix))
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Retrieves a value object using the specified <paramref name="key" />.</summary>
		/// <returns>The value object for the specified <paramref name="key" />.</returns>
		/// <param name="key">The key of the value object to retrieve.</param>
		// Token: 0x060006B2 RID: 1714 RVA: 0x000189FC File Offset: 0x00016BFC
		public virtual ValueProviderResult GetValue(string key)
		{
			foreach (IValueProvider valueProvider in this)
			{
				ValueProviderResult value = valueProvider.GetValue(key);
				if (value != null)
				{
					return value;
				}
			}
			return null;
		}

		/// <summary>Retrieves the keys from the specified <paramref name="prefix" />.</summary>
		/// <returns>The keys from the specified <paramref name="prefix" />.</returns>
		/// <param name="prefix">The prefix from which keys are retrieved.</param>
		// Token: 0x060006B3 RID: 1715 RVA: 0x00018A50 File Offset: 0x00016C50
		public virtual IDictionary<string, string> GetKeysFromPrefix(string prefix)
		{
			foreach (IValueProvider provider in this)
			{
				IDictionary<string, string> keysFromPrefixFromProvider = CompositeValueProvider.GetKeysFromPrefixFromProvider(provider, prefix);
				if (keysFromPrefixFromProvider != null && keysFromPrefixFromProvider.Count > 0)
				{
					return keysFromPrefixFromProvider;
				}
			}
			return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00018AB8 File Offset: 0x00016CB8
		internal static IDictionary<string, string> GetKeysFromPrefixFromProvider(IValueProvider provider, string prefix)
		{
			IEnumerableValueProvider enumerableValueProvider = provider as IEnumerableValueProvider;
			if (enumerableValueProvider == null)
			{
				return null;
			}
			return enumerableValueProvider.GetKeysFromPrefix(prefix);
		}

		/// <summary>Inserts an element into the collection at the specified index.</summary>
		/// <param name="index">The zero-based index at which <paramref name="item" /> should be inserted.</param>
		/// <param name="item">The object to insert.</param>
		// Token: 0x060006B5 RID: 1717 RVA: 0x00018AD8 File Offset: 0x00016CD8
		protected override void InsertItem(int index, IValueProvider item)
		{
			if (item == null)
			{
				throw Error.ArgumentNull("item");
			}
			base.InsertItem(index, item);
		}

		/// <summary>Replaces the element at the specified index.</summary>
		/// <param name="index">The zero-based index of the element to replace.</param>
		/// <param name="item">The new value for the element at the specified index.</param>
		// Token: 0x060006B6 RID: 1718 RVA: 0x00018AF0 File Offset: 0x00016CF0
		protected override void SetItem(int index, IValueProvider item)
		{
			if (item == null)
			{
				throw Error.ArgumentNull("item");
			}
			base.SetItem(index, item);
		}
	}
}
