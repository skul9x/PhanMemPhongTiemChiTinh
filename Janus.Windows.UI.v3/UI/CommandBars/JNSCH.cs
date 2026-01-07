using System;
using System.Collections;
using System.Globalization;
using System.Reflection;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x020000BF RID: 191
	[DefaultMember("Item")]
	internal class JNSCH : CollectionBase
	{
		// Token: 0x06001705 RID: 5893 RVA: 0x00094EE4 File Offset: 0x000930E4
		internal JNSCH(UICommandManager commandManager)
		{
			this.a = commandManager;
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x00094EF3 File Offset: 0x000930F3
		public void a(JNSAV A_1)
		{
			base.List.Add(A_1);
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x00094F02 File Offset: 0x00093102
		public void b(JNSAV A_1)
		{
			if (base.List.Contains(A_1))
			{
				base.List.Remove(A_1);
			}
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x00094F20 File Offset: 0x00093120
		public JNSAV a(string A_1)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in this)
			{
				JNSAV jnsav = (JNSAV)obj;
				if (string.Compare(jnsav.e(), A_1, true, invariantCulture) == 0)
				{
					return jnsav;
				}
			}
			return null;
		}

		// Token: 0x040008EB RID: 2283
		private UICommandManager a;
	}
}
