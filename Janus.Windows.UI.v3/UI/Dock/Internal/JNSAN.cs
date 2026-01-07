using System;
using System.Drawing;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Dock.Internal
{
	// Token: 0x020000EE RID: 238
	internal class JNSAN
	{
		// Token: 0x060019AC RID: 6572 RVA: 0x000A4FF0 File Offset: 0x000A31F0
		internal JNSAN(UIPanelBase panel)
		{
			this.a = panel;
			this.a = panel.Text;
			this.a(panel.@as());
			this.a = ItemOrientation.Horizontal;
			this.a = Point.Empty;
			this.a = 4;
			this.b = 4;
			this.c = true;
			this.d = true;
		}

		// Token: 0x060019AD RID: 6573 RVA: 0x000A5050 File Offset: 0x000A3250
		internal UIPanelBase a()
		{
			return this.a;
		}

		// Token: 0x060019AE RID: 6574 RVA: 0x000A5058 File Offset: 0x000A3258
		internal Point a()
		{
			return this.a;
		}

		// Token: 0x060019AF RID: 6575 RVA: 0x000A5060 File Offset: 0x000A3260
		internal void a(Point A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060019B0 RID: 6576 RVA: 0x000A5069 File Offset: 0x000A3269
		internal string a()
		{
			return this.a;
		}

		// Token: 0x060019B1 RID: 6577 RVA: 0x000A5071 File Offset: 0x000A3271
		internal void a(string A_1)
		{
			if (A_1 == null)
			{
				this.a = this.a.Text;
				return;
			}
			this.a = A_1;
		}

		// Token: 0x060019B2 RID: 6578 RVA: 0x000A508F File Offset: 0x000A328F
		internal JNSH a()
		{
			return this.a;
		}

		// Token: 0x060019B3 RID: 6579 RVA: 0x000A5097 File Offset: 0x000A3297
		internal void a(JNSH A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x000A50A0 File Offset: 0x000A32A0
		internal int a()
		{
			return this.b;
		}

		// Token: 0x060019B5 RID: 6581 RVA: 0x000A50A8 File Offset: 0x000A32A8
		internal void a(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060019B6 RID: 6582 RVA: 0x000A50B1 File Offset: 0x000A32B1
		internal int b()
		{
			return this.a;
		}

		// Token: 0x060019B7 RID: 6583 RVA: 0x000A50B9 File Offset: 0x000A32B9
		internal void b(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x000A50C2 File Offset: 0x000A32C2
		internal ItemOrientation a()
		{
			return this.a;
		}

		// Token: 0x060019B9 RID: 6585 RVA: 0x000A50CA File Offset: 0x000A32CA
		internal void a(ItemOrientation A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060019BA RID: 6586 RVA: 0x000A50D3 File Offset: 0x000A32D3
		internal bool a()
		{
			return this.c;
		}

		// Token: 0x060019BB RID: 6587 RVA: 0x000A50DB File Offset: 0x000A32DB
		internal void a(bool A_1)
		{
			this.c = A_1;
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x000A50E4 File Offset: 0x000A32E4
		internal bool b()
		{
			return this.d;
		}

		// Token: 0x060019BD RID: 6589 RVA: 0x000A50EC File Offset: 0x000A32EC
		internal void b(bool A_1)
		{
			this.d = A_1;
		}

		// Token: 0x060019BE RID: 6590 RVA: 0x000A50F8 File Offset: 0x000A32F8
		internal Size a(Graphics A_1, UIFormatStyle A_2, Font A_3, int A_4, ItemOrientation A_5)
		{
			if (this.a == null || this.a.PanelManager == null)
			{
				return Size.Empty;
			}
			this.a = A_5;
			Font a_ = A_2.a(A_3);
			bool flag = this.d && this.a != null && this.a.Length != 0;
			Size empty = Size.Empty;
			if (flag)
			{
				JNSBW jnsbw = new JNSBW(!this.a.PanelManager.UseCompatibleTextRendering);
				jnsbw.b(StringAlignment.Center);
				jnsbw.a(false);
				if (A_5 == ItemOrientation.Vertical)
				{
					jnsbw.d(true);
				}
				SizeF sizeF = jnsbw.a(A_1, this.a, a_, 0);
				empty = new Size((int)sizeF.Width + 1, (int)sizeF.Height + 1);
				jnsbw.c();
			}
			Size size = Size.Empty;
			if (this.c && this.a().PanelManager != null)
			{
				if (!this.a().a())
				{
					size = this.a.PanelManager.a(this.a());
				}
				else if (!flag)
				{
					size = this.a.PanelManager.Q();
				}
			}
			Size result;
			if (this.a == ItemOrientation.Horizontal)
			{
				int num = 0;
				int num2 = 0;
				num += size.Width;
				if (size.Width > 0)
				{
					num += this.b;
					if (empty.Width == 0)
					{
						num2 = this.b;
					}
				}
				num += empty.Width;
				if (empty.Width > 0)
				{
					num += this.a;
					num2 = this.a;
				}
				num += num2;
				int num3 = empty.Height;
				if (num3 < size.Height)
				{
					num3 = size.Height;
				}
				num3 += 4;
				result = new Size(num, num3);
			}
			else
			{
				int num4 = 0;
				int num5 = 0;
				num4 += size.Height;
				if (size.Height > 0)
				{
					num4 += this.b;
					if (empty.Height == 0)
					{
						num5 = this.b;
					}
				}
				num4 += empty.Height;
				if (empty.Height > 0)
				{
					num4 += this.a;
					num5 = this.a;
				}
				num4 += num5;
				int num6 = empty.Width;
				if (num6 < size.Width)
				{
					num6 = size.Width;
				}
				num6 += 4;
				result = new Size(num6, num4);
			}
			return result;
		}

		// Token: 0x060019BF RID: 6591 RVA: 0x000A535E File Offset: 0x000A355E
		internal Size a()
		{
			return this.a;
		}

		// Token: 0x060019C0 RID: 6592 RVA: 0x000A5366 File Offset: 0x000A3566
		internal void a(Size A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060019C1 RID: 6593 RVA: 0x000A536F File Offset: 0x000A356F
		internal Rectangle a()
		{
			return new Rectangle(this.a, this.a);
		}

		// Token: 0x04000A85 RID: 2693
		private UIPanelBase a;

		// Token: 0x04000A86 RID: 2694
		private ItemOrientation a;

		// Token: 0x04000A87 RID: 2695
		private int a;

		// Token: 0x04000A88 RID: 2696
		private int b;

		// Token: 0x04000A89 RID: 2697
		private JNSH a;

		// Token: 0x04000A8A RID: 2698
		private Point a;

		// Token: 0x04000A8B RID: 2699
		private string a;

		// Token: 0x04000A8C RID: 2700
		internal bool a;

		// Token: 0x04000A8D RID: 2701
		internal bool b;

		// Token: 0x04000A8E RID: 2702
		private bool c;

		// Token: 0x04000A8F RID: 2703
		private bool d;

		// Token: 0x04000A90 RID: 2704
		private Size a;
	}
}
