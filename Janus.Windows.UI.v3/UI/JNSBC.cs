using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.EditControls;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI
{
	// Token: 0x020000DE RID: 222
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	[ToolboxItem(false)]
	internal class JNSBC : Control, JNSAB
	{
		// Token: 0x0600191A RID: 6426 RVA: 0x000A1384 File Offset: 0x0009F584
		internal JNSBC()
		{
			this.a();
			this.b();
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.Selectable, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.ContainerControl, true);
			this.j();
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x000A1404 File Offset: 0x0009F604
		protected override void OnControlAdded(ControlEventArgs e)
		{
			base.OnControlAdded(e);
			e.Control.TabStop = false;
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x000A1419 File Offset: 0x0009F619
		private void a()
		{
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x000A141B File Offset: 0x0009F61B
		void JNSAB.OnControlStyleChanged()
		{
			this.a.BackColor = this.a.ControlColor;
			base.Invalidate(true);
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x000A143C File Offset: 0x0009F63C
		private void b()
		{
			this.a = new UIControlAppearance(this);
			this.b = new JNSAQ(ScrollBarType.Vertical);
			this.b.a = this.a;
			this.a = new JNSAQ(ScrollBarType.Horizontal);
			this.a.a = this.a;
			this.a = new Panel();
			this.a.TabStop = false;
			this.b.Visible = false;
			this.b.TabStop = false;
			this.b.a(new ScrollEventHandler(this.a));
			this.b.a(new EventHandler(this.b));
			this.a.TabStop = false;
			this.a.a(new ScrollEventHandler(this.b));
			this.a.a(new EventHandler(this.c));
			this.a.TabStop = false;
			this.a.Resize += this.a;
			this.a.BackColor = SystemColors.Control;
			this.a.Visible = false;
			this.c(SystemColors.Window);
			base.Controls.Add(this.a);
			this.a.Controls.Add(this.a);
			base.Controls.Add(this.b);
		}

		// Token: 0x0600191F RID: 6431 RVA: 0x000A15A8 File Offset: 0x0009F7A8
		private void a(object A_1, EventArgs A_2)
		{
			if (this.RightToLeft == RightToLeft.Yes && this.b)
			{
				this.a.Location = new Point(this.a.ClientRectangle.Left + SystemInformation.VerticalScrollBarWidth, this.a.ClientRectangle.Top);
			}
			else
			{
				this.a.Location = new Point(this.a.ClientRectangle.X, this.a.ClientRectangle.Top);
			}
			if (this.b)
			{
				this.a.Size = new Size(this.a.ClientRectangle.Width - SystemInformation.VerticalScrollBarWidth, this.a.ClientRectangle.Height);
				return;
			}
			this.a.Size = this.a.ClientRectangle.Size;
		}

		// Token: 0x06001920 RID: 6432 RVA: 0x000A16A0 File Offset: 0x0009F8A0
		private void b(object A_1, EventArgs A_2)
		{
			this.OnScrollBarScroll(0);
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x000A16A9 File Offset: 0x0009F8A9
		private void a(object A_1, ScrollEventArgs A_2)
		{
			if (A_2.Type == ScrollEventType.ThumbTrack)
			{
				this.OnScrollBarScroll(1);
			}
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x000A16BB File Offset: 0x0009F8BB
		private void c(object A_1, EventArgs A_2)
		{
			this.OnScrollBarScroll(2);
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x000A16C4 File Offset: 0x0009F8C4
		private void b(object A_1, ScrollEventArgs A_2)
		{
			if (A_2.Type == ScrollEventType.ThumbTrack)
			{
				this.OnScrollBarScroll(3);
			}
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x000A16D6 File Offset: 0x0009F8D6
		public BorderStyle c()
		{
			return this.a;
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x000A16DE File Offset: 0x0009F8DE
		public void a(BorderStyle A_1)
		{
			if (!Enum.IsDefined(typeof(BorderStyle), A_1))
			{
				throw new InvalidEnumArgumentException();
			}
			if (this.a != A_1)
			{
				this.a = A_1;
				this.j();
				base.Invalidate();
			}
		}

		// Token: 0x06001926 RID: 6438 RVA: 0x000A171C File Offset: 0x0009F91C
		public Size d()
		{
			return this.l().Size;
		}

		// Token: 0x06001927 RID: 6439 RVA: 0x000A1738 File Offset: 0x0009F938
		public void a(Size A_1)
		{
			this.e();
			Size clientSize = new Size(A_1.Width + this.a * 2, A_1.Height + this.a * 2);
			this.a(new Rectangle(0, 0, clientSize.Width, clientSize.Height));
			if (this.a)
			{
				clientSize.Height += this.a.Height;
			}
			if (this.b)
			{
				clientSize.Width += this.b.Width;
			}
			base.ClientSize = clientSize;
		}

		// Token: 0x06001928 RID: 6440 RVA: 0x000A17D8 File Offset: 0x0009F9D8
		internal Size b(Size A_1)
		{
			this.e();
			Size result = new Size(A_1.Width + this.a * 2, A_1.Height + this.a * 2);
			if (this.a)
			{
				result.Height += this.a.Height;
			}
			if (this.b)
			{
				result.Width += this.b.Width;
			}
			return result;
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x000A1855 File Offset: 0x0009FA55
		protected override void OnResize(EventArgs e)
		{
			this.j();
			base.OnResize(e);
		}

		// Token: 0x0600192A RID: 6442 RVA: 0x000A1864 File Offset: 0x0009FA64
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x000A1870 File Offset: 0x0009FA70
		private void e()
		{
			switch (this.a)
			{
			case BorderStyle.Flat:
			case BorderStyle.RaisedLight3D:
			case BorderStyle.SunkenLight3D:
				this.a = 1;
				break;
			case BorderStyle.Raised:
			case BorderStyle.Sunken:
				this.a = 2;
				break;
			default:
				this.a = 0;
				break;
			}
			if (this.a != 0 && this.f() && JNSG.a())
			{
				this.a = 2;
			}
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x000A18DC File Offset: 0x0009FADC
		internal void a(Graphics A_1, JNSG A_2)
		{
			if (this.f() && A_2 != null)
			{
				if (this.a != BorderStyle.None)
				{
					JNSG.a(A_1, base.ClientRectangle, true, true);
					return;
				}
			}
			else
			{
				JNSBD.a(A_1, this.a, base.ClientRectangle, this.a);
				this.a.a();
			}
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x000A1930 File Offset: 0x0009FB30
		public bool f()
		{
			return this.c;
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x000A1938 File Offset: 0x0009FB38
		public void a(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.OnVisualStyleChanged();
				base.Invalidate(true);
			}
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x000A1957 File Offset: 0x0009FB57
		internal VisualStyle g()
		{
			return this.a;
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x000A195F File Offset: 0x0009FB5F
		internal void a(VisualStyle A_1)
		{
			if (!Enum.IsDefined(typeof(VisualStyle), A_1))
			{
				throw new InvalidEnumArgumentException();
			}
			if (this.a != A_1)
			{
				this.a = A_1;
				this.OnVisualStyleChanged();
			}
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x000A1994 File Offset: 0x0009FB94
		internal Office2007ColorScheme h()
		{
			return this.a;
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x000A199C File Offset: 0x0009FB9C
		internal void a(Office2007ColorScheme A_1)
		{
			if (!Enum.IsDefined(typeof(Office2007ColorScheme), A_1))
			{
				throw new InvalidEnumArgumentException();
			}
			if (A_1 != this.a)
			{
				this.a = A_1;
				this.OnVisualStyleChanged();
			}
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x000A19D1 File Offset: 0x0009FBD1
		internal Color i()
		{
			return this.a;
		}

		// Token: 0x06001934 RID: 6452 RVA: 0x000A19D9 File Offset: 0x0009FBD9
		internal void a(Color A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.OnVisualStyleChanged();
			}
		}

		// Token: 0x06001935 RID: 6453 RVA: 0x000A19F6 File Offset: 0x0009FBF6
		private void j()
		{
			this.a(base.ClientRectangle);
		}

		// Token: 0x06001936 RID: 6454 RVA: 0x000A1A04 File Offset: 0x0009FC04
		private void a(Rectangle A_1)
		{
			if (this.a == null)
			{
				return;
			}
			base.SuspendLayout();
			this.e();
			int num = 0;
			int num2 = 0;
			Rectangle rectangle = A_1;
			rectangle.Inflate(-this.a, -this.a);
			switch (this.a)
			{
			case Janus.Windows.EditControls.ScrollBars.Automatic:
				this.b = this.d;
				goto IL_73;
			case Janus.Windows.EditControls.ScrollBars.Vertical:
			case Janus.Windows.EditControls.ScrollBars.Both:
				this.b = true;
				goto IL_73;
			}
			this.b = false;
			IL_73:
			this.b.Enabled = (!this.b || this.d);
			switch (this.a)
			{
			case Janus.Windows.EditControls.ScrollBars.Automatic:
				this.a = this.e;
				goto IL_D0;
			case Janus.Windows.EditControls.ScrollBars.Horizontal:
			case Janus.Windows.EditControls.ScrollBars.Both:
				this.a = true;
				goto IL_D0;
			}
			this.a = false;
			IL_D0:
			this.a.Enabled = (!this.a || this.e);
			if (this.b)
			{
				num = SystemInformation.VerticalScrollBarWidth;
			}
			else
			{
				int width = rectangle.Width;
			}
			if (this.a)
			{
				num2 = SystemInformation.HorizontalScrollBarHeight;
			}
			int width2 = rectangle.Width;
			int height = rectangle.Height - num2;
			if (this.RightToLeft == RightToLeft.Yes)
			{
				this.b.Location = new Point(A_1.X, rectangle.Top);
			}
			else
			{
				this.b.Location = new Point(rectangle.Right - num, rectangle.Top);
			}
			this.b.Size = new Size(num, height);
			if (this.a)
			{
				this.a.Location = new Point(rectangle.Left, rectangle.Bottom - num2);
				this.a.Size = new Size(rectangle.Width, num2);
			}
			this.a.Visible = this.a;
			if (this.a)
			{
				rectangle.Height -= this.a.Height;
			}
			switch (this.a)
			{
			case Janus.Windows.EditControls.ScrollBars.Automatic:
				this.a = this.e;
				goto IL_233;
			case Janus.Windows.EditControls.ScrollBars.Horizontal:
			case Janus.Windows.EditControls.ScrollBars.Both:
				this.a = true;
				goto IL_233;
			}
			this.a = false;
			IL_233:
			this.a.Visible = this.a;
			this.a(this.a, new EventArgs());
			this.b.Visible = this.b;
			if (this.b)
			{
				if (this.RightToLeft == RightToLeft.Yes)
				{
					rectangle.X = this.b.Bounds.Right;
				}
				rectangle.Width -= this.b.Width;
			}
			base.ResumeLayout(true);
			if (!rectangle.Equals(this.a))
			{
				this.a = rectangle;
				this.OnClientResize();
			}
		}

		// Token: 0x06001937 RID: 6455 RVA: 0x000A1CEC File Offset: 0x0009FEEC
		internal void k()
		{
			base.Controls.Remove(this.a);
			base.Controls.Add(this.a);
			base.Controls.Remove(this.b);
			base.Controls.Add(this.b);
		}

		// Token: 0x06001938 RID: 6456 RVA: 0x000A1D3D File Offset: 0x0009FF3D
		public Rectangle l()
		{
			return this.a;
		}

		// Token: 0x06001939 RID: 6457 RVA: 0x000A1D45 File Offset: 0x0009FF45
		protected override void OnRightToLeftChanged(EventArgs e)
		{
			base.OnRightToLeftChanged(e);
			this.j();
		}

		// Token: 0x0600193A RID: 6458 RVA: 0x000A1D54 File Offset: 0x0009FF54
		protected virtual void OnClientResize()
		{
		}

		// Token: 0x0600193B RID: 6459 RVA: 0x000A1D56 File Offset: 0x0009FF56
		internal bool m()
		{
			return this.d;
		}

		// Token: 0x0600193C RID: 6460 RVA: 0x000A1D5E File Offset: 0x0009FF5E
		internal void b(bool A_1)
		{
			if (this.d == A_1)
			{
				return;
			}
			this.d = A_1;
			this.j();
		}

		// Token: 0x0600193D RID: 6461 RVA: 0x000A1D77 File Offset: 0x0009FF77
		internal bool n()
		{
			return this.e;
		}

		// Token: 0x0600193E RID: 6462 RVA: 0x000A1D7F File Offset: 0x0009FF7F
		internal void c(bool A_1)
		{
			if (this.e == A_1)
			{
				return;
			}
			this.e = A_1;
			this.j();
		}

		// Token: 0x0600193F RID: 6463 RVA: 0x000A1D98 File Offset: 0x0009FF98
		internal void a(int A_1, int A_2, int A_3, int A_4)
		{
			try
			{
				this.a.b(A_1);
				this.a.c(A_2);
				if (A_3 > 0)
				{
					this.a.a(A_3);
				}
				this.a.d(A_4);
			}
			catch
			{
			}
		}

		// Token: 0x06001940 RID: 6464 RVA: 0x000A1DF0 File Offset: 0x0009FFF0
		internal JNSAQ o()
		{
			return this.a;
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x000A1DF8 File Offset: 0x0009FFF8
		internal void b(int A_1, int A_2, int A_3, int A_4)
		{
			try
			{
				this.b.b(A_1);
				this.b.c(A_2);
				if (A_3 > 0)
				{
					this.b.a(A_3);
				}
				else
				{
					this.b.a(1);
				}
				this.b.d(A_4);
			}
			catch
			{
			}
		}

		// Token: 0x06001942 RID: 6466 RVA: 0x000A1E60 File Offset: 0x000A0060
		internal JNSAQ p()
		{
			return this.b;
		}

		// Token: 0x06001943 RID: 6467 RVA: 0x000A1E68 File Offset: 0x000A0068
		public Janus.Windows.EditControls.ScrollBars q()
		{
			return this.a;
		}

		// Token: 0x06001944 RID: 6468 RVA: 0x000A1E70 File Offset: 0x000A0070
		public void a(Janus.Windows.EditControls.ScrollBars A_1)
		{
			if (this.a == A_1)
			{
				return;
			}
			this.a = A_1;
			this.j();
		}

		// Token: 0x06001945 RID: 6469 RVA: 0x000A1E89 File Offset: 0x000A0089
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal virtual void OnScrollBarScroll(int ScrollCode)
		{
		}

		// Token: 0x06001946 RID: 6470 RVA: 0x000A1E8B File Offset: 0x000A008B
		internal bool r()
		{
			return this.f;
		}

		// Token: 0x06001947 RID: 6471 RVA: 0x000A1E93 File Offset: 0x000A0093
		internal void d(bool A_1)
		{
			this.f = A_1;
		}

		// Token: 0x06001948 RID: 6472 RVA: 0x000A1E9C File Offset: 0x000A009C
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected internal virtual void OnNavigatorMoveToRow(int row)
		{
		}

		// Token: 0x06001949 RID: 6473 RVA: 0x000A1E9E File Offset: 0x000A009E
		public UIControlAppearance s()
		{
			return this.a;
		}

		// Token: 0x0600194A RID: 6474 RVA: 0x000A1EA8 File Offset: 0x000A00A8
		internal void a(UIControlAppearance A_1)
		{
			this.a = A_1;
			try
			{
				this.a.BackColor = this.a.ControlColor;
				this.b.a = A_1;
				this.a.a = A_1;
			}
			catch
			{
			}
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x000A1F00 File Offset: 0x000A0100
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			base.Invalidate();
		}

		// Token: 0x0600194C RID: 6476 RVA: 0x000A1F0F File Offset: 0x000A010F
		public Color t()
		{
			return this.b;
		}

		// Token: 0x0600194D RID: 6477 RVA: 0x000A1F17 File Offset: 0x000A0117
		public void b(Color A_1)
		{
			if (!this.b.Equals(A_1))
			{
				this.b = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x0600194E RID: 6478 RVA: 0x000A1F3F File Offset: 0x000A013F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void u()
		{
			this.b(Color.Empty);
		}

		// Token: 0x0600194F RID: 6479 RVA: 0x000A1F4C File Offset: 0x000A014C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool v()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06001950 RID: 6480 RVA: 0x000A1F5C File Offset: 0x000A015C
		Color JNSAB.FlatBorderColor
		{
			get
			{
				return this.t();
			}
		}

		// Token: 0x06001951 RID: 6481 RVA: 0x000A1F64 File Offset: 0x000A0164
		protected override void OnMouseWheel(MouseEventArgs e)
		{
			base.OnMouseWheel(e);
			this.a(e.Delta);
		}

		// Token: 0x06001952 RID: 6482 RVA: 0x000A1F7C File Offset: 0x000A017C
		internal void a(int A_1)
		{
			if (A_1 < 0)
			{
				if (this.m())
				{
					JNSAQ jnsaq = this.b;
					jnsaq.d(jnsaq.j() + this.b.k() * SystemInformation.MouseWheelScrollLines);
					return;
				}
			}
			else if (A_1 > 0 && this.m())
			{
				JNSAQ jnsaq2 = this.b;
				jnsaq2.d(jnsaq2.j() - this.b.k() * SystemInformation.MouseWheelScrollLines);
			}
		}

		// Token: 0x06001953 RID: 6483 RVA: 0x000A1FE8 File Offset: 0x000A01E8
		protected virtual void OnVisualStyleChanged()
		{
			if (this.b != null)
			{
				this.b.b(this.f());
				this.b.a(this.g());
				this.b.a(this.h());
				this.b.a(this.i());
			}
			if (this.a != null)
			{
				this.a.b(this.f());
				this.a.a(this.g());
				this.a.a(this.h());
				this.a.a(this.i());
			}
		}

		// Token: 0x06001954 RID: 6484 RVA: 0x000A208D File Offset: 0x000A028D
		public Color w()
		{
			return base.BackColor;
		}

		// Token: 0x06001955 RID: 6485 RVA: 0x000A2095 File Offset: 0x000A0295
		public void c(Color A_1)
		{
			base.BackColor = A_1;
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x000A20A0 File Offset: 0x000A02A0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool x()
		{
			return !this.w().Equals(SystemColors.Window);
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x000A20CE File Offset: 0x000A02CE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void y()
		{
			this.c(SystemColors.Window);
		}

		// Token: 0x04000A11 RID: 2577
		internal const int _Deleted;

		// Token: 0x04000A12 RID: 2578
		internal const int $FD$5E2;

		// Token: 0x04000A13 RID: 2579
		internal const int $FD$5E3;

		// Token: 0x04000A14 RID: 2580
		internal const int $FD$5E4;

		// Token: 0x04000A15 RID: 2581
		private JNSAQ a;

		// Token: 0x04000A16 RID: 2582
		internal Panel a;

		// Token: 0x04000A17 RID: 2583
		private JNSAQ b;

		// Token: 0x04000A18 RID: 2584
		private BorderStyle a = BorderStyle.SunkenLight3D;

		// Token: 0x04000A19 RID: 2585
		private Rectangle a;

		// Token: 0x04000A1A RID: 2586
		private bool a;

		// Token: 0x04000A1B RID: 2587
		private bool b;

		// Token: 0x04000A1C RID: 2588
		internal int a;

		// Token: 0x04000A1D RID: 2589
		private bool c = true;

		// Token: 0x04000A1E RID: 2590
		private VisualStyle a = VisualStyle.Standard;

		// Token: 0x04000A1F RID: 2591
		private Office2007ColorScheme a;

		// Token: 0x04000A20 RID: 2592
		private Color a;

		// Token: 0x04000A21 RID: 2593
		private bool d;

		// Token: 0x04000A22 RID: 2594
		private bool e;

		// Token: 0x04000A23 RID: 2595
		private Janus.Windows.EditControls.ScrollBars a = Janus.Windows.EditControls.ScrollBars.Automatic;

		// Token: 0x04000A24 RID: 2596
		private bool f;

		// Token: 0x04000A25 RID: 2597
		private UIControlAppearance a;

		// Token: 0x04000A26 RID: 2598
		private Color b = Color.Empty;
	}
}
