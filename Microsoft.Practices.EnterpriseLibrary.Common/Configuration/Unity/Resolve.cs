using System;
using System.Collections.Generic;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Unity
{
	// Token: 0x020000B6 RID: 182
	public static class Resolve
	{
		// Token: 0x060003F7 RID: 1015 RVA: 0x0000B758 File Offset: 0x0000A758
		public static T Reference<T>(string key)
		{
			return default(T);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0000B770 File Offset: 0x0000A770
		public static T OptionalReference<T>(string key)
		{
			return default(T);
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0000B788 File Offset: 0x0000A788
		public static TCollection ReferenceCollection<TCollection, T>(IEnumerable<string> keys) where TCollection : ICollection<T>, new()
		{
			return default(TCollection);
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x0000B7A0 File Offset: 0x0000A7A0
		public static TDictionary ReferenceDictionary<TDictionary, T, TKey>(IEnumerable<KeyValuePair<string, TKey>> keys) where TDictionary : IDictionary<TKey, T>, new()
		{
			return default(TDictionary);
		}
	}
}
