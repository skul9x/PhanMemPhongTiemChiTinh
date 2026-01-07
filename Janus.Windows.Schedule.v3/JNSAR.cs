using System;
using System.Collections;
using System.Reflection;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200000A RID: 10
	[DefaultMember("Item")]
	internal class JNSAR : ICollection, IEnumerable
	{
		// Token: 0x060004F0 RID: 1264 RVA: 0x00031728 File Offset: 0x0002F928
		internal JNSAR()
		{
			this.a = new ArrayList();
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x0003173B File Offset: 0x0002F93B
		public void a(JNSAY A_1)
		{
			A_1.c(this.a.Count);
			this.a.Add(A_1);
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0003175B File Offset: 0x0002F95B
		public void a()
		{
			this.a.Clear();
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00031768 File Offset: 0x0002F968
		public void a(int A_1, int A_2)
		{
			this.a.RemoveRange(A_1, A_2);
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00031777 File Offset: 0x0002F977
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00031784 File Offset: 0x0002F984
		public void CopyTo(Array array, int index)
		{
			this.a.CopyTo(array, index);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00031793 File Offset: 0x0002F993
		public IEnumerator GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x000317A0 File Offset: 0x0002F9A0
		public object SyncRoot
		{
			get
			{
				return this.a.SyncRoot;
			}
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x000317AD File Offset: 0x0002F9AD
		public bool a()
		{
			return this.a.IsReadOnly;
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x000317BA File Offset: 0x0002F9BA
		public bool IsSynchronized
		{
			get
			{
				return this.a.IsSynchronized;
			}
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x000317C7 File Offset: 0x0002F9C7
		public JNSAY a(int A_1)
		{
			return (JNSAY)this.a[A_1];
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x000317DC File Offset: 0x0002F9DC
		public JNSAY a(DateTime A_1)
		{
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				if (jnsay.a() == A_1.Date)
				{
					return jnsay;
				}
			}
			return null;
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0003184C File Offset: 0x0002FA4C
		public JNSAY a(DateTime A_1, ScheduleAppointmentOwner A_2)
		{
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				if (jnsay.a() == A_1.Date && jnsay.a() == A_2)
				{
					return jnsay;
				}
			}
			return null;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x000318C4 File Offset: 0x0002FAC4
		internal int a(JNSAY A_1, int A_2, int A_3, int A_4)
		{
			if (A_2 > A_3)
			{
				this.a.Insert(A_2, A_1);
				return A_2;
			}
			A_4 = (A_3 + A_2) / 2;
			JNSAY jnsay = (JNSAY)this.a[A_4];
			int num = jnsay.a().CompareTo(A_1.a());
			if (num == 0)
			{
				this.a.Insert(A_4, A_1);
				return -1;
			}
			if (num > 0)
			{
				return this.a(A_1, A_2, A_4 - 1, A_4);
			}
			return this.a(A_1, A_4 + 1, A_3, A_4);
		}

		// Token: 0x040001DB RID: 475
		private ArrayList a;
	}
}
