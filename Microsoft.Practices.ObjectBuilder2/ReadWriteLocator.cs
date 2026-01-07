using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200003E RID: 62
	public abstract class ReadWriteLocator : ReadableLocator, IReadWriteLocator, IReadableLocator, IEnumerable<KeyValuePair<object, object>>, IEnumerable
	{
		// Token: 0x0600010C RID: 268 RVA: 0x00004495 File Offset: 0x00003495
		protected ReadWriteLocator()
		{
		}

		// Token: 0x0600010D RID: 269 RVA: 0x0000449D File Offset: 0x0000349D
		protected ReadWriteLocator(IReadableLocator parentLocator) : base(parentLocator)
		{
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600010E RID: 270 RVA: 0x000044A6 File Offset: 0x000034A6
		public override bool ReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600010F RID: 271
		public abstract void Add(object key, object value);

		// Token: 0x06000110 RID: 272
		public abstract bool Remove(object key);
	}
}
