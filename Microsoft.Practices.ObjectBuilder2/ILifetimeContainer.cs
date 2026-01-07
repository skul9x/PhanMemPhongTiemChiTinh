using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000039 RID: 57
	public interface ILifetimeContainer : IEnumerable<object>, IEnumerable, IDisposable
	{
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000E8 RID: 232
		int Count { get; }

		// Token: 0x060000E9 RID: 233
		void Add(object item);

		// Token: 0x060000EA RID: 234
		bool Contains(object item);

		// Token: 0x060000EB RID: 235
		void Remove(object item);
	}
}
