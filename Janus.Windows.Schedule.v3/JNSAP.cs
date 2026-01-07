using System;
using System.Collections;
using System.Reflection;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200000B RID: 11
	[DefaultMember("Item")]
	internal class JNSAP : ICollection, IEnumerable
	{
		// Token: 0x060004FE RID: 1278 RVA: 0x00031947 File Offset: 0x0002FB47
		internal JNSAP()
		{
			this.a = new ArrayList();
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0003195A File Offset: 0x0002FB5A
		public void a(JNSBC A_1)
		{
			this.a.Add(A_1);
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00031969 File Offset: 0x0002FB69
		public void a()
		{
			this.a.Clear();
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x00031976 File Offset: 0x0002FB76
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00031983 File Offset: 0x0002FB83
		public void CopyTo(Array array, int index)
		{
			this.a.CopyTo(array, index);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00031992 File Offset: 0x0002FB92
		public IEnumerator GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x0003199F File Offset: 0x0002FB9F
		public object SyncRoot
		{
			get
			{
				return this.a.SyncRoot;
			}
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x000319AC File Offset: 0x0002FBAC
		public bool a()
		{
			return this.a.IsReadOnly;
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x000319B9 File Offset: 0x0002FBB9
		public bool IsSynchronized
		{
			get
			{
				return this.a.IsSynchronized;
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x000319C6 File Offset: 0x0002FBC6
		public JNSBC a(int A_1)
		{
			return (JNSBC)this.a[A_1];
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x000319DC File Offset: 0x0002FBDC
		public void b()
		{
			JNSJ comparer = new JNSJ();
			this.a.Sort(comparer);
		}

		// Token: 0x040001DC RID: 476
		private ArrayList a;
	}
}
