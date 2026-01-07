using System;
using System.Collections;
using System.Drawing;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x020000B9 RID: 185
	internal class JNSW : ScrollableBase
	{
		// Token: 0x06001475 RID: 5237 RVA: 0x0007F668 File Offset: 0x0007D868
		internal JNSW()
		{
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.BorderStyle = BorderStyle.Flat;
			base.k().MouseUp += this.a;
			this.RightToLeft = RightToLeft.Inherit;
			base.BackColor = SystemColors.Window;
			base.ForeColor = SystemColors.WindowText;
		}

		// Token: 0x06001476 RID: 5238 RVA: 0x0007F6F6 File Offset: 0x0007D8F6
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x0007F6FF File Offset: 0x0007D8FF
		private new void a(object A_1, MouseEventArgs A_2)
		{
			if (base.l())
			{
				JNSDI.a(this, true);
			}
		}

		// Token: 0x06001478 RID: 5240 RVA: 0x0007F710 File Offset: 0x0007D910
		public new ImageList a()
		{
			return this.a;
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x0007F718 File Offset: 0x0007D918
		public new void a(ImageList A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
			}
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x0007F72A File Offset: 0x0007D92A
		protected override ImageList GetControlImageList()
		{
			return this.a;
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x0007F732 File Offset: 0x0007D932
		public new bool b()
		{
			return this.a;
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x0007F73A File Offset: 0x0007D93A
		public new void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x0007F743 File Offset: 0x0007D943
		public GridEXValueListItemCollection c()
		{
			return this.a;
		}

		// Token: 0x0600147E RID: 5246 RVA: 0x0007F74B File Offset: 0x0007D94B
		public new void a(GridEXValueListItemCollection A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.a = null;
			}
		}

		// Token: 0x0600147F RID: 5247 RVA: 0x0007F764 File Offset: 0x0007D964
		public new JNSCC d()
		{
			if (this.a == null)
			{
				this.a = new JNSCC(!base.UseCompatibleTextRendering);
				this.a.a(this.RightToLeft);
			}
			return this.a;
		}

		// Token: 0x06001480 RID: 5248 RVA: 0x0007F79C File Offset: 0x0007D99C
		protected new void a(int A_1)
		{
			if (this.a == null || this.a.Count == 0)
			{
				int num = (int)this.Font.GetHeight() + 2;
				if (this.a() != null && this.a().ImageSize.Height > num)
				{
					num = this.a().ImageSize.Height;
				}
				base.Height = num + this.b + 2;
				this.b = num;
				base.a(false);
				return;
			}
			Graphics graphics = base.CreateGraphics();
			graphics.PageUnit = GraphicsUnit.Pixel;
			int num2 = 0;
			int num3 = 0;
			int num4 = (int)this.Font.GetHeight(graphics) + 2;
			int num5 = 0;
			if (this.a != null)
			{
				num5 = this.a.ImageSize.Height + 2;
			}
			foreach (object obj in ((IEnumerable)this.a))
			{
				GridEXValueListItem gridEXValueListItem = (GridEXValueListItem)obj;
				num3++;
				int num6 = 2;
				if (gridEXValueListItem.Image != null)
				{
					num6 += gridEXValueListItem.Image.Width + 2;
					if (num5 < gridEXValueListItem.Image.Height + 2)
					{
						num5 = gridEXValueListItem.Image.Height + 2;
					}
				}
				else if (this.a != null && (gridEXValueListItem.ImageIndex >= 0 || gridEXValueListItem.ImageKey.Length > 0))
				{
					num6 += this.a.ImageSize.Width + 2;
				}
				if (gridEXValueListItem.Text.Length != 0)
				{
					num6 += (int)this.d().a(graphics, gridEXValueListItem.Text, this.Font, 0).Width + 2;
				}
				if (num6 > num2)
				{
					num2 = num6;
				}
			}
			this.b = num4;
			if (num5 > this.b)
			{
				this.b = num5;
			}
			int num7;
			if (this.a.Count <= this.c)
			{
				num7 = this.a.Count * this.b;
			}
			else
			{
				num7 = this.c * this.b;
			}
			num2 += this.b * 2;
			num7 += this.b * 2;
			if (this.a.Count > this.c)
			{
				num2 += SystemInformation.VerticalScrollBarWidth;
			}
			graphics.Dispose();
			if (num2 < A_1)
			{
				num2 = A_1;
			}
			base.Size = new Size(num2, num7);
			base.Width = num2;
			if (this.a.Count > this.c)
			{
				base.b(0, this.a.Count - 1, this.c, this.d);
				base.a(true);
				return;
			}
			this.b(0);
			base.a(false);
		}

		// Token: 0x06001481 RID: 5249 RVA: 0x0007FA6C File Offset: 0x0007DC6C
		private new int a(MouseButtons A_1, int A_2, int A_3)
		{
			if (base.IsDisposed || base.Disposing)
			{
				return -1;
			}
			Rectangle clientRectangle = base.ClientRectangle;
			if (this.a == null || (!clientRectangle.Contains(A_2, A_3) && A_1 == MouseButtons.None))
			{
				return -1;
			}
			if (A_3 < clientRectangle.Top)
			{
				int num = this.d - 1;
				if (num < 0)
				{
					num = 0;
				}
				return num;
			}
			if (A_3 > clientRectangle.Bottom)
			{
				int num = this.a + 1;
				if (num > this.a.Count - 1)
				{
					num = this.a.Count - 1;
				}
				return num;
			}
			int num2 = A_3 / this.b;
			return this.d + num2;
		}

		// Token: 0x06001482 RID: 5250 RVA: 0x0007FB0B File Offset: 0x0007DD0B
		private void e()
		{
			this.a = new Timer();
			this.a.Interval = 20;
			this.a.Tick += this.a;
			this.a.Enabled = true;
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x0007FB48 File Offset: 0x0007DD48
		private new void a(object A_1, EventArgs A_2)
		{
			if (base.Visible)
			{
				JNSDI.a(this, true);
			}
			if (this.a != null)
			{
				this.a.Stop();
				this.a.Tick -= this.a;
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x0007FBA0 File Offset: 0x0007DDA0
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.b)
			{
				this.c(!base.ClientRectangle.Contains(e.X, e.Y));
				return;
			}
			if (base.ClientRectangle.Contains(e.X, e.Y))
			{
				this.c(true);
				return;
			}
			this.e();
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x0007FC0C File Offset: 0x0007DE0C
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (base.ClientRectangle.Contains(e.X, e.Y))
			{
				base.OnMouseDown(e);
				if (e.Button == MouseButtons.Left)
				{
					int num = this.a(e.Button, e.X, e.Y);
					if (num >= 0 && num < this.a.Count)
					{
						this.a(this.a[num]);
					}
					this.b = true;
					return;
				}
			}
			else
			{
				Point point = new Point(e.X, e.Y);
				Control control = null;
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					control = base.GetChildAtPoint(point);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				if (control == base.k())
				{
					point = base.PointToScreen(point);
					point = control.PointToClient(point);
					((JNSDR)control).a(e, point.X, point.Y);
					return;
				}
				base.OnMouseDown(e);
				this.c(true);
			}
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x0007FD18 File Offset: 0x0007DF18
		internal bool f()
		{
			return this.c;
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x0007FD20 File Offset: 0x0007DF20
		internal new void b(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06001488 RID: 5256 RVA: 0x0007FD38 File Offset: 0x0007DF38
		protected override void OnPaint(PaintEventArgs e)
		{
			this.a(e.Graphics);
			base.a(e.Graphics);
		}

		// Token: 0x06001489 RID: 5257 RVA: 0x0007FD52 File Offset: 0x0007DF52
		protected override void OnPaintBackground(PaintEventArgs e)
		{
		}

		// Token: 0x0600148A RID: 5258 RVA: 0x0007FD54 File Offset: 0x0007DF54
		private new void a(Graphics A_1)
		{
			if (this.a != null && this.a.Count > 0)
			{
				Rectangle clientRectangle = base.ClientRectangle;
				int num = clientRectangle.Top;
				for (int i = this.d; i < this.a.Count; i++)
				{
					this.a = i;
					GridEXValueListItem gridEXValueListItem = this.a[i];
					Rectangle a_ = new Rectangle(clientRectangle.Left, num, clientRectangle.Width, this.b);
					this.a(A_1, i, a_);
					num += this.b;
					if (num >= clientRectangle.Bottom)
					{
						return;
					}
				}
			}
			else
			{
				A_1.FillRectangle(this.h(), base.ClientRectangle);
			}
			this.i();
		}

		// Token: 0x0600148B RID: 5259 RVA: 0x0007FE0B File Offset: 0x0007E00B
		private Brush g()
		{
			if (this.a == null)
			{
				this.a = new SolidBrush(base.ForeColor);
			}
			return this.a;
		}

		// Token: 0x0600148C RID: 5260 RVA: 0x0007FE2C File Offset: 0x0007E02C
		private new Brush h()
		{
			if (this.b == null)
			{
				this.b = new SolidBrush(base.BackColor);
			}
			return this.b;
		}

		// Token: 0x0600148D RID: 5261 RVA: 0x0007FE50 File Offset: 0x0007E050
		private new void i()
		{
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.l().d();
		}

		// Token: 0x0600148E RID: 5262 RVA: 0x0007FE9C File Offset: 0x0007E09C
		private new void a(Graphics A_1, int A_2, Rectangle A_3)
		{
			GridEXValueListItem gridEXValueListItem = this.a[A_2];
			Brush brush2;
			if (gridEXValueListItem == this.k())
			{
				A_1.FillRectangle(this.h(), A_3);
				Brush brush = this.l().a(A_3);
				if (brush == null)
				{
					A_1.FillRectangle(SystemBrushes.Highlight, A_3);
				}
				else
				{
					A_1.FillRectangle(brush, A_3);
				}
				brush2 = this.l().a();
				if (brush2 == null)
				{
					brush2 = SystemBrushes.HighlightText;
				}
			}
			else
			{
				A_1.FillRectangle(this.h(), A_3);
				brush2 = this.g();
			}
			int left = A_3.Left;
			int a_ = gridEXValueListItem.ImageIndex;
			if (this.a != null && gridEXValueListItem.ImageKey.Length > 0)
			{
				a_ = this.a.Images.IndexOfKey(gridEXValueListItem.ImageKey);
			}
			JNSDI.a(A_1, brush2, gridEXValueListItem.Text, gridEXValueListItem.Image, A_3, ImageHorizontalAlignment.BeforeText, ImageVerticalAlignment.Center, this.d(), this.Font, this.RightToLeft == RightToLeft.Yes, a_, this.a, false);
		}

		// Token: 0x0600148F RID: 5263 RVA: 0x0007FF8C File Offset: 0x0007E18C
		protected new int j()
		{
			return this.d;
		}

		// Token: 0x06001490 RID: 5264 RVA: 0x0007FF94 File Offset: 0x0007E194
		protected new void b(int A_1)
		{
			if (base.IsDisposed)
			{
				return;
			}
			if (this.a == null)
			{
				A_1 = 0;
			}
			else if (A_1 > this.a.Count - this.c)
			{
				A_1 = this.a.Count - this.c;
			}
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 != this.d)
			{
				this.d = A_1;
				base.k().e(this.d);
				base.Invalidate();
			}
		}

		// Token: 0x06001491 RID: 5265 RVA: 0x00080010 File Offset: 0x0007E210
		protected internal override void OnScrollBarScroll(int scrollCode)
		{
			switch (scrollCode)
			{
			case 0:
				this.b(base.k().g());
				return;
			case 1:
				this.b(base.k().g());
				return;
			default:
				return;
			}
		}

		// Token: 0x06001492 RID: 5266 RVA: 0x00080054 File Offset: 0x0007E254
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (e.Button == MouseButtons.Left)
			{
				int num = this.a(e.Button, e.X, e.Y);
				if (num >= 0 && num < this.a.Count)
				{
					this.a(this.a[num]);
				}
			}
		}

		// Token: 0x06001493 RID: 5267 RVA: 0x000800B2 File Offset: 0x0007E2B2
		public new GridEXValueListItem k()
		{
			return this.a;
		}

		// Token: 0x06001494 RID: 5268 RVA: 0x000800BC File Offset: 0x0007E2BC
		public new void a(GridEXValueListItem A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				if (this.a != null)
				{
					int num = this.a.IndexOf(this.a);
					if (num < this.d)
					{
						this.b(num);
					}
					else if (num > this.a)
					{
						this.b(num - 7);
					}
				}
				base.Invalidate();
			}
		}

		// Token: 0x06001495 RID: 5269 RVA: 0x00080120 File Offset: 0x0007E320
		private void c(int A_1)
		{
			if (this.a == null)
			{
				return;
			}
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			if (A_1 > this.a.Count - 1)
			{
				A_1 = this.a.Count - 1;
			}
			if (A_1 != -1)
			{
				this.a(this.a[A_1]);
			}
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x00080174 File Offset: 0x0007E374
		internal virtual bool DropedProcessDialogKey(Keys keyData)
		{
			if (keyData <= Keys.Escape)
			{
				if (keyData != Keys.Return)
				{
					if (keyData != Keys.Escape)
					{
						return false;
					}
					if (base.l())
					{
						this.c(true);
						return true;
					}
					return true;
				}
			}
			else
			{
				switch (keyData)
				{
				case Keys.Prior:
				{
					int a_;
					if (this.a == null)
					{
						a_ = 0;
					}
					else
					{
						a_ = this.a.IndexOf(this.a) - 7;
					}
					this.c(a_);
					return true;
				}
				case Keys.Next:
				{
					int a_;
					if (this.a == null)
					{
						a_ = 0;
					}
					else
					{
						a_ = this.a.IndexOf(this.a) + 7;
					}
					this.c(a_);
					return true;
				}
				case Keys.End:
					if (this.a != null)
					{
						this.c(this.a.Count);
						return true;
					}
					return true;
				case Keys.Home:
					this.c(0);
					return true;
				case Keys.Left:
				case Keys.Right:
					return false;
				case Keys.Up:
				{
					int a_;
					if (this.a == null)
					{
						a_ = 0;
					}
					else
					{
						a_ = this.a.IndexOf(this.a) - 1;
					}
					this.c(a_);
					return true;
				}
				case Keys.Down:
				{
					int a_;
					if (this.a == null)
					{
						a_ = 0;
					}
					else
					{
						a_ = this.a.IndexOf(this.a) + 1;
					}
					this.c(a_);
					return true;
				}
				default:
					if (keyData != Keys.F4 && keyData != (Keys.RButton | Keys.MButton | Keys.Space | Keys.Alt))
					{
						return false;
					}
					break;
				}
			}
			if (base.l())
			{
				this.c(false);
				return true;
			}
			return true;
		}

		// Token: 0x06001497 RID: 5271 RVA: 0x000802D1 File Offset: 0x0007E4D1
		internal new GridEXFormatStyle l()
		{
			if (this.a == null)
			{
				this.a = new GridEXFormatStyle(null, PredefinedStyle.SelectedFormatStyle);
			}
			return this.a;
		}

		// Token: 0x06001498 RID: 5272 RVA: 0x000802EF File Offset: 0x0007E4EF
		internal new void a(GridEXFormatStyle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001499 RID: 5273 RVA: 0x000802F8 File Offset: 0x0007E4F8
		internal new void a(Rectangle A_1, JNSC A_2)
		{
			this.Cursor = Cursors.Arrow;
			base.Visible = false;
			base.Parent = (A_2 as Control);
			this.a = A_2;
			base.Width = A_1.Width;
			this.a(A_1.Width);
			this.a = JNSDB.a(base.Handle, IntPtr.Zero);
			Point location = new Point(A_1.X, A_1.Bottom + 1);
			Screen screen = Screen.FromRectangle(A_1);
			if (screen == null)
			{
				screen = Screen.PrimaryScreen;
			}
			Rectangle bounds = screen.Bounds;
			if (location.X + base.Width > bounds.Right)
			{
				location.X = bounds.Right - base.Width;
			}
			if (location.X < bounds.Left)
			{
				location.X = bounds.Left;
			}
			if (location.Y + base.Height > bounds.Bottom)
			{
				if (A_1.Y > bounds.Bottom - A_1.Bottom)
				{
					location.Y = A_1.Y - base.Height;
					if (location.Y < bounds.Top)
					{
						location.Y = bounds.Top;
						base.Height = A_1.Y;
					}
				}
				else
				{
					base.Height = bounds.Bottom - A_1.Bottom;
				}
			}
			base.Location = location;
			base.c(true);
			JNSDB.a(base.Handle, new IntPtr(-1), 0, 0, 0, 0, 3);
			base.Visible = true;
			base.k().n();
			base.Update();
			JNSDI.a(this);
		}

		// Token: 0x0600149A RID: 5274 RVA: 0x0008049C File Offset: 0x0007E69C
		internal new void c(bool A_1)
		{
			if (!base.l())
			{
				return;
			}
			base.c(false);
			base.Hide();
			JNSDB.a(base.Handle, this.a);
			JNSDI.a(this, false);
			this.a = IntPtr.Zero;
			this.b = false;
			if (this.a != null)
			{
				this.a.OnDropListHide(A_1);
				this.a = null;
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x0600149B RID: 5275 RVA: 0x00080508 File Offset: 0x0007E708
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 136;
				return createParams;
			}
		}

		// Token: 0x0600149C RID: 5276 RVA: 0x0008052F File Offset: 0x0007E72F
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message msg)
		{
			if (msg.Msg == 31)
			{
				this.c(true);
				base.WndProc(ref msg);
				return;
			}
			base.WndProc(ref msg);
		}

		// Token: 0x0400073A RID: 1850
		private new ImageList a;

		// Token: 0x0400073B RID: 1851
		private new bool a;

		// Token: 0x0400073C RID: 1852
		private new GridEXValueListItemCollection a;

		// Token: 0x0400073D RID: 1853
		private new JNSCC a;

		// Token: 0x0400073E RID: 1854
		private new int a = -1;

		// Token: 0x0400073F RID: 1855
		private new int b;

		// Token: 0x04000740 RID: 1856
		internal int c = 8;

		// Token: 0x04000741 RID: 1857
		private new Timer a;

		// Token: 0x04000742 RID: 1858
		private new bool b;

		// Token: 0x04000743 RID: 1859
		private bool c = true;

		// Token: 0x04000744 RID: 1860
		private new Brush a;

		// Token: 0x04000745 RID: 1861
		private new Brush b;

		// Token: 0x04000746 RID: 1862
		protected new JNSC a;

		// Token: 0x04000747 RID: 1863
		private new int d;

		// Token: 0x04000748 RID: 1864
		private new GridEXValueListItem a;

		// Token: 0x04000749 RID: 1865
		private new GridEXFormatStyle a;

		// Token: 0x0400074A RID: 1866
		private new IntPtr a = IntPtr.Zero;
	}
}
