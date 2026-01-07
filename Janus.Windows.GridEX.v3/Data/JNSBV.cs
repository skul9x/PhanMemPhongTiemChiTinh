using System;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.Data
{
	// Token: 0x020000C9 RID: 201
	internal class JNSBV
	{
		// Token: 0x0600150F RID: 5391 RVA: 0x000830B9 File Offset: 0x000812B9
		internal JNSBV()
		{
			this.a = true;
			this.b = false;
		}

		// Token: 0x06001510 RID: 5392 RVA: 0x000830CF File Offset: 0x000812CF
		internal bool a()
		{
			return this.b;
		}

		// Token: 0x06001511 RID: 5393 RVA: 0x000830D7 File Offset: 0x000812D7
		internal void a(bool A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06001512 RID: 5394 RVA: 0x000830E0 File Offset: 0x000812E0
		internal bool b()
		{
			return this.a;
		}

		// Token: 0x06001513 RID: 5395 RVA: 0x000830E8 File Offset: 0x000812E8
		internal void b(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001514 RID: 5396 RVA: 0x000830F1 File Offset: 0x000812F1
		internal JNSCH a()
		{
			return this.a;
		}

		// Token: 0x06001515 RID: 5397 RVA: 0x000830F9 File Offset: 0x000812F9
		internal void a(JNSCH A_1)
		{
			this.a = A_1;
		}

		// Token: 0x040007BE RID: 1982
		private bool a;

		// Token: 0x040007BF RID: 1983
		private bool b;

		// Token: 0x040007C0 RID: 1984
		private JNSCH a;
	}
}
