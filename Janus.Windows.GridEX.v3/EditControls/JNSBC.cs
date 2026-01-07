using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x020000DB RID: 219
	internal class JNSBC : ScrollableBase
	{
		// Token: 0x06001629 RID: 5673 RVA: 0x00088B7C File Offset: 0x00086D7C
		internal JNSBC()
		{
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			this.a();
		}

		// Token: 0x0600162A RID: 5674 RVA: 0x00088B94 File Offset: 0x00086D94
		private new void a()
		{
			long num = DateTime.Now.Ticks;
			this.a = new Panel();
			this.a = new JNSBA();
			this.a.Location = new Point(2, 4);
			this.a.Resize += this.d;
			this.a.c(new EventHandler(this.b));
			this.a.a(new EventHandler(this.c));
			this.a.e(new EventHandler(this.a));
			this.a.Controls.Add(this.a);
			base.Controls.Add(this.a);
			base.ThemedAreas = ThemedArea.None;
			this.a.ButtonAppearance = ButtonAppearance.Light3D;
			num = DateTime.Now.Ticks - num;
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x00088C80 File Offset: 0x00086E80
		private new void a(object A_1, EventArgs A_2)
		{
			Control a_ = this.a.j();
			this.a(a_);
		}

		// Token: 0x0600162C RID: 5676 RVA: 0x00088CA0 File Offset: 0x00086EA0
		private new void a(Control A_1)
		{
			this.b(A_1);
		}

		// Token: 0x0600162D RID: 5677 RVA: 0x00088CA9 File Offset: 0x00086EA9
		private new void b(object A_1, EventArgs A_2)
		{
			this.a(A_2);
		}

		// Token: 0x0600162E RID: 5678 RVA: 0x00088CB4 File Offset: 0x00086EB4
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
				point = JNSDI.b(A_1).PointToScreen(point);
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

		// Token: 0x0600162F RID: 5679 RVA: 0x00088DEC File Offset: 0x00086FEC
		[MethodImpl(MethodImplOptions.Synchronized)]
		public new void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06001630 RID: 5680 RVA: 0x00088E05 File Offset: 0x00087005
		[MethodImpl(MethodImplOptions.Synchronized)]
		public new void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x00088E1E File Offset: 0x0008701E
		private new void a(EventArgs A_1)
		{
			if (this.a != null)
			{
				this.a(this, A_1);
			}
		}

		// Token: 0x06001632 RID: 5682 RVA: 0x00088E35 File Offset: 0x00087035
		private void c(object A_1, EventArgs A_2)
		{
			this.b(A_2);
		}

		// Token: 0x06001633 RID: 5683 RVA: 0x00088E3E File Offset: 0x0008703E
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void c(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Combine(this.b, A_1);
		}

		// Token: 0x06001634 RID: 5684 RVA: 0x00088E57 File Offset: 0x00087057
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void d(EventHandler A_1)
		{
			this.b = (EventHandler)Delegate.Remove(this.b, A_1);
		}

		// Token: 0x06001635 RID: 5685 RVA: 0x00088E70 File Offset: 0x00087070
		private new void b(EventArgs A_1)
		{
			if (this.b != null)
			{
				this.b(this, A_1);
			}
		}

		// Token: 0x06001636 RID: 5686 RVA: 0x00088E87 File Offset: 0x00087087
		private void d(object A_1, EventArgs A_2)
		{
			this.c();
		}

		// Token: 0x06001637 RID: 5687 RVA: 0x00088E8F File Offset: 0x0008708F
		protected override void OnClientResize()
		{
			base.OnClientResize();
			if (this.a != null)
			{
				this.a.Bounds = base.ClientRectangle;
			}
			this.c();
		}

		// Token: 0x06001638 RID: 5688 RVA: 0x00088EB6 File Offset: 0x000870B6
		protected override void OnPaint(PaintEventArgs e)
		{
			base.a(e.Graphics);
		}

		// Token: 0x06001639 RID: 5689 RVA: 0x00088EC4 File Offset: 0x000870C4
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

		// Token: 0x0600163A RID: 5690 RVA: 0x00088F0C File Offset: 0x0008710C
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

		// Token: 0x0600163B RID: 5691 RVA: 0x00088FD1 File Offset: 0x000871D1
		private new int d()
		{
			return this.a;
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x00088FD9 File Offset: 0x000871D9
		private new void a(int A_1)
		{
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			base.j().e(A_1);
			this.a = base.j().g();
			this.a.Left = -(this.a - 2);
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x00089013 File Offset: 0x00087213
		private int e()
		{
			return this.b;
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x0008901B File Offset: 0x0008721B
		private new void b(int A_1)
		{
			if (A_1 < 0)
			{
				A_1 = 0;
			}
			base.k().e(A_1);
			this.b = base.k().g();
			this.a.Top = -(this.b - 4);
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x00089058 File Offset: 0x00087258
		protected internal override void OnScrollBarScroll(int scrollCode)
		{
			switch (scrollCode)
			{
			case 0:
			case 1:
				this.b(base.k().g());
				return;
			case 2:
			case 3:
				this.a(base.j().g());
				return;
			default:
				return;
			}
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x000890A1 File Offset: 0x000872A1
		public GridEXFilterCondition f()
		{
			return this.a.f();
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x000890AE File Offset: 0x000872AE
		public new void a(GridEXFilterCondition A_1)
		{
			this.a.a(A_1);
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x000890BC File Offset: 0x000872BC
		public GridEXTable g()
		{
			return this.a.a();
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x000890C9 File Offset: 0x000872C9
		public new void a(GridEXTable A_1)
		{
			this.a.a(A_1);
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x000890D7 File Offset: 0x000872D7
		public new GridEXFilterCondition h()
		{
			return this.a.u();
		}

		// Token: 0x06001645 RID: 5701 RVA: 0x000890E4 File Offset: 0x000872E4
		public new void b(GridEXFilterCondition A_1)
		{
			this.a.e(A_1);
			JNSBA jnsba = this.a.c(A_1);
			if (jnsba != null)
			{
				this.a(jnsba);
			}
		}

		// Token: 0x04000828 RID: 2088
		private new JNSBA a;

		// Token: 0x04000829 RID: 2089
		private new Panel a;

		// Token: 0x0400082A RID: 2090
		private new EventHandler a;

		// Token: 0x0400082B RID: 2091
		private new EventHandler b;

		// Token: 0x0400082C RID: 2092
		private new int a;

		// Token: 0x0400082D RID: 2093
		private new int b;
	}
}
