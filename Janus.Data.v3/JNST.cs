using System;
using System.Collections;
using System.Globalization;

namespace Janus.Data
{
	// Token: 0x02000078 RID: 120
	internal class JNST : IComparer
	{
		// Token: 0x0600084C RID: 2124 RVA: 0x0001713D File Offset: 0x0001613D
		internal JNST(CultureInfo cInfo, bool useValue)
		{
			this.a = useValue;
			this.a = cInfo;
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00017154 File Offset: 0x00016154
		public int Compare(object x, object y)
		{
			IJanusValueItem janusValueItem = x as IJanusValueItem;
			IJanusValueItem janusValueItem2 = y as IJanusValueItem;
			if (janusValueItem == null || janusValueItem2 == null)
			{
				throw new InvalidOperationException();
			}
			if (this.a)
			{
				return JNSA.a(this.a, janusValueItem.Value, janusValueItem2.Value, null, true, false);
			}
			return string.Compare(janusValueItem.Text, janusValueItem2.Text, true, this.a);
		}

		// Token: 0x04000207 RID: 519
		private bool a;

		// Token: 0x04000208 RID: 520
		private CultureInfo a;
	}
}
