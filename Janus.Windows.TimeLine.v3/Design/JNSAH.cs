using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine.Design
{
	// Token: 0x020000B7 RID: 183
	[ToolboxItem(false)]
	internal class JNSAH : Control, JNSM
	{
		// Token: 0x06000BC4 RID: 3012 RVA: 0x00046F1C File Offset: 0x0004511C
		public JNSAH()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
			this.a = new ScrollBarStyle();
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x00046F42 File Offset: 0x00045142
		public ScrollBarStyle a()
		{
			return this.a;
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x00046F4A File Offset: 0x0004514A
		Pen JNSM.FlatBorderPen
		{
			get
			{
				return SystemPens.ControlDark;
			}
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x00046F51 File Offset: 0x00045151
		void JNSM.OnControlStyleChanged()
		{
			base.Invalidate();
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x00046F59 File Offset: 0x00045159
		public object[] b()
		{
			return this.a;
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x00046F64 File Offset: 0x00045164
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

		// Token: 0x06000BCA RID: 3018 RVA: 0x00046FC0 File Offset: 0x000451C0
		public int c()
		{
			return this.a;
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x00046FC8 File Offset: 0x000451C8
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

		// Token: 0x06000BCC RID: 3020 RVA: 0x0004701F File Offset: 0x0004521F
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x00047038 File Offset: 0x00045238
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x00047051 File Offset: 0x00045251
		protected virtual void OnSelectedIndexChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x00047068 File Offset: 0x00045268
		public object d()
		{
			if (this.a == -1)
			{
				return null;
			}
			return this.a[this.a];
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x00047084 File Offset: 0x00045284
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
					if (JNSAP.a(this.a[i], A_1, null) == 0)
					{
						this.a = i;
						return;
					}
				}
			}
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x000470D0 File Offset: 0x000452D0
		protected override void OnPaint(PaintEventArgs e)
		{
			this.a.a(e.Graphics, base.ClientRectangle, this.b, this.c);
			Rectangle clientRectangle = base.ClientRectangle;
			Rectangle a_ = new Rectangle(clientRectangle.Right - 10, clientRectangle.Top, 10, clientRectangle.Height);
			this.a.b(e.Graphics, a_, 1, this.c, this.b, base.Enabled);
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

		// Token: 0x06000BD2 RID: 3026 RVA: 0x000471D3 File Offset: 0x000453D3
		public bool e()
		{
			return this.a;
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x000471DB File Offset: 0x000453DB
		public void a(bool A_1)
		{
			this.a = A_1;
			base.Invalidate();
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x000471EA File Offset: 0x000453EA
		private bool f()
		{
			return this.b;
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x000471F2 File Offset: 0x000453F2
		private void b(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x0004720A File Offset: 0x0004540A
		private bool g()
		{
			return this.c;
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x00047212 File Offset: 0x00045412
		private void c(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0004722C File Offset: 0x0004542C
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

		// Token: 0x06000BD9 RID: 3033 RVA: 0x000472D3 File Offset: 0x000454D3
		private void a(object A_1, EventArgs A_2)
		{
			this.a(((MenuItem)A_1).Index);
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x000472E8 File Offset: 0x000454E8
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

		// Token: 0x06000BDB RID: 3035 RVA: 0x00047352 File Offset: 0x00045552
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.c)
			{
				this.c(false);
			}
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0004736A File Offset: 0x0004556A
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.b(false);
		}

		// Token: 0x04000585 RID: 1413
		private ScrollBarStyle a;

		// Token: 0x04000586 RID: 1414
		private object[] a;

		// Token: 0x04000587 RID: 1415
		private int a = -1;

		// Token: 0x04000588 RID: 1416
		private EventHandler a;

		// Token: 0x04000589 RID: 1417
		private bool a;

		// Token: 0x0400058A RID: 1418
		private bool b;

		// Token: 0x0400058B RID: 1419
		private bool c;
	}
}
