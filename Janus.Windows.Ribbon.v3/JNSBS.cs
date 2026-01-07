using System;
using System.Collections;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000D9 RID: 217
	internal class JNSBS : IComparer
	{
		// Token: 0x06000F29 RID: 3881 RVA: 0x00066918 File Offset: 0x00064B18
		internal JNSBS()
		{
		}

		// Token: 0x06000F2A RID: 3882 RVA: 0x00066920 File Offset: 0x00064B20
		public int Compare(object x, object y)
		{
			if (x == null || y == null || x == y)
			{
				return 0;
			}
			string text = this.a(x as CommandBase);
			string strB = this.a(y as CommandBase);
			return text.CompareTo(strB);
		}

		// Token: 0x06000F2B RID: 3883 RVA: 0x0006695C File Offset: 0x00064B5C
		private string a(CommandBase A_1)
		{
			string text = global::a.a("");
			if (A_1 != null)
			{
				text = A_1.Key;
				if (text.Length == 0)
				{
					text = A_1.Name;
				}
			}
			if (text == null)
			{
				text = global::a.a("");
			}
			return text;
		}
	}
}
