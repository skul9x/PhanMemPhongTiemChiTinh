using System;
using System.Drawing;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200006E RID: 110
	public partial class UIFloatingWindow : Form, IMessageFilter
	{
		// Token: 0x06001069 RID: 4201 RVA: 0x00062ED0 File Offset: 0x000610D0
		internal UIFloatingWindow(UIPanelManager manager, UIPanelBase panel)
		{
			this.a = manager;
			base.FormBorderStyle = FormBorderStyle.None;
			if (this.a.ContainerControl != null)
			{
				Form form = JNSBD.a(this.a);
				if (form != null && form.MdiParent != null)
				{
					form.Closed += this.c;
					form = form.MdiParent;
				}
				this.a.ContainerControl.Disposed += this.b;
				base.Owner = form;
			}
			this.a = panel;
			this.c();
			if (this.a.FloatingLocation != new Point(-1, -1))
			{
				base.StartPosition = FormStartPosition.Manual;
				base.Location = this.a.FloatingLocation;
			}
			else
			{
				base.StartPosition = FormStartPosition.WindowsDefaultLocation;
			}
			panel.a(this);
			Size size = base.Size;
			if (this.a != null)
			{
				size = panel.FloatingSize;
				if (size.Width != -1 && size.Height != -1)
				{
					size.Width += 6;
					size.Height += 6;
				}
			}
			this.a = size;
			base.Size = size;
			panel.b(this);
			panel.a(DockStyle.None);
			base.DockPadding.All = 3;
			base.ShowInTaskbar = false;
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			this.a.Resize += this.a;
			this.Text = this.a.Text;
		}

		// Token: 0x0600106A RID: 4202 RVA: 0x00063060 File Offset: 0x00061260
		internal void a()
		{
			if (!this.a.Closed)
			{
				JNSBI.a(base.Handle, 4);
				if (!base.Visible)
				{
					JNSBI.a(base.Handle, 1);
				}
				if (!base.Visible)
				{
					base.Show();
				}
			}
			base.Size = this.a;
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x000630B8 File Offset: 0x000612B8
		private void a(object A_1, EventArgs A_2)
		{
			if (!this.a && A_1 == this.a && this.a.j() == PanelDockState.Floating)
			{
				Rectangle bounds = this.a.Bounds;
				bounds.Inflate(3, 3);
				if (base.Bounds.Size != bounds.Size)
				{
					base.Size = bounds.Size;
				}
			}
		}

		// Token: 0x0600106C RID: 4204 RVA: 0x00063124 File Offset: 0x00061324
		protected override void OnMove(EventArgs e)
		{
			try
			{
				if (this.a != null)
				{
					this.a.FloatingLocation = base.Location;
				}
			}
			catch
			{
			}
			base.OnMove(e);
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x00063168 File Offset: 0x00061368
		private void a(Control A_1)
		{
			if (base.ActiveControl != null && (base.ActiveControl == A_1 || A_1.Contains(base.ActiveControl)))
			{
				JNSBD.a(this);
			}
			base.Controls.Remove(A_1);
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x0006319C File Offset: 0x0006139C
		internal void a(UIPanelBase A_1)
		{
			base.SuspendLayout();
			this.a.Resize -= this.a;
			this.a.b(null);
			this.a.a(null);
			this.a = A_1;
			if (this.a != null)
			{
				this.a.a(DockStyle.None);
				this.a.Bounds = this.DisplayRectangle;
				this.a.Resize += this.a;
				this.a.Panels.Add(this.a);
				this.a.FloatingLocation = base.Location;
				this.a.a(this);
				this.a.a(PanelDockState.Floating);
				this.a.b(this);
				this.a.S();
			}
			base.ResumeLayout(true);
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x00063284 File Offset: 0x00061484
		protected override void OnPaint(PaintEventArgs e)
		{
			try
			{
				this.a.j().DrawFloatingBorder(e.Graphics, this.a, base.ClientRectangle);
			}
			catch
			{
			}
			base.OnPaint(e);
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x000632D0 File Offset: 0x000614D0
		internal void b()
		{
			this.a = true;
			if (this.a != null && JNSBD.b(this.a) == this && this.a.j() == PanelDockState.Floating)
			{
				Size size = base.Size;
				Rectangle clientRectangle = base.ClientRectangle;
				clientRectangle.Size = base.Size;
				clientRectangle.Inflate(-3, -3);
				this.a.Bounds = clientRectangle;
			}
			base.Invalidate();
			base.Update();
			this.a = false;
			this.a.S();
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x00063358 File Offset: 0x00061558
		protected override void OnResize(EventArgs e)
		{
			try
			{
				this.b();
				base.OnResize(e);
			}
			catch
			{
			}
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x00063388 File Offset: 0x00061588
		private ContentAlignment a(Point A_1)
		{
			Rectangle clientRectangle = base.ClientRectangle;
			if (clientRectangle.Contains(A_1) && !this.DisplayRectangle.Contains(A_1))
			{
				Rectangle rectangle = new Rectangle(clientRectangle.Left, clientRectangle.Top, SystemInformation.VerticalScrollBarWidth, SystemInformation.HorizontalScrollBarHeight);
				if (rectangle.Contains(A_1))
				{
					return ContentAlignment.TopLeft;
				}
				rectangle.X = clientRectangle.Right - rectangle.Width;
				if (rectangle.Contains(A_1))
				{
					return ContentAlignment.TopRight;
				}
				rectangle.Y = clientRectangle.Bottom - rectangle.Height;
				if (rectangle.Contains(A_1))
				{
					return ContentAlignment.BottomRight;
				}
				rectangle.X = clientRectangle.X;
				if (rectangle.Contains(A_1))
				{
					return ContentAlignment.BottomLeft;
				}
				if (A_1.X < this.DisplayRectangle.X)
				{
					return ContentAlignment.MiddleLeft;
				}
				if (A_1.Y < this.DisplayRectangle.Y)
				{
					return ContentAlignment.TopCenter;
				}
				if (A_1.X > this.DisplayRectangle.Right)
				{
					return ContentAlignment.MiddleRight;
				}
				if (A_1.Y > this.DisplayRectangle.Bottom)
				{
					return ContentAlignment.BottomCenter;
				}
			}
			return ContentAlignment.MiddleCenter;
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06001073 RID: 4211 RVA: 0x000634C0 File Offset: 0x000616C0
		public override Cursor Cursor
		{
			get
			{
				if (!this.a.ap())
				{
					return base.Cursor;
				}
				Point a_ = base.PointToClient(Cursor.Position);
				ContentAlignment contentAlignment = this.a(a_);
				ContentAlignment contentAlignment2 = contentAlignment;
				if (contentAlignment2 <= ContentAlignment.MiddleRight)
				{
					switch (contentAlignment2)
					{
					case ContentAlignment.TopLeft:
						break;
					case ContentAlignment.TopCenter:
						goto IL_7D;
					case (ContentAlignment)3:
						goto IL_83;
					case ContentAlignment.TopRight:
						goto IL_71;
					default:
						if (contentAlignment2 != ContentAlignment.MiddleLeft && contentAlignment2 != ContentAlignment.MiddleRight)
						{
							goto IL_83;
						}
						return Cursors.SizeWE;
					}
				}
				else
				{
					if (contentAlignment2 == ContentAlignment.BottomLeft)
					{
						goto IL_71;
					}
					if (contentAlignment2 == ContentAlignment.BottomCenter)
					{
						goto IL_7D;
					}
					if (contentAlignment2 != ContentAlignment.BottomRight)
					{
						goto IL_83;
					}
				}
				return Cursors.SizeNWSE;
				IL_71:
				return Cursors.SizeNESW;
				IL_7D:
				return Cursors.SizeNS;
				IL_83:
				return base.Cursor;
			}
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x00063556 File Offset: 0x00061756
		private void c()
		{
			base.AutoScaleMode = AutoScaleMode.None;
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06001075 RID: 4213 RVA: 0x0006355F File Offset: 0x0006175F
		public UIPanelBase Panel
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06001076 RID: 4214 RVA: 0x00063567 File Offset: 0x00061767
		protected override void OnActivated(EventArgs e)
		{
			if (this.a != null)
			{
				this.a.Invalidate();
			}
			base.OnActivated(e);
		}

		// Token: 0x06001077 RID: 4215 RVA: 0x00063584 File Offset: 0x00061784
		protected override void OnDeactivate(EventArgs e)
		{
			try
			{
				if (this.a != null)
				{
					this.a.Invalidate();
				}
			}
			catch
			{
			}
			base.OnDeactivate(e);
		}

		// Token: 0x06001078 RID: 4216 RVA: 0x000635C0 File Offset: 0x000617C0
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (!this.b(new Point(e.X, e.Y)))
			{
				base.OnMouseDown(e);
			}
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x000635E2 File Offset: 0x000617E2
		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (this.b)
			{
				if (Control.MouseButtons != MouseButtons.None)
				{
					this.c(base.PointToScreen(new Point(e.X, e.Y)));
					return;
				}
			}
			else
			{
				base.OnMouseMove(e);
			}
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x00063618 File Offset: 0x00061818
		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (this.b)
			{
				this.a(false, base.PointToScreen(new Point(e.X, e.Y)));
				return;
			}
			base.OnMouseUp(e);
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x00063648 File Offset: 0x00061848
		private bool b(Point A_1)
		{
			if (!this.a.ap())
			{
				return false;
			}
			this.a = this.a(A_1);
			if (this.a == ContentAlignment.MiddleCenter)
			{
				return false;
			}
			this.a = base.Bounds;
			this.a = Cursor.Position;
			this.b = true;
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				Application.AddMessageFilter(this);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return true;
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x000636C8 File Offset: 0x000618C8
		private void a(bool A_1, Point A_2)
		{
			if (A_1)
			{
				base.Bounds = this.a;
			}
			else
			{
				this.c(A_2);
			}
			this.b = false;
			JNSBD.a(this, false);
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				Application.RemoveMessageFilter(this);
			}
			catch
			{
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x00063738 File Offset: 0x00061938
		private void c(Point A_1)
		{
			Size minimumSize = new Size(SystemInformation.VerticalScrollBarWidth, SystemInformation.HorizontalScrollBarHeight);
			Size maximumSize = new Size(0, 0);
			if (this.a != null)
			{
				minimumSize = this.a.GetMinimumSize();
				maximumSize = this.a.GetMaximumSize();
			}
			minimumSize.Width += 6;
			minimumSize.Height += 6;
			if (maximumSize.Width != 0)
			{
				maximumSize.Width += 6;
			}
			if (maximumSize.Height != 0)
			{
				maximumSize.Height += 6;
			}
			Rectangle rectangle = this.a;
			Point point = A_1;
			int num = rectangle.Width;
			int num2 = rectangle.Height;
			ContentAlignment contentAlignment = this.a;
			if (contentAlignment <= ContentAlignment.MiddleLeft)
			{
				if (contentAlignment != ContentAlignment.TopLeft)
				{
					if (contentAlignment == ContentAlignment.TopRight)
					{
						goto IL_F7;
					}
					if (contentAlignment != ContentAlignment.MiddleLeft)
					{
						goto IL_10F;
					}
				}
			}
			else
			{
				if (contentAlignment == ContentAlignment.MiddleRight)
				{
					goto IL_F7;
				}
				if (contentAlignment != ContentAlignment.BottomLeft)
				{
					if (contentAlignment != ContentAlignment.BottomRight)
					{
						goto IL_10F;
					}
					goto IL_F7;
				}
			}
			num += this.a.X - point.X;
			goto IL_10F;
			IL_F7:
			num += point.X - this.a.X;
			IL_10F:
			ContentAlignment contentAlignment2 = this.a;
			if (contentAlignment2 <= ContentAlignment.BottomLeft)
			{
				switch (contentAlignment2)
				{
				case ContentAlignment.TopLeft:
				case ContentAlignment.TopCenter:
				case ContentAlignment.TopRight:
					num2 += this.a.Y - point.Y;
					goto IL_18A;
				case (ContentAlignment)3:
					goto IL_18A;
				default:
					if (contentAlignment2 != ContentAlignment.BottomLeft)
					{
						goto IL_18A;
					}
					break;
				}
			}
			else if (contentAlignment2 != ContentAlignment.BottomCenter && contentAlignment2 != ContentAlignment.BottomRight)
			{
				goto IL_18A;
			}
			num2 += point.Y - this.a.Y;
			IL_18A:
			if (maximumSize.Width != 0 && num > maximumSize.Width)
			{
				num = maximumSize.Width;
			}
			if (maximumSize.Height != 0 && num2 > maximumSize.Height)
			{
				num2 = maximumSize.Height;
			}
			if (num < minimumSize.Width)
			{
				num = minimumSize.Width;
			}
			if (num2 < minimumSize.Height)
			{
				num2 = minimumSize.Height;
			}
			ContentAlignment contentAlignment3 = this.a;
			if (contentAlignment3 <= ContentAlignment.MiddleLeft)
			{
				if (contentAlignment3 != ContentAlignment.TopLeft)
				{
					if (contentAlignment3 == ContentAlignment.TopRight)
					{
						goto IL_242;
					}
					if (contentAlignment3 != ContentAlignment.MiddleLeft)
					{
						goto IL_24B;
					}
				}
			}
			else
			{
				if (contentAlignment3 == ContentAlignment.MiddleRight)
				{
					goto IL_242;
				}
				if (contentAlignment3 != ContentAlignment.BottomLeft)
				{
					if (contentAlignment3 != ContentAlignment.BottomRight)
					{
						goto IL_24B;
					}
					goto IL_242;
				}
			}
			rectangle.X = rectangle.Right - num;
			rectangle.Width = num;
			goto IL_24B;
			IL_242:
			rectangle.Width = num;
			IL_24B:
			ContentAlignment contentAlignment4 = this.a;
			if (contentAlignment4 <= ContentAlignment.BottomLeft)
			{
				switch (contentAlignment4)
				{
				case ContentAlignment.TopLeft:
				case ContentAlignment.TopCenter:
				case ContentAlignment.TopRight:
					rectangle.Y = rectangle.Bottom - num2;
					rectangle.Height = num2;
					goto IL_2B9;
				case (ContentAlignment)3:
					goto IL_2B9;
				default:
					if (contentAlignment4 != ContentAlignment.BottomLeft)
					{
						goto IL_2B9;
					}
					break;
				}
			}
			else if (contentAlignment4 != ContentAlignment.BottomCenter && contentAlignment4 != ContentAlignment.BottomRight)
			{
				goto IL_2B9;
			}
			rectangle.Height = num2;
			IL_2B9:
			if (base.Bounds != rectangle)
			{
				base.SuspendLayout();
				base.Bounds = rectangle;
				base.Invalidate();
				base.Update();
				this.a.Update();
				this.a.ContainerControl.Update();
			}
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x00063A40 File Offset: 0x00061C40
		bool IMessageFilter.PreFilterMessage(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 168)
			{
				if (msg <= 162)
				{
					if (msg != 32 && msg != 162)
					{
						return false;
					}
				}
				else if (msg != 165 && msg != 168)
				{
					return false;
				}
			}
			else if (msg <= 256)
			{
				if (msg != 172)
				{
					if (msg != 256)
					{
						return false;
					}
					if ((int)m.WParam == 27)
					{
						this.a(true, Point.Empty);
					}
					return true;
				}
			}
			else if (msg != 517 && msg != 520 && msg != 524)
			{
				return false;
			}
			return true;
		}

		// Token: 0x0600107F RID: 4223 RVA: 0x00063ADC File Offset: 0x00061CDC
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg != 33)
			{
				base.WndProc(ref m);
				return;
			}
			if (this.a != null && this.a.u())
			{
				m.Result = (IntPtr)3;
				return;
			}
			base.WndProc(ref m);
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x00063B26 File Offset: 0x00061D26
		private void b(object A_1, EventArgs A_2)
		{
			base.Close();
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x00063B2E File Offset: 0x00061D2E
		private void c(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a.b(null);
			}
			base.Close();
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x00063B4A File Offset: 0x00061D4A
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (keyData == (Keys)262259)
			{
				if (this.a != null)
				{
					this.a.Closed = true;
				}
				return true;
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x0400060F RID: 1551
		private Size a;

		// Token: 0x04000612 RID: 1554
		private bool a;

		// Token: 0x04000613 RID: 1555
		private Rectangle a;

		// Token: 0x04000614 RID: 1556
		private Point a;

		// Token: 0x04000615 RID: 1557
		private ContentAlignment a;

		// Token: 0x04000616 RID: 1558
		private bool b;
	}
}
