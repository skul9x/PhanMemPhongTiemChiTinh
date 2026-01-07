using System;
using System.Collections.Generic;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200009B RID: 155
	internal class JNSCX
	{
		// Token: 0x06000D91 RID: 3473 RVA: 0x00059850 File Offset: 0x00057A50
		public JNSCX(CommandType commandType)
		{
			if (commandType == CommandType.ContainerControl)
			{
				commandType = CommandType.SmallButton;
			}
			this.a = commandType;
			this.a = new List<JNSD>();
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x00059871 File Offset: 0x00057A71
		public CommandType a()
		{
			return this.a;
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x00059879 File Offset: 0x00057A79
		public bool a(CommandType A_1)
		{
			if (A_1 == CommandType.ContainerControl)
			{
				A_1 = CommandType.SmallButton;
			}
			return A_1 == this.a || A_1 == CommandType.Separator;
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x00059895 File Offset: 0x00057A95
		public void a(JNSD A_1)
		{
			this.a.Add(A_1);
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x000598A4 File Offset: 0x00057AA4
		public int a()
		{
			int num = 0;
			foreach (JNSD jnsd in this.a)
			{
				num += jnsd.a.Height;
			}
			return num;
		}

		// Token: 0x040006E9 RID: 1769
		public IList<JNSD> a;

		// Token: 0x040006EA RID: 1770
		private CommandType a;
	}
}
