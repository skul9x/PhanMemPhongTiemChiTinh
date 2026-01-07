using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.Schedule.EditControls
{
	// Token: 0x02000073 RID: 115
	[ToolboxItem(false)]
	internal class JNSAF : Control, JNSAE
	{
		// Token: 0x06000AE1 RID: 2785 RVA: 0x00054850 File Offset: 0x00052A50
		internal JNSAF()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
			this.a = new ScrollBarStyle();
		}

		// Token: 0x06000AE2 RID: 2786 RVA: 0x00054876 File Offset: 0x00052A76
		public ScrollBarStyle a()
		{
			return this.a;
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x0005487E File Offset: 0x00052A7E
		Pen JNSAE.FlatBorderPen
		{
			get
			{
				return SystemPens.ControlDark;
			}
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x00054885 File Offset: 0x00052A85
		void JNSAE.OnControlStyleChanged()
		{
			base.Invalidate();
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x0005488D File Offset: 0x00052A8D
		public object[] b()
		{
			return this.a;
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x00054898 File Offset: 0x00052A98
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

		// Token: 0x06000AE7 RID: 2791 RVA: 0x000548F4 File Offset: 0x00052AF4
		public int c()
		{
			return this.a;
		}

		// Token: 0x06000AE8 RID: 2792 RVA: 0x000548FC File Offset: 0x00052AFC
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

		// Token: 0x06000AE9 RID: 2793 RVA: 0x00054953 File Offset: 0x00052B53
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000AEA RID: 2794 RVA: 0x0005496C File Offset: 0x00052B6C
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x00054985 File Offset: 0x00052B85
		protected virtual void OnSelectedIndexChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0005499C File Offset: 0x00052B9C
		public object d()
		{
			if (this.a == -1)
			{
				return null;
			}
			return this.a[this.a];
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x000549B8 File Offset: 0x00052BB8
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
					if (JNSW.a(this.a[i], A_1, null) == 0)
					{
						this.a = i;
						return;
					}
				}
			}
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x00054A04 File Offset: 0x00052C04
		protected override void OnPaint(PaintEventArgs e)
		{
			this.a.a(e.Graphics, base.ClientRectangle, this.b, this.c);
			Rectangle clientRectangle = base.ClientRectangle;
			Rectangle a_ = new Rectangle(clientRectangle.Right - 10, clientRectangle.Top, 10, clientRectangle.Height);
			this.a.a(e.Graphics, a_, 1, this.c, this.b, base.Enabled);
			clientRectangle.Inflate(-2, -2);
			clientRectangle.Width -= 6;
			if (this.d() != null)
			{
				Brush brush;
				if (base.Enabled)
				{
					brush = new SolidBrush(this.ForeColor);
				}
				else
				{
					brush = new SolidBrush(SystemColors.GrayText);
				}
				StringFormat stringFormat = new StringFormat();
				stringFormat.LineAlignment = StringAlignment.Center;
				stringFormat.FormatFlags = StringFormatFlags.NoWrap;
				e.Graphics.DrawString(this.d().ToString(), this.Font, brush, clientRectangle, stringFormat);
				brush.Dispose();
			}
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x00054B06 File Offset: 0x00052D06
		public bool e()
		{
			return this.a;
		}

		// Token: 0x06000AF0 RID: 2800 RVA: 0x00054B0E File Offset: 0x00052D0E
		public void a(bool A_1)
		{
			this.a = A_1;
			base.Invalidate();
		}

		// Token: 0x06000AF1 RID: 2801 RVA: 0x00054B1D File Offset: 0x00052D1D
		private bool f()
		{
			return this.b;
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x00054B25 File Offset: 0x00052D25
		private void b(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00054B3D File Offset: 0x00052D3D
		private bool g()
		{
			return this.c;
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00054B45 File Offset: 0x00052D45
		private void c(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x00054B60 File Offset: 0x00052D60
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (e.Button == MouseButtons.Left)
			{
				Control nextControl = base.GetNextControl(this, true);
				if (nextControl != null)
				{
					nextControl.Focus();
				}
				if (this.a != null)
				{
					ContextMenu contextMenu = new ContextMenu();
					for (int i = 0; i < this.a.Length; i++)
					{
						MenuItem menuItem = new MenuItem(this.a[i].ToString(), new EventHandler(this.a));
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

		// Token: 0x06000AF6 RID: 2806 RVA: 0x00054C07 File Offset: 0x00052E07
		private void a(object A_1, EventArgs A_2)
		{
			this.a(((MenuItem)A_1).Index);
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x00054C1C File Offset: 0x00052E1C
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

		// Token: 0x06000AF8 RID: 2808 RVA: 0x00054C86 File Offset: 0x00052E86
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.c)
			{
				this.c(false);
			}
		}

		// Token: 0x06000AF9 RID: 2809 RVA: 0x00054C9E File Offset: 0x00052E9E
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.b(false);
		}

		// Token: 0x04000528 RID: 1320
		private ScrollBarStyle a;

		// Token: 0x04000529 RID: 1321
		private object[] a;

		// Token: 0x0400052A RID: 1322
		private int a = -1;

		// Token: 0x0400052B RID: 1323
		private EventHandler a;

		// Token: 0x0400052C RID: 1324
		private bool a;

		// Token: 0x0400052D RID: 1325
		private bool b;

		// Token: 0x0400052E RID: 1326
		private bool c;
	}
}
