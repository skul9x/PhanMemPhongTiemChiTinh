using System;
using System.Collections.Generic;
using System.Globalization;

namespace System.Web.ModelBinding
{
	// Token: 0x0200064C RID: 1612
	public class DictionaryValueProvider<TValue> : IValueProvider
	{
		// Token: 0x06004F89 RID: 20361 RVA: 0x001142E6 File Offset: 0x001124E6
		public DictionaryValueProvider(IDictionary<string, TValue> dictionary, CultureInfo culture)
		{
			if (dictionary == null)
			{
				throw new ArgumentNullException("dictionary");
			}
			this._prefixes = new PrefixContainer(dictionary.Keys);
			this.AddValues(dictionary, culture);
		}

		// Token: 0x06004F8A RID: 20362 RVA: 0x00114328 File Offset: 0x00112528
		private void AddValues(IDictionary<string, TValue> dictionary, CultureInfo culture)
		{
			foreach (KeyValuePair<string, TValue> keyValuePair in dictionary)
			{
				object obj = keyValuePair.Value;
				string attemptedValue = Convert.ToString(obj, culture);
				this._values[keyValuePair.Key] = new ValueProviderResult(obj, attemptedValue, culture);
			}
		}

		// Token: 0x06004F8B RID: 20363 RVA: 0x00114398 File Offset: 0x00112598
		public virtual bool ContainsPrefix(string prefix)
		{
			if (prefix == null)
			{
				throw new ArgumentNullException("prefix");
			}
			return this._prefixes.ContainsPrefix(prefix);
		}

		// Token: 0x06004F8C RID: 20364 RVA: 0x001143B4 File Offset: 0x001125B4
		public virtual ValueProviderResult GetValue(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			ValueProviderResult result;
			this._values.TryGetValue(key, out result);
			return result;
		}

		// Token: 0x04002A85 RID: 10885
		private readonly PrefixContainer _prefixes;

		// Token: 0x04002A86 RID: 10886
		private readonly Dictionary<string, ValueProviderResult> _values = new Dictionary<string, ValueProviderResult>(StringComparer.OrdinalIgnoreCase);
	}
}
