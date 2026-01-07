using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000071 RID: 113
	internal class JNSBD
	{
		// Token: 0x06000ABF RID: 2751 RVA: 0x00049CB8 File Offset: 0x00047EB8
		public JNSBD(Ribbon ribbon)
		{
			this.a = ribbon;
			this.b = new JNSC();
			this.a = new JNSC();
			this.c = new JNSC();
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00049CE8 File Offset: 0x00047EE8
		public JNSC a()
		{
			return this.d;
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00049CF0 File Offset: 0x00047EF0
		public void a(JNSC A_1)
		{
			if (this.d != A_1)
			{
				if (this.d != null)
				{
					this.d.Hot = false;
				}
				this.d = A_1;
				if (this.d != null)
				{
					this.d.Hot = true;
				}
				this.a.Invalidate(this.a);
			}
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00049D48 File Offset: 0x00047F48
		public bool a(MouseEventArgs A_1)
		{
			if (this.b.Pushed)
			{
				this.b.Pushed = false;
				if (this.b.a.Contains(A_1.X, A_1.Y))
				{
					this.a.ap();
					return true;
				}
			}
			if (this.a.Pushed)
			{
				this.a.Pushed = false;
				if (this.a.a.Contains(A_1.X, A_1.Y))
				{
					this.a.aq();
					return true;
				}
			}
			if (this.c.Pushed)
			{
				this.c.Pushed = false;
				if (this.c.a.Contains(A_1.X, A_1.Y))
				{
					this.a.ao();
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00049E24 File Offset: 0x00048024
		public bool b(MouseEventArgs A_1)
		{
			if (this.a.Contains(A_1.X, A_1.Y) && A_1.Button == MouseButtons.Left)
			{
				JNSC jnsc = this.a(A_1.X, A_1.Y);
				if (jnsc != null && jnsc.b)
				{
					jnsc.Pushed = true;
					this.a.Invalidate(this.a);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00049E90 File Offset: 0x00048090
		public string a()
		{
			if (this.a() == null)
			{
				return global::a.a("");
			}
			if (this.a() == this.a)
			{
				return this.a.BuiltInTexts[RibbonBuiltInText.Minimize];
			}
			if (this.a() == this.c)
			{
				return this.a.BuiltInTexts[RibbonBuiltInText.Close];
			}
			if (this.a() == this.b)
			{
				return this.a.BuiltInTexts[RibbonBuiltInText.Restore];
			}
			return global::a.a("");
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00049F1C File Offset: 0x0004811C
		public bool c(MouseEventArgs A_1)
		{
			if (this.a.Contains(A_1.X, A_1.Y))
			{
				JNSC jnsc = this.a(A_1.X, A_1.Y);
				if (jnsc != null && !jnsc.b)
				{
					jnsc = null;
				}
				this.a(jnsc);
				return jnsc != null;
			}
			this.a(null);
			return false;
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00049F7C File Offset: 0x0004817C
		public JNSC a(int A_1, int A_2)
		{
			Rectangle rectangle = this.b.a;
			rectangle.Inflate(1, 1);
			if (rectangle.Contains(A_1, A_2))
			{
				return this.b;
			}
			rectangle = this.c.a;
			rectangle.Inflate(1, 1);
			if (rectangle.Contains(A_1, A_2))
			{
				return this.c;
			}
			rectangle = this.a.a;
			rectangle.Inflate(1, 1);
			if (rectangle.Contains(A_1, A_2))
			{
				return this.a;
			}
			return null;
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0004A000 File Offset: 0x00048200
		public void a(Rectangle A_1, int A_2)
		{
			int y = A_1.Y;
			int num = A_1.X;
			int num2 = A_1.Width / 3;
			if (num < A_2)
			{
				num = A_2;
			}
			this.a = new Rectangle(num, y, A_1.Width, A_1.Height);
			this.a.a = new Rectangle(num, y, num2, num2);
			num += num2;
			this.b.a = new Rectangle(num, y, num2, num2);
			num += num2;
			this.c.a = new Rectangle(num, y, num2, num2);
			if (this.a.am() != null)
			{
				if (!this.a.am().ControlBox)
				{
					this.c.b = false;
					this.b.b = false;
					this.a.b = false;
					return;
				}
				this.c.b = true;
				if (!this.a.am().MinimizeBox)
				{
					this.a.b = false;
				}
				else
				{
					this.a.b = true;
				}
				this.b.b = true;
			}
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0004A114 File Offset: 0x00048314
		internal void a(Graphics A_1)
		{
			this.a(A_1, this.a);
			JNSBL.a(A_1, this.a.a, this.a.a, true, this.a.Hot, this.a.Pushed, this.a.b);
			this.a(A_1, this.b);
			JNSBL.a(A_1, this.b.a, this.a.a, true, this.b.Hot, this.b.Pushed);
			this.a(A_1, this.c);
			JNSBL.c(A_1, this.c.a, this.a.a, true, this.c.Hot, this.c.Pushed);
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x0004A1EC File Offset: 0x000483EC
		private void a(Graphics A_1, JNSC A_2)
		{
			if (A_2.Hot)
			{
				if (A_2.Pushed)
				{
					JNSBL.a(A_1, A_2.a, this.a.a, true);
					return;
				}
				JNSBL.e(A_1, A_2.a, this.a.a, true);
			}
		}

		// Token: 0x040005EB RID: 1515
		private JNSC a;

		// Token: 0x040005EC RID: 1516
		private JNSC b;

		// Token: 0x040005ED RID: 1517
		private JNSC c;

		// Token: 0x040005EE RID: 1518
		private JNSC d;

		// Token: 0x040005EF RID: 1519
		private Ribbon a;

		// Token: 0x040005F0 RID: 1520
		private Rectangle a;
	}
}
