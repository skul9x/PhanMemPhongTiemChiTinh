using System;
using System.Collections;
using System.Globalization;
using System.Reflection;

namespace Janus.Data
{
	// Token: 0x0200002E RID: 46
	[DefaultMember("Item")]
	internal class JNSR : CollectionBase
	{
		// Token: 0x06000593 RID: 1427 RVA: 0x00012381 File Offset: 0x00011381
		internal JNSR(CultureInfo cultureInfo)
		{
			this.a = cultureInfo;
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x00012390 File Offset: 0x00011390
		internal IComparer a()
		{
			return this.a;
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00012398 File Offset: 0x00011398
		internal void a(IComparer A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x000123A4 File Offset: 0x000113A4
		internal void a(object A_1)
		{
			if (JNSA.c(A_1))
			{
				return;
			}
			int num = this.a(A_1);
			if (num > -1)
			{
				if (num == base.Count)
				{
					base.InnerList.Add(A_1);
					return;
				}
				base.InnerList.Insert(num, A_1);
			}
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x000123EC File Offset: 0x000113EC
		internal object a(object A_1)
		{
			int num = this.a(A_1, 0, base.Count - 1);
			if (num != -1)
			{
				return this.a(num);
			}
			return null;
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x00012417 File Offset: 0x00011417
		private int a(object A_1)
		{
			if (base.Count == 0)
			{
				return 0;
			}
			return this.a(A_1, 0, base.Count - 1);
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x00012434 File Offset: 0x00011434
		private int a(object A_1, int A_2, int A_3)
		{
			if (A_3 <= A_2)
			{
				int num = this.a(A_1, this.a(A_2));
				if (num > 0)
				{
					return A_2 + 1;
				}
				if (num < 0)
				{
					return A_2;
				}
				return -1;
			}
			else if (A_3 == A_2 + 1)
			{
				int num = this.a(A_1, this.a(A_2));
				if (num > 0)
				{
					return this.a(A_1, A_3, A_3);
				}
				if (num < 0)
				{
					return A_2;
				}
				return -1;
			}
			else
			{
				int num2 = A_2 + (A_3 - A_2) / 2;
				int num = this.a(A_1, this.a(num2));
				if (num > 0)
				{
					return this.a(A_1, num2, A_3);
				}
				if (num < 0)
				{
					return this.a(A_1, A_2, num2);
				}
				return -1;
			}
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x000124C3 File Offset: 0x000114C3
		internal int a(object A_1, object A_2)
		{
			return JNSA.a(this.a, A_1, A_2, this.a, this.a, false);
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x000124DF File Offset: 0x000114DF
		internal bool a()
		{
			return this.a;
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x000124E7 File Offset: 0x000114E7
		internal void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x000124F0 File Offset: 0x000114F0
		public object a(int A_1)
		{
			return base.InnerList[A_1];
		}

		// Token: 0x0400012F RID: 303
		private CultureInfo a;

		// Token: 0x04000130 RID: 304
		private IComparer a;

		// Token: 0x04000131 RID: 305
		private bool a;
	}
}
