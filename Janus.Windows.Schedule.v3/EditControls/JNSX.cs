using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Janus.Windows.Schedule.EditControls
{
	// Token: 0x020000A9 RID: 169
	[ToolboxItem(false)]
	internal class JNSX : ScrollableBase
	{
		// Token: 0x06000DAB RID: 3499 RVA: 0x000670CA File Offset: 0x000652CA
		public JNSX()
		{
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			this.a();
		}

		// Token: 0x06000DAC RID: 3500 RVA: 0x000670E4 File Offset: 0x000652E4
		private new void a()
		{
			this.a = new Panel();
			this.a = new JNSK();
			this.a.Location = new Point(2, 4);
			this.a.Resize += this.d;
			this.a.c(new EventHandler(this.b));
			this.a.a(new EventHandler(this.c));
			this.a.e(new EventHandler(this.a));
			this.a.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.ThemedAreas = ThemedArea.None;
			this.a.ButtonAppearance = Appearance.Light3D;
		}

		// Token: 0x06000DAD RID: 3501 RVA: 0x000671B0 File Offset: 0x000653B0
		private new void a(object A_1, EventArgs A_2)
		{
			Control a_ = this.a.j();
			this.a(a_);
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x000671D0 File Offset: 0x000653D0
		private new void a(Control A_1)
		{
			this.b(A_1);
		}

		// Token: 0x06000DAF RID: 3503 RVA: 0x000671D9 File Offset: 0x000653D9
		private new void b(object A_1, EventArgs A_2)
		{
			this.OnSelectedFilterChanged(A_2);
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x000671E4 File Offset: 0x000653E4
		private new void b(Control A_1)
		{
			if (A_1 != null)
			{
				Rectangle bounds = A_1.Bounds;
				if (A_1 is TextBox)
				{
					bounds.Inflate(3, 2);
				}
				Point point = bounds.Location;
				point = A_1.Parent.PointToScreen(point);
				point = this.a.PointToClient(point);
				bounds.Location = point;
				Point location = bounds.Location;
				if (bounds.Right > this.a.ClientRectangle.Right)
				{
					location.X = this.a.ClientRectangle.Right - bounds.Width;
				}
				if (location.X < 0)
				{
					location.X = 0;
				}
				if (bounds.Bottom > this.a.ClientRectangle.Bottom)
				{
					location.Y = this.a.ClientRectangle.Bottom - bounds.Height;
				}
				if (location.Y < 0)
				{
					location.Y = 0;
				}
				this.a(this.a + (bounds.X - location.X));
				this.b(this.b + (bounds.Y - location.Y));
			}
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x0006731C File Offset: 0x0006551C
		[MethodImpl(MethodImplOptions.Synchronized)]
		public new void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x00067335 File Offset: 0x00065535
		[MethodImpl(MethodImplOptions.Synchronized)]
		public new void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x0006734E File Offset: 0x0006554E
		protected virtual void OnSelectedFilterChanged(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x00067365 File Offset: 0x00065565
		private void c(object A_1, EventArgs A_2)
		{
			this.OnChanged(A_2);
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x0006736E File Offset: 0x0006556E
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void c(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Combine(this.b, A_1);
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x00067387 File Offset: 0x00065587
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void d(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Remove(this.b, A_1);
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x000673A0 File Offset: 0x000655A0
		protected virtual void OnChanged(EventArgs e)
		{
			if (this.b != null)
			{
				this.b(this, e);
			}
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x000673B7 File Offset: 0x000655B7
		private void d(object A_1, EventArgs A_2)
		{
			this.c();
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x000673BF File Offset: 0x000655BF
		protected override void OnClientResize()
		{
			base.OnClientResize();
			if (this.a != null)
			{
				this.a.Bounds = base.ClientRectangle;
			}
			this.c();
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x000673E6 File Offset: 0x000655E6
		protected override void OnPaint(PaintEventArgs e)
		{
			base.a(e.Graphics, null);
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x000673F8 File Offset: 0x000655F8
		private new Rectangle b()
		{
			if (this.a == null)
			{
				return Rectangle.Empty;
			}
			Rectangle bounds = this.a.Bounds;
			bounds.Inflate(2, 4);
			bounds.Offset(-bounds.Left, -bounds.Top);
			return bounds;
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x00067440 File Offset: 0x00065640
		private void c()
		{
			if (this.a == null)
			{
				return;
			}
			Rectangle rectangle = this.b();
			Rectangle clientRectangle = base.ClientRectangle;
			if (rectangle.Width > clientRectangle.Width)
			{
				base.b(true);
				base.a(0, this.b().Width, base.ClientRectangle.Width, this.a);
			}
			else
			{
				this.a(0);
				base.b(false);
			}
			if (rectangle.Height > clientRectangle.Height)
			{
				base.a(true);
				base.b(0, this.b().Height, base.ClientRectangle.Height, this.b);
				return;
			}
			this.b(0);
			base.a(false);
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x00067505 File Offset: 0x00065705
		private int d()
		{
			return this.a;
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x0006750D File Offset: 0x0006570D
		private new void a(int A_1)
		{
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			base.n().d(A_1);
			this.a = base.n().j();
			this.a.Left = -(this.a - 2);
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x00067547 File Offset: 0x00065747
		private new int e()
		{
			return this.b;
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x0006754F File Offset: 0x0006574F
		private new void b(int A_1)
		{
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			base.o().d(A_1);
			this.b = base.o().j();
			this.a.Top = -(this.b - 4);
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x0006758C File Offset: 0x0006578C
		protected override void OnScrollBarScroll(int scrollCode)
		{
			switch (scrollCode)
			{
			case 0:
			case 1:
				this.b(base.o().j());
				return;
			default:
				switch (scrollCode)
				{
				case 7:
				case 8:
					this.a(base.n().j());
					return;
				default:
					return;
				}
				break;
			}
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x000675DD File Offset: 0x000657DD
		public new ScheduleFilterCondition f()
		{
			return this.a.f();
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x000675EA File Offset: 0x000657EA
		public new void a(ScheduleFilterCondition A_1)
		{
			this.a.a(A_1);
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x000675F8 File Offset: 0x000657F8
		public Schedule g()
		{
			return this.a.a();
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x00067605 File Offset: 0x00065805
		public new void a(Schedule A_1)
		{
			this.a.a(A_1);
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x00067613 File Offset: 0x00065813
		public new ScheduleFilterCondition h()
		{
			return this.a.u();
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x00067620 File Offset: 0x00065820
		public new void b(ScheduleFilterCondition A_1)
		{
			this.a.e(A_1);
			JNSK jnsk = this.a.c(A_1);
			if (jnsk != null)
			{
				this.a(jnsk);
			}
		}

		// Token: 0x040006C7 RID: 1735
		private new JNSK a;

		// Token: 0x040006C8 RID: 1736
		private new Panel a;

		// Token: 0x040006C9 RID: 1737
		private new EventHandler a;

		// Token: 0x040006CA RID: 1738
		private new EventHandler b;

		// Token: 0x040006CB RID: 1739
		private new int a;

		// Token: 0x040006CC RID: 1740
		private new int b;
	}
}
