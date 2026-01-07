using System;
using System.Collections;

namespace Aspose.Words.NS012
{
	// Token: 0x02000151 RID: 337
	internal class c0001b5 : INodeCollection
	{
		// Token: 0x06000C4F RID: 3151 RVA: 0x0003400C File Offset: 0x0003220C
		private c0001b5()
		{
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x00034020 File Offset: 0x00032220
		public int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000352 RID: 850
		public Node this[int index]
		{
			get
			{
				throw new ArgumentOutOfRangeException("index");
			}
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x00034030 File Offset: 0x00032230
		public IEnumerator GetEnumerator()
		{
			return new c0001b5.c000204();
		}

		// Token: 0x04000A64 RID: 2660
		internal static readonly c0001b5 f001e61 = new c0001b5();

		// Token: 0x02000152 RID: 338
		private class c000204 : IEnumerator
		{
			// Token: 0x17000353 RID: 851
			// (get) Token: 0x06000C55 RID: 3157 RVA: 0x00034040 File Offset: 0x00032240
			public object Current
			{
				get
				{
					throw new InvalidOperationException(string.Intern("No items in the collection."));
				}
			}

			// Token: 0x06000C56 RID: 3158 RVA: 0x00034054 File Offset: 0x00032254
			public bool MoveNext()
			{
				return false;
			}

			// Token: 0x06000C57 RID: 3159 RVA: 0x00034058 File Offset: 0x00032258
			public void Reset()
			{
			}
		}
	}
}
