using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200003B RID: 59
	public interface IReadableLocator : IEnumerable<KeyValuePair<object, object>>, IEnumerable
	{
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000F5 RID: 245
		int Count { get; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000F6 RID: 246
		IReadableLocator ParentLocator { get; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000F7 RID: 247
		bool ReadOnly { get; }

		// Token: 0x060000F8 RID: 248
		bool Contains(object key);

		// Token: 0x060000F9 RID: 249
		IReadableLocator FindBy(Predicate<KeyValuePair<object, object>> predicate);

		// Token: 0x060000FA RID: 250
		TItem Get<TItem>();

		// Token: 0x060000FB RID: 251
		TItem Get<TItem>(object key);

		// Token: 0x060000FC RID: 252
		object Get(object key);
	}
}
