using System;
using System.Collections;
using System.Reflection;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x020000D2 RID: 210
	[DefaultMember("Item")]
	internal class JNSBW : IEnumerable
	{
		// Token: 0x0600152F RID: 5423 RVA: 0x00083ADE File Offset: 0x00081CDE
		internal JNSBW()
		{
			this.a = new ArrayList();
		}

		// Token: 0x06001530 RID: 5424 RVA: 0x00083AF1 File Offset: 0x00081CF1
		internal int a()
		{
			return this.a.Count;
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x00083AFE File Offset: 0x00081CFE
		internal JNSBX a(int A_1)
		{
			return (JNSBX)this.a[A_1];
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x00083B11 File Offset: 0x00081D11
		internal void a(JNSBX A_1)
		{
			this.a.Add(A_1);
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x00083B20 File Offset: 0x00081D20
		internal void b(JNSBX A_1)
		{
			this.a(0, A_1);
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x00083B2A File Offset: 0x00081D2A
		internal void a(int A_1, JNSBX A_2)
		{
			this.a.Insert(A_1, A_2);
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x00083B3C File Offset: 0x00081D3C
		internal void a()
		{
			foreach (object obj in this.a)
			{
				JNSBX jnsbx = (JNSBX)obj;
				jnsbx.a();
			}
			this.a.Clear();
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x00083BA0 File Offset: 0x00081DA0
		public IEnumerator GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x00083BAD File Offset: 0x00081DAD
		internal int b()
		{
			return this.a;
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x00083BB5 File Offset: 0x00081DB5
		internal void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x040007E8 RID: 2024
		private ArrayList a;

		// Token: 0x040007E9 RID: 2025
		private int a;
	}
}
