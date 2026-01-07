using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000038 RID: 56
	internal class JNSQ
	{
		// Token: 0x060006F3 RID: 1779 RVA: 0x0002D343 File Offset: 0x0002B543
		public JNSQ(Control owner, int arrowDirection)
		{
			if (owner == null)
			{
				throw new ArgumentNullException();
			}
			this.a = owner;
			this.a = arrowDirection;
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x0002D369 File Offset: 0x0002B569
		private void a()
		{
			if (this.a != null && this.a.Width > 0)
			{
				this.a.Invalidate(this.a);
			}
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0002D392 File Offset: 0x0002B592
		public bool a()
		{
			return this.a;
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0002D39A File Offset: 0x0002B59A
		public void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a();
			}
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0002D3B2 File Offset: 0x0002B5B2
		public bool b()
		{
			return this.b;
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0002D3BA File Offset: 0x0002B5BA
		public void b(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.a();
			}
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0002D3D2 File Offset: 0x0002B5D2
		public bool c()
		{
			return this.c;
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0002D3DA File Offset: 0x0002B5DA
		public void c(bool A_1)
		{
			this.c = A_1;
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0002D3E4 File Offset: 0x0002B5E4
		public void a(Graphics A_1, ScrollBarStyle A_2, bool A_3)
		{
			A_2.a(A_1, this.a, this.b, this.a);
			if (this.a != 0)
			{
				Rectangle a_ = this.a;
				if (this.b != 0)
				{
					a_.Height = this.b;
				}
				A_2.b(A_1, a_, this.a, this.a, this.b, A_3);
			}
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0002D44C File Offset: 0x0002B64C
		public void a(Graphics A_1, string A_2, Font A_3, ScrollBarStyle A_4, bool A_5)
		{
			Rectangle r = A_4.a(A_1, this.a, this.b, this.a);
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			stringFormat.FormatFlags = StringFormatFlags.NoClip;
			if (A_5)
			{
				stringFormat.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
			}
			A_1.DrawString(A_2, A_3, A_4.a(), r, stringFormat);
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0002D4BB File Offset: 0x0002B6BB
		public bool a(int A_1, int A_2)
		{
			return this.a.Width != 0 && this.a.Contains(A_1, A_2);
		}

		// Token: 0x040002ED RID: 749
		private int a;

		// Token: 0x040002EE RID: 750
		private Control a;

		// Token: 0x040002EF RID: 751
		public Rectangle a;

		// Token: 0x040002F0 RID: 752
		private bool a;

		// Token: 0x040002F1 RID: 753
		private bool b;

		// Token: 0x040002F2 RID: 754
		private bool c = true;

		// Token: 0x040002F3 RID: 755
		internal int b;
	}
}
