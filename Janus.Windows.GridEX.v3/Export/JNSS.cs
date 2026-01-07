using System;
using System.Collections;

namespace Janus.Windows.GridEX.Export
{
	// Token: 0x020000AF RID: 175
	internal class JNSS
	{
		// Token: 0x06001389 RID: 5001 RVA: 0x0007B645 File Offset: 0x00079845
		public JNSS()
		{
			this.a = new ArrayList();
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x0007B658 File Offset: 0x00079858
		public string a(JNSBJ A_1)
		{
			if (A_1.b())
			{
				return null;
			}
			foreach (object obj in this.a)
			{
				JNSBJ jnsbj = (JNSBJ)obj;
				if (jnsbj.a(A_1))
				{
					return jnsbj.b();
				}
			}
			if (A_1.b() == null)
			{
				A_1.b(global::a.a("ᓜ") + (this.a.Count + 1));
			}
			this.a.Add(A_1);
			return A_1.b();
		}

		// Token: 0x0600138B RID: 5003 RVA: 0x0007B70C File Offset: 0x0007990C
		public ArrayList a()
		{
			return this.a;
		}

		// Token: 0x040006DA RID: 1754
		private ArrayList a;
	}
}
