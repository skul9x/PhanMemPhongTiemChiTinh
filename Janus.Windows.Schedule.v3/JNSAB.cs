using System;
using System.Collections;
using System.Reflection;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200002A RID: 42
	[DefaultMember("Item")]
	internal class JNSAB : ICollection, IEnumerable
	{
		// Token: 0x0600076D RID: 1901 RVA: 0x0004116F File Offset: 0x0003F36F
		internal JNSAB()
		{
			this.a = new ArrayList();
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x00041182 File Offset: 0x0003F382
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x0004118F File Offset: 0x0003F38F
		public void a()
		{
			this.a.Clear();
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x0004119C File Offset: 0x0003F39C
		public void a(JNSF A_1)
		{
			this.a.Add(A_1);
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x000411AB File Offset: 0x0003F3AB
		public void b(JNSF A_1)
		{
			this.a.Remove(A_1);
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x000411BC File Offset: 0x0003F3BC
		public JNSF a(DateTime A_1)
		{
			foreach (object obj in this.a)
			{
				JNSF jnsf = (JNSF)obj;
				if (jnsf.a == A_1)
				{
					return jnsf;
				}
			}
			return null;
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00041224 File Offset: 0x0003F424
		public JNSF a(DateTime A_1, ScheduleAppointmentOwner A_2)
		{
			foreach (object obj in this.a)
			{
				JNSF jnsf = (JNSF)obj;
				if (jnsf.a == A_1 && (jnsf.a() == A_2 || jnsf.a().Equals(A_2)))
				{
					return jnsf;
				}
			}
			return null;
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x000412A4 File Offset: 0x0003F4A4
		public void CopyTo(Array array, int index)
		{
			this.a.CopyTo(array, index);
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x000412B3 File Offset: 0x0003F4B3
		public bool IsSynchronized
		{
			get
			{
				return this.a.IsSynchronized;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x000412C0 File Offset: 0x0003F4C0
		public object SyncRoot
		{
			get
			{
				return this.a.SyncRoot;
			}
		}

		// Token: 0x06000777 RID: 1911 RVA: 0x000412CD File Offset: 0x0003F4CD
		public IEnumerator GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x04000345 RID: 837
		private ArrayList a;
	}
}
