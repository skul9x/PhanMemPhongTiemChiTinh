using System;
using System.Collections;

namespace log4net.Util
{
	// Token: 0x020000ED RID: 237
	[Serializable]
	public sealed class EmptyCollection : ICollection, IEnumerable
	{
		// Token: 0x060006D7 RID: 1751 RVA: 0x00014C72 File Offset: 0x00013C72
		private EmptyCollection()
		{
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x00014C7A File Offset: 0x00013C7A
		public static EmptyCollection Instance
		{
			get
			{
				return EmptyCollection.s_instance;
			}
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00014C81 File Offset: 0x00013C81
		public void CopyTo(Array array, int index)
		{
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x00014C83 File Offset: 0x00013C83
		public bool IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x00014C86 File Offset: 0x00013C86
		public int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060006DC RID: 1756 RVA: 0x00014C89 File Offset: 0x00013C89
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00014C8C File Offset: 0x00013C8C
		public IEnumerator GetEnumerator()
		{
			return NullEnumerator.Instance;
		}

		// Token: 0x04000274 RID: 628
		private static readonly EmptyCollection s_instance = new EmptyCollection();
	}
}
