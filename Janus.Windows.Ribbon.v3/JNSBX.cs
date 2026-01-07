using System;
using System.Collections;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200008E RID: 142
	internal class JNSBX : IComparer
	{
		// Token: 0x06000C7C RID: 3196 RVA: 0x000520A3 File Offset: 0x000502A3
		internal JNSBX(IList commands)
		{
			this.a = commands;
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x000520B4 File Offset: 0x000502B4
		public int Compare(object x, object y)
		{
			if (x == null || y == null || x == y)
			{
				return 0;
			}
			CommandBase commandBase = (CommandBase)x;
			CommandBase commandBase2 = (CommandBase)y;
			int num = commandBase.i().CompareTo(commandBase2.i());
			if (num == 0)
			{
				int num2 = this.a.IndexOf(commandBase);
				int value = this.a.IndexOf(commandBase2);
				num = num2.CompareTo(value);
			}
			return num;
		}

		// Token: 0x0400065D RID: 1629
		private IList a;
	}
}
