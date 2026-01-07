using System;
using System.Collections.Generic;
using System.Globalization;

namespace System.Web.Http.ValueProviders.Providers
{
	/// <summary>A value provider for name/value pairs.</summary>
	// Token: 0x02000113 RID: 275
	public class NameValuePairsValueProvider : IEnumerableValueProvider, IValueProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ValueProviders.Providers.NameValuePairsValueProvider" /> class.</summary>
		/// <param name="values">The name/value pairs for the provider.</param>
		/// <param name="culture">The culture used for the name/value pairs.</param>
		// Token: 0x060006BC RID: 1724 RVA: 0x00018BB4 File Offset: 0x00016DB4
		public NameValuePairsValueProvider(IEnumerable<KeyValuePair<string, string>> values, CultureInfo culture) : this(() => values, culture)
		{
			if (values == null)
			{
				throw Error.ArgumentNull("values");
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ValueProviders.Providers.NameValuePairsValueProvider" /> class, using a function delegate to provide the name/value pairs.</summary>
		/// <param name="valuesFactory">A function delegate that returns a collection of name/value pairs.</param>
		/// <param name="culture">The culture used for the name/value pairs.</param>
		// Token: 0x060006BD RID: 1725 RVA: 0x00018C2C File Offset: 0x00016E2C
		public NameValuePairsValueProvider(Func<IEnumerable<KeyValuePair<string, string>>> valuesFactory, CultureInfo culture)
		{
			NameValuePairsValueProvider <>4__this = this;
			if (valuesFactory == null)
			{
				throw Error.ArgumentNull("valuesFactory");
			}
			bool isThreadSafe = true;
			this._values = new Lazy<Dictionary<string, object>>(() => NameValuePairsValueProvider.InitializeValues(valuesFactory()), isThreadSafe);
			this._culture = culture;
			bool isThreadSafe2 = true;
			this._prefixContainer = new Lazy<PrefixContainer>(() => new PrefixContainer(this._values.Value.Keys), isThreadSafe2);
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x00018CB1 File Offset: 0x00016EB1
		internal CultureInfo Culture
		{
			get
			{
				return this._culture;
			}
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00018CBC File Offset: 0x00016EBC
		private static Dictionary<string, object> InitializeValues(IEnumerable<KeyValuePair<string, string>> nameValuePairs)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			foreach (KeyValuePair<string, string> keyValuePair in nameValuePairs)
			{
				string key = keyValuePair.Key;
				object obj;
				if (dictionary.TryGetValue(key, out obj))
				{
					List<string> list = obj as List<string>;
					if (list == null)
					{
						dictionary[key] = new List<string>
						{
							obj as string,
							keyValuePair.Value
						};
					}
					else
					{
						list.Add(keyValuePair.Value);
					}
				}
				else
				{
					dictionary[key] = keyValuePair.Value;
				}
			}
			return dictionary;
		}

		/// <summary>Determines whether the collection contains the specified prefix.</summary>
		/// <returns>true if the collection contains the specified prefix; otherwise, false.</returns>
		/// <param name="prefix">The prefix to search for.</param>
		// Token: 0x060006C0 RID: 1728 RVA: 0x00018D78 File Offset: 0x00016F78
		public virtual bool ContainsPrefix(string prefix)
		{
			return this._prefixContainer.Value.ContainsPrefix(prefix);
		}

		/// <summary>Gets the keys from a prefix.</summary>
		/// <returns>The keys.</returns>
		/// <param name="prefix">The prefix.</param>
		// Token: 0x060006C1 RID: 1729 RVA: 0x00018D8B File Offset: 0x00016F8B
		public virtual IDictionary<string, string> GetKeysFromPrefix(string prefix)
		{
			if (prefix == null)
			{
				throw Error.ArgumentNull("prefix");
			}
			return this._prefixContainer.Value.GetKeysFromPrefix(prefix);
		}

		/// <summary>Retrieves a value object using the specified key.</summary>
		/// <returns>The value object for the specified key.</returns>
		/// <param name="key">The key of the value object to retrieve.</param>
		// Token: 0x060006C2 RID: 1730 RVA: 0x00018DAC File Offset: 0x00016FAC
		public virtual ValueProviderResult GetValue(string key)
		{
			if (key == null)
			{
				throw Error.ArgumentNull("key");
			}
			object obj;
			if (this._values.Value.TryGetValue(key, out obj))
			{
				return new ValueProviderResult(obj, NameValuePairsValueProvider.GetAttemptedValue(obj), this._culture);
			}
			return null;
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00018DF0 File Offset: 0x00016FF0
		private static string GetAttemptedValue(object value)
		{
			List<string> list = value as List<string>;
			if (list == null)
			{
				return value as string;
			}
			return string.Join(",", list);
		}

		// Token: 0x04000204 RID: 516
		private readonly CultureInfo _culture;

		// Token: 0x04000205 RID: 517
		private readonly Lazy<PrefixContainer> _prefixContainer;

		// Token: 0x04000206 RID: 518
		private readonly Lazy<Dictionary<string, object>> _values;
	}
}
