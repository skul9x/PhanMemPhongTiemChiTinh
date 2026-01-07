using System;
using System.Collections;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x0200016D RID: 365
	internal class JNSCB : IComparer
	{
		// Token: 0x06001DC2 RID: 7618 RVA: 0x000B9BDD File Offset: 0x000B7DDD
		internal JNSCB(bool horizontal)
		{
			this.a = horizontal;
		}

		// Token: 0x06001DC3 RID: 7619 RVA: 0x000B9BF4 File Offset: 0x000B7DF4
		public int Compare(object x, object y)
		{
			if (!(x is UICommandBar) || !(y is UICommandBar))
			{
				throw new InvalidOperationException();
			}
			int num = ((UICommandBar)x).e;
			int value = ((UICommandBar)y).e;
			int num2 = num.CompareTo(value);
			if (num2 != 0)
			{
				return num2;
			}
			if (this.a)
			{
				num = ((UICommandBar)x).ai().X;
				value = ((UICommandBar)y).ai().X;
				num2 = num.CompareTo(value);
				if (num2 == 0)
				{
					num = ((UICommandBar)x).Location.X;
					value = ((UICommandBar)y).Location.X;
					num2 = num.CompareTo(value);
				}
			}
			else
			{
				num = ((UICommandBar)x).ai().Y;
				value = ((UICommandBar)y).ai().Y;
				num2 = num.CompareTo(value);
				if (num2 == 0)
				{
					num = ((UICommandBar)x).Location.Y;
					value = ((UICommandBar)y).Location.Y;
					num2 = num.CompareTo(value);
				}
			}
			return num2;
		}

		// Token: 0x04000CBE RID: 3262
		public bool a = true;
	}
}
