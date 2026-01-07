using System;
using System.Drawing;

namespace Janus.Windows.UI.Dock.Internal
{
	// Token: 0x0200008B RID: 139
	internal class JNSU
	{
		// Token: 0x06001140 RID: 4416 RVA: 0x0006632D File Offset: 0x0006452D
		internal JNSU(TabButtonType buttonType, UIMdiChildTab mdiChild, bool useCompatibleTextRendering)
		{
			this.a = buttonType;
			this.a = mdiChild;
			this.a = ItemOrientation.Horizontal;
			this.a = Point.Empty;
			this.c = useCompatibleTextRendering;
			this.e = true;
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x0006636A File Offset: 0x0006456A
		internal bool a()
		{
			return this.b;
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x00066372 File Offset: 0x00064572
		internal bool b()
		{
			if (!this.b || this.a != TabButtonType.ChildForm)
			{
				return this.b;
			}
			return this.a.Form == this.a.Form.MdiParent.ActiveMdiChild;
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x000663AD File Offset: 0x000645AD
		internal void a(bool A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x000663B6 File Offset: 0x000645B6
		internal UIMdiChildTab a()
		{
			return this.a;
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x000663BE File Offset: 0x000645BE
		internal Point a()
		{
			return this.a;
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x000663C6 File Offset: 0x000645C6
		internal void a(Point A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x000663CF File Offset: 0x000645CF
		internal string a()
		{
			if (this.a == TabButtonType.ChildForm)
			{
				return this.a.Text;
			}
			return global::a.a("");
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x000663EF File Offset: 0x000645EF
		internal ItemOrientation a()
		{
			return this.a;
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x000663F7 File Offset: 0x000645F7
		internal void a(ItemOrientation A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600114A RID: 4426 RVA: 0x00066400 File Offset: 0x00064600
		internal bool c()
		{
			return this.d;
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x00066408 File Offset: 0x00064608
		internal void b(bool A_1)
		{
			this.d = A_1;
		}

		// Token: 0x0600114C RID: 4428 RVA: 0x00066411 File Offset: 0x00064611
		internal bool d()
		{
			return this.e;
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x00066419 File Offset: 0x00064619
		internal void c(bool A_1)
		{
			this.e = A_1;
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x00066422 File Offset: 0x00064622
		internal ButtonState a()
		{
			if (this.f)
			{
				return ButtonState.Disabled;
			}
			if (this.g)
			{
				return ButtonState.Pressed;
			}
			if (this.b())
			{
				if (this.a)
				{
					return ButtonState.Pressed;
				}
				return ButtonState.Selected;
			}
			else
			{
				if (this.a)
				{
					return ButtonState.Hot;
				}
				return ButtonState.Normal;
			}
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x00066457 File Offset: 0x00064657
		internal ButtonState b()
		{
			if (this.f)
			{
				return ButtonState.Disabled;
			}
			if (this.g)
			{
				return ButtonState.Pressed;
			}
			if (this.b)
			{
				if (this.a)
				{
					return ButtonState.Pressed;
				}
				return ButtonState.Selected;
			}
			else
			{
				if (this.a)
				{
					return ButtonState.Hot;
				}
				return ButtonState.Normal;
			}
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x0006648C File Offset: 0x0006468C
		internal int a(Graphics A_1, bool A_2, UIFormatStyle A_3, Font A_4, int A_5, ItemOrientation A_6)
		{
			if (this.a != TabButtonType.ChildForm)
			{
				return 16;
			}
			this.a = A_6;
			Font font = A_3.a(A_4);
			Size empty = Size.Empty;
			string text = this.a();
			if (text == null || text.Length == 0)
			{
				text = global::a.a("ᓀ");
			}
			JNSBW jnsbw = new JNSBW(!this.c);
			jnsbw.b(StringAlignment.Center);
			jnsbw.a(false);
			if (A_6 == ItemOrientation.Vertical)
			{
				jnsbw.d(true);
			}
			empty = new Size((int)jnsbw.a(A_1, text, font, 0).Width + 1, font.Height + 1);
			jnsbw.c();
			Size size = Size.Empty;
			if (this.e())
			{
				size = this.b();
			}
			int num = 0;
			num += size.Width + 4;
			if (size.Width > 0)
			{
				num += 4;
			}
			num += empty.Width;
			if (empty.Width > 0)
			{
				num += 4;
			}
			int num2 = empty.Height;
			if (num2 < size.Height)
			{
				num2 = size.Height;
			}
			num2 += 6;
			if (A_2)
			{
				this.a = num2;
				num2 += 2;
				this.b = -((num2 - 2) * 3 / 4) + 5;
				num += num2 - 2;
			}
			else
			{
				this.a = 0;
			}
			return num2;
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x000665E0 File Offset: 0x000647E0
		internal Size a(Graphics A_1, bool A_2, UIFormatStyle A_3, Font A_4, int A_5, ItemOrientation A_6, int A_7)
		{
			if (this.a != TabButtonType.ChildForm)
			{
				return new Size(16, 16);
			}
			this.a = A_6;
			Font font = A_3.a(A_4);
			bool flag = this.e;
			string text = this.a();
			if (text == null || text.Length == 0)
			{
				text = global::a.a("ᓀ");
			}
			Size empty = Size.Empty;
			if (flag)
			{
				JNSBW jnsbw = new JNSBW(!this.c);
				jnsbw.b(StringAlignment.Center);
				jnsbw.a(false);
				if (A_6 == ItemOrientation.Vertical)
				{
					jnsbw.d(true);
				}
				empty = new Size((int)jnsbw.a(A_1, text, font, 0).Width + 1, font.Height + 1);
				jnsbw.c();
				if (empty.Width < 15)
				{
					empty.Width = 15;
				}
			}
			Size size = Size.Empty;
			if (this.e())
			{
				size = this.b();
			}
			int num = 0;
			num += size.Width + 4;
			if (size.Width > 0)
			{
				num += 4;
			}
			num += empty.Width;
			if (empty.Width > 0)
			{
				num += 4;
			}
			int num2 = empty.Height;
			if (num2 < size.Height)
			{
				num2 = size.Height;
			}
			num2 += 6;
			if (A_7 == -1)
			{
				if (A_2)
				{
					A_7 = num2 + 2;
				}
				else
				{
					A_7 = num2;
				}
			}
			if (A_2)
			{
				this.a = A_7 - 2;
				this.b = -(this.a * 3 / 4) + 5;
				num += this.a;
			}
			else
			{
				this.a = 0;
			}
			Size result = new Size(num, A_7);
			return result;
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x00066777 File Offset: 0x00064977
		private bool e()
		{
			return this.a == TabButtonType.ChildForm && !this.a.a().a();
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x00066796 File Offset: 0x00064996
		internal Size a()
		{
			return this.a;
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x0006679E File Offset: 0x0006499E
		internal void a(Size A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001155 RID: 4437 RVA: 0x000667A7 File Offset: 0x000649A7
		internal Rectangle a()
		{
			return new Rectangle(this.a, this.a);
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x000667BC File Offset: 0x000649BC
		internal Rectangle b()
		{
			Rectangle result = new Rectangle(this.a.X + this.a, this.a.Y, this.a.Width - this.a, this.a.Height);
			return result;
		}

		// Token: 0x06001157 RID: 4439 RVA: 0x0006680B File Offset: 0x00064A0B
		internal int a()
		{
			return this.b;
		}

		// Token: 0x06001158 RID: 4440 RVA: 0x00066813 File Offset: 0x00064A13
		internal Size b()
		{
			return this.a.a();
		}

		// Token: 0x06001159 RID: 4441 RVA: 0x00066820 File Offset: 0x00064A20
		internal TabButtonType a()
		{
			return this.a;
		}

		// Token: 0x0600115A RID: 4442 RVA: 0x00066828 File Offset: 0x00064A28
		internal bool a(bool A_1, int A_2, int A_3)
		{
			return this.a(this.a(), A_1, A_2, A_3);
		}

		// Token: 0x0600115B RID: 4443 RVA: 0x0006683C File Offset: 0x00064A3C
		internal bool a(Rectangle A_1, bool A_2, int A_3, int A_4)
		{
			if (A_1.IsEmpty)
			{
				return false;
			}
			if (!A_2)
			{
				return A_1.Contains(A_3, A_4);
			}
			if (!A_1.Contains(A_3, A_4))
			{
				return false;
			}
			if (A_4 < 3)
			{
				return false;
			}
			Rectangle rectangle = A_1;
			rectangle.Y += 3;
			rectangle.Height -= 3;
			rectangle.Width = rectangle.Height;
			if (rectangle.Contains(A_3, A_4))
			{
				A_3 -= rectangle.X;
				A_4 -= rectangle.Y;
				return A_3 + A_4 > rectangle.Width;
			}
			return true;
		}

		// Token: 0x04000661 RID: 1633
		private UIMdiChildTab a;

		// Token: 0x04000662 RID: 1634
		private ItemOrientation a;

		// Token: 0x04000663 RID: 1635
		private int a;

		// Token: 0x04000664 RID: 1636
		private Point a;

		// Token: 0x04000665 RID: 1637
		internal bool a;

		// Token: 0x04000666 RID: 1638
		private bool b;

		// Token: 0x04000667 RID: 1639
		private TabButtonType a;

		// Token: 0x04000668 RID: 1640
		private bool c;

		// Token: 0x04000669 RID: 1641
		private bool d = true;

		// Token: 0x0400066A RID: 1642
		private bool e;

		// Token: 0x0400066B RID: 1643
		internal bool f;

		// Token: 0x0400066C RID: 1644
		internal bool g;

		// Token: 0x0400066D RID: 1645
		private Size a;

		// Token: 0x0400066E RID: 1646
		private int b;
	}
}
