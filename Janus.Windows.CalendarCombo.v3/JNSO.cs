using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000023 RID: 35
	internal class JNSO
	{
		// Token: 0x0600032B RID: 811 RVA: 0x00012180 File Offset: 0x00010380
		public JNSO(Control owner, int arrowDirection)
		{
			if (owner == null)
			{
				throw new ArgumentNullException();
			}
			this.a = owner;
			this.a = arrowDirection;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x000121A6 File Offset: 0x000103A6
		private void a()
		{
			if (this.a != null && this.a.Width > 0)
			{
				this.a.Invalidate();
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x000121C9 File Offset: 0x000103C9
		public bool a()
		{
			return this.a;
		}

		// Token: 0x0600032E RID: 814 RVA: 0x000121D1 File Offset: 0x000103D1
		public void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a();
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x000121E9 File Offset: 0x000103E9
		public bool b()
		{
			return this.b;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x000121F1 File Offset: 0x000103F1
		public void b(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.a();
			}
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00012209 File Offset: 0x00010409
		public bool c()
		{
			return this.c;
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00012211 File Offset: 0x00010411
		public void c(bool A_1)
		{
			this.c = A_1;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0001221C File Offset: 0x0001041C
		public void a(Graphics A_1, ControlStyle A_2, bool A_3, bool A_4, bool A_5, bool A_6, Pen A_7, bool A_8, bool A_9)
		{
			if (!A_9 || A_3)
			{
				A_4 = (A_4 || this.b);
				A_5 = (A_5 || this.a);
				if (A_6)
				{
					Rectangle a_ = this.a;
					if (A_8)
					{
						a_.Inflate(1, 1);
					}
					A_2.a(A_1, a_, A_4, A_5, A_9);
					if (A_4 || A_5)
					{
						JNSN.a(A_1, A_2.b(), a_);
					}
					else
					{
						JNSN.a(A_1, A_7, a_);
					}
				}
				else
				{
					A_2.a(A_1, this.a, this.b, this.a, A_9);
				}
			}
			if (this.a != 0)
			{
				Rectangle a_2 = this.a;
				if (this.b != 0)
				{
					a_2.Height = this.b;
				}
				A_2.a(A_1, a_2, this.a, this.a, this.b, A_3);
			}
		}

		// Token: 0x06000334 RID: 820 RVA: 0x000122F8 File Offset: 0x000104F8
		public void a(Graphics A_1, string A_2, Font A_3, ControlStyle A_4, RightToLeft A_5, bool A_6)
		{
			Rectangle a_ = A_4.a(A_1, this.a, this.b, this.a, false);
			JNSQ jnsq = new JNSQ(A_6);
			jnsq.a(StringAlignment.Center);
			jnsq.a(A_5);
			jnsq.a(A_1, A_2, a_, A_3, A_4.ControlTextColor);
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00012349 File Offset: 0x00010549
		public bool a(int A_1, int A_2)
		{
			return this.a.Width != 0 && this.a.Contains(A_1, A_2);
		}

		// Token: 0x04000167 RID: 359
		private int a;

		// Token: 0x04000168 RID: 360
		private Control a;

		// Token: 0x04000169 RID: 361
		public Rectangle a;

		// Token: 0x0400016A RID: 362
		private bool a;

		// Token: 0x0400016B RID: 363
		private bool b;

		// Token: 0x0400016C RID: 364
		private bool c = true;

		// Token: 0x0400016D RID: 365
		internal int b;
	}
}
