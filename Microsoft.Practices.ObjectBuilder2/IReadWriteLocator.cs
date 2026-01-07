using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200003C RID: 60
	public interface IReadWriteLocator : IReadableLocator, IEnumerable<KeyValuePair<object, object>>, IEnumerable
	{
		// Token: 0x060000FD RID: 253
		void Add(object key, object value);

		// Token: 0x060000FE RID: 254
		bool Remove(object key);
	}
}
