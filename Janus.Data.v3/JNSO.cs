using System;
using System.Collections;
using System.Reflection;

namespace Janus.Data
{
	// Token: 0x02000046 RID: 70
	[DefaultMember("Item")]
	internal class JNSO
	{
		// Token: 0x06000612 RID: 1554 RVA: 0x00012E79 File Offset: 0x00011E79
		internal JNSO()
		{
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00012E81 File Offset: 0x00011E81
		internal bool a()
		{
			return this.a == null || this.a.Count == 0;
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00012E9B File Offset: 0x00011E9B
		internal void a(JanusFieldBase A_1)
		{
			if (this.a != null && this.a.ContainsKey(A_1))
			{
				this.a.Remove(A_1);
			}
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00012EBF File Offset: 0x00011EBF
		internal object a(JanusFieldBase A_1)
		{
			if (this.a == null)
			{
				return null;
			}
			return this.a[A_1];
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00012ED8 File Offset: 0x00011ED8
		internal void a(JanusFieldBase A_1, object A_2)
		{
			if (this.a == null)
			{
				if (A_2 != null)
				{
					this.a = new Hashtable();
					this.a.Add(A_1, A_2);
					return;
				}
			}
			else
			{
				if (this.a.ContainsKey(A_1))
				{
					this.a[A_1] = A_2;
					return;
				}
				this.a.Add(A_1, A_2);
			}
		}

		// Token: 0x04000177 RID: 375
		private Hashtable a;
	}
}
