using System;
using System.Data;

namespace Janus.Data
{
	// Token: 0x02000073 RID: 115
	internal class JNSM : IComparable
	{
		// Token: 0x0600083E RID: 2110 RVA: 0x0001706F File Offset: 0x0001606F
		internal JNSM(int index, JNSP dataViewManager)
		{
			this.a = dataViewManager;
			this.a = index;
			this.a = this.a().Row;
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00017096 File Offset: 0x00016096
		internal DataRow a()
		{
			return this.a;
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x0001709E File Offset: 0x0001609E
		internal JNSN a()
		{
			return this.a;
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x000170A6 File Offset: 0x000160A6
		internal void a(JNSN A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x000170AF File Offset: 0x000160AF
		internal int a()
		{
			return this.a;
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x000170B7 File Offset: 0x000160B7
		internal void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x000170C0 File Offset: 0x000160C0
		internal DataRowView a()
		{
			return this.a.a(this);
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x000170D0 File Offset: 0x000160D0
		internal void a()
		{
			DataRowView dataRowView = this.a();
			dataRowView.Delete();
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x000170EA File Offset: 0x000160EA
		internal void b()
		{
			if (this.a != null)
			{
				this.a.c(this);
			}
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00017100 File Offset: 0x00016100
		internal void c()
		{
			this.a = null;
			this.a = null;
			this.a = -1;
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00017118 File Offset: 0x00016118
		int IComparable.CompareTo(object obj)
		{
			JNSM jnsm = (JNSM)obj;
			return this.a.CompareTo(jnsm.a);
		}

		// Token: 0x040001E8 RID: 488
		private DataRow a;

		// Token: 0x040001E9 RID: 489
		private int a;

		// Token: 0x040001EA RID: 490
		private JNSP a;

		// Token: 0x040001EB RID: 491
		private JNSN a;
	}
}
