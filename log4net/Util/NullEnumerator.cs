using System;
using System.Collections;

namespace log4net.Util
{
	// Token: 0x020000C0 RID: 192
	public sealed class NullEnumerator : IEnumerator
	{
		// Token: 0x06000580 RID: 1408 RVA: 0x0001104C File Offset: 0x0001004C
		private NullEnumerator()
		{
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000581 RID: 1409 RVA: 0x00011054 File Offset: 0x00010054
		public static NullEnumerator Instance
		{
			get
			{
				return NullEnumerator.s_instance;
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x0001105B File Offset: 0x0001005B
		public object Current
		{
			get
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00011062 File Offset: 0x00010062
		public bool MoveNext()
		{
			return false;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00011065 File Offset: 0x00010065
		public void Reset()
		{
		}

		// Token: 0x040001F2 RID: 498
		private static readonly NullEnumerator s_instance = new NullEnumerator();
	}
}
