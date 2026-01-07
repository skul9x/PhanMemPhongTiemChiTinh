using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x020000D6 RID: 214
	[ToolboxItem(false)]
	internal class JNSDS : Control, JNSB
	{
		// Token: 0x060015AE RID: 5550 RVA: 0x00086E00 File Offset: 0x00085000
		public JNSDS()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
			this.a = new ControlStyle(this);
			this.a.b(SystemColors.ControlDark);
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x00086E37 File Offset: 0x00085037
		public ControlStyle a()
		{
			return this.a;
		}

		// Token: 0x060015B0 RID: 5552 RVA: 0x00086E3F File Offset: 0x0008503F
		void JNSB.OnControlStyleChanged()
		{
			base.Invalidate();
		}

		// Token: 0x060015B1 RID: 5553 RVA: 0x00086E47 File Offset: 0x00085047
		JNSDD JNSB.GetDrawingStyle(GridStyleArea styleArea)
		{
			return new JNSDD(null, true);
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x060015B2 RID: 5554 RVA: 0x00086E50 File Offset: 0x00085050
		Font JNSB.ControlStyleFont
		{
			get
			{
				return this.Font;
			}
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x00086E58 File Offset: 0x00085058
		ImageList JNSB.GetImageList()
		{
			return null;
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x060015B4 RID: 5556 RVA: 0x00086E5B File Offset: 0x0008505B
		bool JNSB.IsRightToLeft
		{
			get
			{
				return this.RightToLeft == RightToLeft.Yes;
			}
		}

		// Token: 0x060015B5 RID: 5557 RVA: 0x00086E66 File Offset: 0x00085066
		public object[] b()
		{
			return this.a;
		}

		// Token: 0x060015B6 RID: 5558 RVA: 0x00086E70 File Offset: 0x00085070
		public void a(object[] A_1)
		{
			this.a = A_1;
			base.Invalidate();
			if (this.a == -1)
			{
				this.a = 0;
			}
			if (this.a != null)
			{
				if (this.a > this.a.Length - 1)
				{
					this.a = this.a.Length - 1;
					return;
				}
			}
			else
			{
				this.a = -1;
			}
		}

		// Token: 0x060015B7 RID: 5559 RVA: 0x00086ECC File Offset: 0x000850CC
		public int c()
		{
			return this.a;
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x00086ED4 File Offset: 0x000850D4
		public void a(int A_1)
		{
			if (this.a < -1 || (this.a != null && this.a > this.a.Length - 1))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (this.a != A_1)
			{
				this.a = A_1;
				this.OnSelectedIndexChanged(EventArgs.Empty);
				base.Invalidate();
			}
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x00086F2B File Offset: 0x0008512B
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x060015BA RID: 5562 RVA: 0x00086F44 File Offset: 0x00085144
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x060015BB RID: 5563 RVA: 0x00086F5D File Offset: 0x0008515D
		protected virtual void OnSelectedIndexChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x060015BC RID: 5564 RVA: 0x00086F74 File Offset: 0x00085174
		public object d()
		{
			if (this.a == -1)
			{
				return null;
			}
			return this.a[this.a];
		}

		// Token: 0x060015BD RID: 5565 RVA: 0x00086F90 File Offset: 0x00085190
		public void a(object A_1)
		{
			if (A_1 == null)
			{
				this.a = -1;
				return;
			}
			if (this.a != null)
			{
				for (int i = 0; i < this.a.Length; i++)
				{
					if (JNSDI.a(this.a[i], A_1, null, true) == 0)
					{
						this.a = i;
						return;
					}
				}
			}
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x00086FE0 File Offset: 0x000851E0
		protected override void OnPaint(PaintEventArgs e)
		{
			this.a.a(e.Graphics, base.ClientRectangle, this.b, this.c);
			Rectangle clientRectangle = base.ClientRectangle;
			Rectangle a_ = new Rectangle(clientRectangle.Right - 10, clientRectangle.Top, 10, clientRectangle.Height);
			this.a.a(e.Graphics, a_, 1, this.c, base.Enabled);
			clientRectangle.Inflate(-2, -2);
			clientRectangle.Width -= 6;
			if (this.d() != null)
			{
				Color a_2;
				if (base.Enabled)
				{
					a_2 = this.ForeColor;
				}
				else
				{
					a_2 = SystemColors.GrayText;
				}
				JNSCC jnscc = new JNSCC(true);
				jnscc.a(e.Graphics, JNSDI.a(this.d()), clientRectangle, this.Font, a_2);
				jnscc.c();
			}
		}

		// Token: 0x060015BF RID: 5567 RVA: 0x000870BC File Offset: 0x000852BC
		public bool e()
		{
			return this.a;
		}

		// Token: 0x060015C0 RID: 5568 RVA: 0x000870C4 File Offset: 0x000852C4
		public void a(bool A_1)
		{
			this.a = A_1;
			base.Invalidate();
		}

		// Token: 0x060015C1 RID: 5569 RVA: 0x000870D3 File Offset: 0x000852D3
		private bool f()
		{
			return this.b;
		}

		// Token: 0x060015C2 RID: 5570 RVA: 0x000870DB File Offset: 0x000852DB
		private void b(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x060015C3 RID: 5571 RVA: 0x000870F3 File Offset: 0x000852F3
		private bool g()
		{
			return this.c;
		}

		// Token: 0x060015C4 RID: 5572 RVA: 0x000870FB File Offset: 0x000852FB
		private void c(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x060015C5 RID: 5573 RVA: 0x00087114 File Offset: 0x00085314
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (e.Button == MouseButtons.Left)
			{
				Control nextControl = base.GetNextControl(this, true);
				if (nextControl != null)
				{
					JNSDI.a(nextControl);
				}
				if (this.a != null)
				{
					ContextMenu contextMenu = new ContextMenu();
					for (int i = 0; i < this.a.Length; i++)
					{
						MenuItem menuItem = new MenuItem(JNSDI.a(this.a[i]), new EventHandler(this.a));
						if (i == this.a)
						{
							menuItem.Checked = true;
						}
						contextMenu.MenuItems.Add(menuItem);
					}
					contextMenu.Show(this, new Point(0, base.Height));
				}
			}
		}

		// Token: 0x060015C6 RID: 5574 RVA: 0x000871BA File Offset: 0x000853BA
		private void a(object A_1, EventArgs A_2)
		{
			this.a(((MenuItem)A_1).Index);
		}

		// Token: 0x060015C7 RID: 5575 RVA: 0x000871D0 File Offset: 0x000853D0
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (e.Button == MouseButtons.Left)
			{
				this.c(base.ClientRectangle.Contains(e.X, e.Y));
				return;
			}
			if (e.Button == MouseButtons.None)
			{
				this.b(base.ClientRectangle.Contains(e.X, e.Y));
			}
		}

		// Token: 0x060015C8 RID: 5576 RVA: 0x0008723A File Offset: 0x0008543A
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.c)
			{
				this.c(false);
			}
		}

		// Token: 0x060015C9 RID: 5577 RVA: 0x00087252 File Offset: 0x00085452
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.b(false);
		}

		// Token: 0x04000814 RID: 2068
		private ControlStyle a;

		// Token: 0x04000815 RID: 2069
		private object[] a;

		// Token: 0x04000816 RID: 2070
		private int a = -1;

		// Token: 0x04000817 RID: 2071
		private EventHandler a;

		// Token: 0x04000818 RID: 2072
		private bool a;

		// Token: 0x04000819 RID: 2073
		private bool b;

		// Token: 0x0400081A RID: 2074
		private bool c;
	}
}
