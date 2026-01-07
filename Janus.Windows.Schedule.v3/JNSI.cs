using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Security.Permissions;
using System.Windows.Forms;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200006E RID: 110
	internal class JNSI : ScrollableBase
	{
		// Token: 0x06000A7F RID: 2687 RVA: 0x000513B0 File Offset: 0x0004F5B0
		internal JNSI()
		{
			this.e();
			base.SetStyle(ControlStyles.Opaque, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.Selectable, true);
			this.AllowDrop = true;
		}

		// Token: 0x06000A80 RID: 2688 RVA: 0x0005141D File Offset: 0x0004F61D
		internal JNSI(ThemedArea themedAreas) : this()
		{
			base.ThemedAreas = themedAreas;
			base.BorderStyle = BorderStyle.Flat;
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000A81 RID: 2689 RVA: 0x00051434 File Offset: 0x0004F634
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 128;
				return createParams;
			}
		}

		// Token: 0x06000A82 RID: 2690 RVA: 0x0005145B File Offset: 0x0004F65B
		public new bool a()
		{
			return this.f;
		}

		// Token: 0x06000A83 RID: 2691 RVA: 0x00051463 File Offset: 0x0004F663
		public new void a(bool A_1)
		{
			if (this.f != A_1)
			{
				this.f = A_1;
			}
		}

		// Token: 0x06000A84 RID: 2692 RVA: 0x00051475 File Offset: 0x0004F675
		protected override void OnScrollBarScroll(int scrollCode)
		{
			this.b = base.o().j();
			base.Invalidate();
		}

		// Token: 0x06000A85 RID: 2693 RVA: 0x00051490 File Offset: 0x0004F690
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (base.ClientRectangle.Contains(e.X, e.Y) && e.Button == MouseButtons.Left)
			{
				this.b(false);
			}
			if (base.Visible && this.c)
			{
				this.b = new Timer();
				this.b.Interval = 20;
				this.b.Tick += this.a;
				this.b.Enabled = true;
			}
		}

		// Token: 0x06000A86 RID: 2694 RVA: 0x0005151F File Offset: 0x0004F71F
		private new void a(object A_1, EventArgs A_2)
		{
			if (base.Visible)
			{
				JNSW.b(this, true);
			}
			this.b.Dispose();
			this.b = null;
		}

		// Token: 0x06000A87 RID: 2695 RVA: 0x00051542 File Offset: 0x0004F742
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			this.a(this.a(e.X, e.Y));
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x00051564 File Offset: 0x0004F764
		private new ScheduleAppointmentOwner a(int A_1, int A_2)
		{
			Rectangle clientRectangle = base.ClientRectangle;
			if (clientRectangle.Contains(A_1, A_2))
			{
				int num = clientRectangle.Top - this.b * this.a;
				int num2 = A_2 - num;
				int index = num2 / this.a;
				return (ScheduleAppointmentOwner)this.a[index];
			}
			return null;
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x000515BC File Offset: 0x0004F7BC
		protected override void OnDragOver(DragEventArgs e)
		{
			base.OnDragOver(e);
			Point point = base.PointToClient(new Point(e.X, e.Y));
			ScheduleAppointmentOwner scheduleAppointmentOwner = this.a(point.X, point.Y);
			if (point.Y <= this.a && this.b > 0)
			{
				this.a = true;
				this.b = true;
				if (this.a == null)
				{
					this.a = true;
					this.b = true;
					this.a = new Timer();
					this.a.Tick += this.b;
					this.a.Interval = 300;
					this.a.Start();
				}
				return;
			}
			if (point.Y >= base.Height - this.a && scheduleAppointmentOwner.b < this.a.Count - 1)
			{
				if (this.a == null)
				{
					this.a = true;
					this.b = false;
					this.a = new Timer();
					this.a.Tick += this.b;
					this.a.Interval = 300;
					this.a.Start();
				}
				return;
			}
			this.a = false;
			if (scheduleAppointmentOwner != this.d())
			{
				this.b();
				this.a(scheduleAppointmentOwner);
			}
			else if (this.a == null)
			{
				this.a = new Timer();
				this.a.Tick += this.b;
				this.a.Interval = 500;
				this.a.Start();
			}
			e.Effect = DragDropEffects.Move;
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x00051764 File Offset: 0x0004F964
		protected override void OnDragDrop(DragEventArgs e)
		{
			base.OnDragDrop(e);
			this.b();
			if (e.Data.GetDataPresent(typeof(ScheduleAppointment)) || e.Data.GetDataPresent(typeof(AppointmentDragHelper)))
			{
				this.b(false);
			}
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x000517B4 File Offset: 0x0004F9B4
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (this.c && !base.ClientRectangle.Contains(e.X, e.Y))
			{
				if (base.o().Bounds.Contains(e.X, e.Y))
				{
					Point point = base.o().PointToClient(Cursor.Position);
					base.o().a(e, point.X, point.Y);
					return;
				}
				JNSW.b(this, false);
				this.b(true);
			}
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x00051847 File Offset: 0x0004FA47
		private new void a(object A_1, MouseEventArgs A_2)
		{
			if (this.c)
			{
				JNSW.b(this, true);
			}
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00051858 File Offset: 0x0004FA58
		internal new void a(Rectangle A_1, object A_2, ArrayList A_3, int A_4)
		{
			this.b = 0;
			base.o().d(0);
			this.c = true;
			this.a = A_4;
			this.a(A_3);
			this.a = (JNSO)A_2;
			this.a = JNSC.a(base.Handle, IntPtr.Zero);
			JNSC.a(base.Handle, (IntPtr)(-1), 0, 0, 0, 0, 67);
			int num = A_1.Left;
			int num2 = A_1.Top;
			Rectangle virtualScreen = SystemInformation.VirtualScreen;
			base.Size = A_1.Size;
			if (num + base.Width > virtualScreen.Right)
			{
				num = virtualScreen.Right - base.Width;
			}
			if (num < 0)
			{
				num = 0;
			}
			if (num2 + base.Height > virtualScreen.Bottom)
			{
				num2 = A_1.Top - base.Height - this.a;
			}
			base.Location = new Point(num, num2);
			base.Visible = true;
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x0005194C File Offset: 0x0004FB4C
		private new void b(object A_1, EventArgs A_2)
		{
			if (!this.a)
			{
				if (this.a != null && this.a != null)
				{
					this.a.CurrentOwner = this.a;
					return;
				}
			}
			else
			{
				if (this.b)
				{
					JNSAZ jnsaz = base.o();
					jnsaz.d(jnsaz.j() - 1);
					return;
				}
				JNSAZ jnsaz2 = base.o();
				jnsaz2.d(jnsaz2.j() + 1);
			}
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x000519B2 File Offset: 0x0004FBB2
		protected override void OnDragLeave(EventArgs e)
		{
			base.OnDragLeave(e);
			this.b();
			this.b(true);
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x000519C8 File Offset: 0x0004FBC8
		internal new void b()
		{
			this.a = false;
			if (this.a != null)
			{
				try
				{
					this.a.Stop();
					this.a.Tick -= this.b;
					this.a.Dispose();
					this.a = null;
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00051A30 File Offset: 0x0004FC30
		internal new void b(bool A_1)
		{
			if (!this.c)
			{
				return;
			}
			this.c(A_1);
			this.c = false;
			if (this.a != null)
			{
				this.a.OnDropListHide(A_1);
				this.a = null;
			}
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x00051A64 File Offset: 0x0004FC64
		internal void c(bool A_1)
		{
			this.c = false;
			base.Hide();
			JNSC.a(base.Handle, this.a);
			JNSW.b(this, false);
			this.a = IntPtr.Zero;
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00051A97 File Offset: 0x0004FC97
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		internal new bool a(Keys A_1)
		{
			return this.ProcessDialogKey(A_1);
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00051AA0 File Offset: 0x0004FCA0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00051ABF File Offset: 0x0004FCBF
		public ArrayList c()
		{
			return this.a;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00051AC7 File Offset: 0x0004FCC7
		public new void a(ArrayList A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00051AD0 File Offset: 0x0004FCD0
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (keyData <= Keys.Next)
			{
				if (keyData != Keys.Return)
				{
					if (keyData == Keys.Escape)
					{
						this.b(true);
						return true;
					}
					switch (keyData)
					{
					case Keys.Prior:
						if (base.o().Visible)
						{
							base.o().d(0);
						}
						this.a((ScheduleAppointmentOwner)this.a[0]);
						return true;
					case Keys.Next:
						if (base.o().Visible)
						{
							base.o().d(base.o().i());
						}
						this.a((ScheduleAppointmentOwner)this.a[this.a.Count - 1]);
						return true;
					default:
						goto IL_290;
					}
				}
			}
			else
			{
				switch (keyData)
				{
				case Keys.Up:
					if (this.a == null)
					{
						if (base.o().Visible)
						{
							base.o().d(base.o().i());
						}
						this.a((ScheduleAppointmentOwner)this.a[this.a.Count - 1]);
						return true;
					}
					if (this.a.b <= 0)
					{
						return true;
					}
					this.a((ScheduleAppointmentOwner)this.a[this.a.b - 1]);
					if (base.o().Visible && this.b > this.a.Index)
					{
						base.o().d(this.a.b);
						return true;
					}
					return true;
				case Keys.Right:
					goto IL_290;
				case Keys.Down:
				{
					if (this.a == null)
					{
						if (base.o().Visible)
						{
							base.o().d(0);
						}
						this.a((ScheduleAppointmentOwner)this.a[0]);
						return true;
					}
					if (this.a.b >= this.a.Count - 1)
					{
						return true;
					}
					int num = base.Height / this.a;
					this.a((ScheduleAppointmentOwner)this.a[this.a.b + 1]);
					if (base.o().Visible && this.b + num <= this.a.b)
					{
						base.o().d(this.a.b - num + 1);
						return true;
					}
					return true;
				}
				default:
					if (keyData != Keys.F4)
					{
						switch (keyData)
						{
						case Keys.RButton | Keys.MButton | Keys.Space | Keys.Alt:
						case Keys.Back | Keys.Space | Keys.Alt:
							break;
						case Keys.LButton | Keys.RButton | Keys.MButton | Keys.Space | Keys.Alt:
							goto IL_290;
						default:
							goto IL_290;
						}
					}
					break;
				}
			}
			this.b(false);
			return true;
			IL_290:
			this.b(true);
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00051D7D File Offset: 0x0004FF7D
		internal ScheduleAppointmentOwner d()
		{
			return this.a;
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00051D85 File Offset: 0x0004FF85
		internal new void a(ScheduleAppointmentOwner A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00051DA0 File Offset: 0x0004FFA0
		protected override void WndProc(ref Message msg)
		{
			if (msg.Msg == 533)
			{
				base.WndProc(ref msg);
				if (this.e && msg.LParam == IntPtr.Zero && base.Visible)
				{
					JNSW.b(this, true);
					this.e = false;
					return;
				}
			}
			else
			{
				if (msg.Msg == 31)
				{
					this.b(true);
					base.WndProc(ref msg);
					return;
				}
				base.WndProc(ref msg);
			}
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00051E14 File Offset: 0x00050014
		protected override void OnPaint(PaintEventArgs e)
		{
			JNSA jnsa = new JNSA(!this.a.UseCompatibleTextRendering);
			jnsa.a(StringAlignment.Near);
			jnsa.b(StringAlignment.Center);
			jnsa.a(false);
			base.VisualStyle = this.a.VisualStyle;
			Brush brush = new SolidBrush(this.BackColor);
			Rectangle clientRectangle = base.ClientRectangle;
			int num = clientRectangle.Top - this.b * this.a;
			for (int i = 0; i < this.a.Count; i++)
			{
				if (num < base.ClientRectangle.Top)
				{
					num += this.a;
				}
				else
				{
					if (num >= base.ClientRectangle.Height)
					{
						break;
					}
					ScheduleAppointmentOwner scheduleAppointmentOwner = (ScheduleAppointmentOwner)this.a[i];
					Rectangle rectangle = new Rectangle(clientRectangle.Left, num, clientRectangle.Width, this.a);
					DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(e.Graphics, this.a, OwnerDrawnArea.OwnerListItem, rectangle, scheduleAppointmentOwner);
					this.a.a(drawScheduleAreaEventArgs);
					if (!drawScheduleAreaEventArgs.Handled)
					{
						if (this.a != null && scheduleAppointmentOwner == this.a)
						{
							this.a(e.Graphics, rectangle, scheduleAppointmentOwner, this.a.a(rectangle), this.a.a(SystemColors.HighlightText), jnsa);
						}
						else
						{
							this.a(e.Graphics, rectangle, scheduleAppointmentOwner, brush, this.ForeColor, jnsa);
						}
					}
					num += this.a;
				}
			}
			brush.Dispose();
			this.a.aL();
			base.a(e.Graphics, this.a.a);
			this.a.am();
			this.a.c();
			jnsa.c();
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00051FEC File Offset: 0x000501EC
		private new void a(Graphics A_1, Rectangle A_2, ScheduleAppointmentOwner A_3, Brush A_4, Color A_5, JNSA A_6)
		{
			if (A_4 != null)
			{
				A_1.FillRectangle(A_4, A_2);
			}
			Rectangle a_ = A_2;
			a_.X += 5;
			Image image = null;
			if (A_3.ImageIndex >= 0)
			{
				try
				{
					ImageList imageList = this.a.ar();
					if (imageList != null && A_3.ImageIndex < imageList.Images.Count)
					{
						image = this.a.ar().Images[A_3.ImageIndex];
					}
				}
				catch
				{
					image = null;
				}
			}
			if (image != null)
			{
				Rectangle rect = A_2;
				rect.X += 5;
				rect.Width = image.Width;
				int num = (A_2.Height - image.Height) / 2;
				if (num > 0)
				{
					rect.Y += num;
				}
				A_1.DrawImageUnscaled(image, rect);
				a_.X = rect.Right + 5;
			}
			a_.Width -= a_.Left;
			A_6.a(A_1, A_3.Text, a_, this.Font, A_5);
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00052104 File Offset: 0x00050304
		private new void e()
		{
			this.a = new Container();
			base.o().MouseUp += this.a;
			JNSW.a(this, true);
		}

		// Token: 0x040004FF RID: 1279
		private new Container a;

		// Token: 0x04000500 RID: 1280
		private new Timer a;

		// Token: 0x04000501 RID: 1281
		internal new ScheduleFormatStyle a;

		// Token: 0x04000502 RID: 1282
		protected new int a;

		// Token: 0x04000503 RID: 1283
		private new bool a;

		// Token: 0x04000504 RID: 1284
		private new bool b = true;

		// Token: 0x04000505 RID: 1285
		internal bool c;

		// Token: 0x04000506 RID: 1286
		internal bool d = true;

		// Token: 0x04000507 RID: 1287
		private new IntPtr a = IntPtr.Zero;

		// Token: 0x04000508 RID: 1288
		private new JNSO a;

		// Token: 0x04000509 RID: 1289
		internal new Schedule a;

		// Token: 0x0400050A RID: 1290
		private bool e;

		// Token: 0x0400050B RID: 1291
		private bool f;

		// Token: 0x0400050C RID: 1292
		private new Timer b;

		// Token: 0x0400050D RID: 1293
		internal new int b;

		// Token: 0x0400050E RID: 1294
		private new ArrayList a;

		// Token: 0x0400050F RID: 1295
		private new ScheduleAppointmentOwner a;
	}
}
