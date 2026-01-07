using System;
using System.Collections;
using System.Drawing;
using System.Reflection;
using Janus.Data;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x0200006F RID: 111
	[DefaultMember("Item")]
	internal class JNSK : IEnumerable
	{
		// Token: 0x0600104B RID: 4171 RVA: 0x0006A663 File Offset: 0x00068863
		internal JNSK()
		{
			this.a = new ArrayList();
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x0006A676 File Offset: 0x00068876
		internal int a()
		{
			return this.a.Count;
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x0006A683 File Offset: 0x00068883
		internal JNSM a(int A_1)
		{
			return (JNSM)this.a[A_1];
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x0006A696 File Offset: 0x00068896
		internal void a(JNSM A_1)
		{
			this.a.Add(A_1);
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x0006A6A5 File Offset: 0x000688A5
		internal void b(JNSM A_1)
		{
			this.a(0, A_1);
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x0006A6AF File Offset: 0x000688AF
		internal void a(int A_1, JNSM A_2)
		{
			this.a.Insert(A_1, A_2);
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x0006A6BE File Offset: 0x000688BE
		internal void a()
		{
			this.a(true);
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x0006A6C8 File Offset: 0x000688C8
		internal void a(bool A_1)
		{
			if (A_1)
			{
				foreach (object obj in this)
				{
					JNSM jnsm = (JNSM)obj;
					foreach (object obj2 in jnsm.a)
					{
						JNSN jnsn = (JNSN)obj2;
						jnsn.a(null);
					}
					jnsm.a.Clear();
				}
			}
			this.a.Clear();
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x0006A77C File Offset: 0x0006897C
		public IEnumerator GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x0006A789 File Offset: 0x00068989
		internal int b()
		{
			return this.a;
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x0006A791 File Offset: 0x00068991
		internal void b()
		{
			this.a.Sort(new JNSK.a());
		}

		// Token: 0x06001056 RID: 4182 RVA: 0x0006A7A4 File Offset: 0x000689A4
		internal void a(int A_1, int A_2)
		{
			int num = A_1;
			int num2 = 0;
			int num3 = 0;
			this.a = 0;
			foreach (object obj in this.a)
			{
				JNSM jnsm = (JNSM)obj;
				Point a_ = jnsm.a();
				a_.Y = num;
				jnsm.a(a_);
				num += jnsm.a;
				this.a += jnsm.a;
				if (jnsm.a != LayoutRowType.ColumnHeader && jnsm.a != LayoutRowType.Space)
				{
					num2++;
				}
				if (jnsm.a != LayoutRowType.EmptyRow && jnsm.a != LayoutRowType.Space && jnsm.a != LayoutRowType.ColumnHeader && jnsm.a().Y + jnsm.a <= A_1 + A_2)
				{
					num3++;
				}
			}
			this.b = num3;
		}

		// Token: 0x06001057 RID: 4183 RVA: 0x0006A89C File Offset: 0x00068A9C
		internal int c()
		{
			return this.b;
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x0006A8A4 File Offset: 0x00068AA4
		internal JNSM a(LayoutRowType A_1, JanusRow A_2, bool A_3)
		{
			if (A_2 == null)
			{
				return null;
			}
			foreach (object obj in this)
			{
				JNSM jnsm = (JNSM)obj;
				if (jnsm.a == A_1 && jnsm.a == A_2)
				{
					if (A_3)
					{
						this.a.Remove(jnsm);
					}
					return jnsm;
				}
			}
			return null;
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x0006A920 File Offset: 0x00068B20
		internal int a(GridEXTable A_1)
		{
			for (int i = 0; i < this.a.Count; i++)
			{
				JNSM jnsm = this.a(i);
				if (jnsm.a == LayoutRowType.ColumnHeader && jnsm.a == A_1)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x0006A960 File Offset: 0x00068B60
		internal JNSK a()
		{
			JNSK jnsk = new JNSK();
			foreach (object obj in this)
			{
				JNSM a_ = (JNSM)obj;
				jnsk.a(a_);
			}
			return jnsk;
		}

		// Token: 0x0400057B RID: 1403
		private ArrayList a;

		// Token: 0x0400057C RID: 1404
		private int a;

		// Token: 0x0400057D RID: 1405
		private int b;

		// Token: 0x02000070 RID: 112
		internal class a : IComparer
		{
			// Token: 0x0600105B RID: 4187 RVA: 0x0006A9BC File Offset: 0x00068BBC
			int IComparer.Compare(object x, object y)
			{
				JNSM jnsm = x as JNSM;
				JNSM jnsm2 = y as JNSM;
				return jnsm.a().Y.CompareTo(jnsm2.a().Y);
			}
		}
	}
}
