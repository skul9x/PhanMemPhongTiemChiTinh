using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.ButtonBar.Internal;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000037 RID: 55
	[ToolboxItem(false)]
	internal class JNSN : Control
	{
		// Token: 0x06000453 RID: 1107 RVA: 0x0002034E File Offset: 0x0001E54E
		public JNSN()
		{
			this.j();
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00020384 File Offset: 0x0001E584
		internal JNSN(ButtonBar owner, int direction, ButtonBarOrientation orientation, GroupAppearance groupHeaderStyle, BorderStyle border, Color flatBorderColor, ImageList imageList)
		{
			this.j();
			this.a = owner;
			this.a = direction;
			this.a = orientation;
			this.b(groupHeaderStyle);
			this.a = border;
			this.a.g(flatBorderColor);
			this.a.a(this.a.I());
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			this.a = imageList;
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x0002042A File Offset: 0x0001E62A
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00020449 File Offset: 0x0001E649
		public ButtonBarOrientation a()
		{
			return this.a;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00020451 File Offset: 0x0001E651
		public void a(ButtonBarOrientation A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00020469 File Offset: 0x0001E669
		public GroupAppearance b()
		{
			return this.a;
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00020471 File Offset: 0x0001E671
		public void a(GroupAppearance A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00020489 File Offset: 0x0001E689
		internal bool c()
		{
			return this.a;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00020494 File Offset: 0x0001E694
		internal void a(bool A_1)
		{
			this.a = A_1;
			if (!this.a)
			{
				this.b = false;
				this.a.Stop();
				this.a.Dispose();
			}
			if (this.a == ScrollLocation.ItemsLevel)
			{
				base.Visible = A_1;
			}
			base.Invalidate();
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x000204E3 File Offset: 0x0001E6E3
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.c(false);
			this.b(false);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x000204FA File Offset: 0x0001E6FA
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (this.a)
			{
				this.b(true);
				this.OnScroll(new EventArgs());
				if (this.a)
				{
					this.a.Start();
				}
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00020530 File Offset: 0x0001E730
		protected override void OnMouseUp(MouseEventArgs e)
		{
			this.b(false);
			base.OnMouseUp(e);
			this.a.Stop();
			this.a.Dispose();
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00020558 File Offset: 0x0001E758
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (e.Button == MouseButtons.Left && this.a)
			{
				if (!base.ClientRectangle.Contains(e.X, e.Y))
				{
					if (this.b)
					{
						this.b(false);
						this.a.Stop();
						this.a.Dispose();
					}
				}
				else if (!this.b)
				{
					this.b(true);
					this.a.Start();
				}
			}
			if (this.a.Contains(e.X, e.Y))
			{
				this.c(true);
				return;
			}
			this.c(false);
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00020606 File Offset: 0x0001E806
		public bool d()
		{
			return this.b;
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0002060E File Offset: 0x0001E80E
		public void b(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00020626 File Offset: 0x0001E826
		public GroupAppearance e()
		{
			return this.b;
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0002062E File Offset: 0x0001E82E
		public void b(GroupAppearance A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00020646 File Offset: 0x0001E846
		internal BorderStyle f()
		{
			return this.a;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0002064E File Offset: 0x0001E84E
		internal void a(BorderStyle A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00020668 File Offset: 0x0001E868
		private void a(Graphics A_1)
		{
			if (this.a == null)
			{
				this.a = new JNSL(this.a.VisualStyle, this.a.Office2007ColorScheme, this.a.Office2007CustomColor);
			}
			VisualStyle visualStyle = this.a.c(ThemedArea.ScrollButton);
			ScrollType scrollType = ScrollType.Up;
			float a_ = 90f;
			if (this.a == ButtonBarOrientation.Horizontal)
			{
				a_ = 0f;
				if (this.a > 0)
				{
					scrollType = ScrollType.Right;
				}
				else
				{
					scrollType = ScrollType.Left;
				}
			}
			else if (this.a > 0)
			{
				scrollType = ScrollType.Down;
			}
			if (this.a == ScrollLocation.GroupsLevel || JNSJ.a(visualStyle))
			{
				Image a_2 = null;
				switch (scrollType)
				{
				case ScrollType.Down:
					a_2 = this.a.Images[0];
					break;
				case ScrollType.Up:
					a_2 = this.a.Images[1];
					break;
				case ScrollType.Left:
					a_2 = this.a.Images[2];
					break;
				case ScrollType.Right:
					a_2 = this.a.Images[3];
					break;
				}
				Color a_3 = this.a.GroupsStateStyles.FormatStyle.a(this.a.M());
				this.a.a(A_1, base.ClientRectangle, a_2, visualStyle, this.b, this.c, this.a, a_3, a_, this.a);
			}
			else
			{
				switch (scrollType)
				{
				case ScrollType.Down:
					this.a.b(A_1, base.ClientRectangle, this.c, this.b, !this.a);
					break;
				case ScrollType.Up:
					this.a.a(A_1, base.ClientRectangle, this.c, this.b, !this.a);
					break;
				case ScrollType.Left:
					this.a.d(A_1, base.ClientRectangle, this.c, this.b, !this.a);
					break;
				case ScrollType.Right:
					this.a.c(A_1, base.ClientRectangle, this.c, this.b, !this.a);
					break;
				}
			}
			this.a.a();
			this.a = null;
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00020894 File Offset: 0x0001EA94
		private ButtonBarFormatStyle g()
		{
			ButtonBarStateStyles buttonBarStateStyles = new ButtonBarStateStyles(this.a.GroupsStateStyles);
			if (this.a == ScrollLocation.GroupsLevel && this.a.SelectedGroup != null)
			{
				buttonBarStateStyles = buttonBarStateStyles.a(this.a.SelectedGroup.StateStyles);
			}
			ButtonBarFormatStyle buttonBarFormatStyle = this.a.L();
			buttonBarFormatStyle = buttonBarFormatStyle.a(buttonBarStateStyles.FormatStyle);
			if (!this.a)
			{
				buttonBarFormatStyle = buttonBarFormatStyle.a(buttonBarStateStyles.DisabledFormatStyle);
			}
			else if (this.b && this.c)
			{
				buttonBarFormatStyle = buttonBarFormatStyle.a(buttonBarStateStyles.PressedFormatStyle);
			}
			else if (this.b)
			{
				buttonBarFormatStyle = buttonBarFormatStyle.a(buttonBarStateStyles.SelectedFormatStyle);
			}
			else if (this.c)
			{
				buttonBarFormatStyle = buttonBarFormatStyle.a(buttonBarStateStyles.HotFormatStyle);
			}
			buttonBarFormatStyle.BackColorAlphaMode = AlphaMode.Opaque;
			buttonBarFormatStyle.ForeColorAlphaMode = AlphaMode.Opaque;
			return buttonBarFormatStyle;
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00020968 File Offset: 0x0001EB68
		private void b(Graphics A_1)
		{
			ButtonBarFormatStyle buttonBarFormatStyle = this.g();
			Rectangle a_ = this.a;
			VisualStyle a_2 = this.a.c(ThemedArea.ScrollButton);
			this.a.a(buttonBarFormatStyle.BackColor);
			this.a.d(buttonBarFormatStyle.a(this.a.M()));
			GroupAppearance a_3 = this.b;
			if (JNSJ.a(a_2))
			{
				a_3 = GroupAppearance.Flat;
			}
			this.a.a(A_1, a_, this.c, this.b, a_3, this.a, buttonBarFormatStyle);
			if (this.a == ButtonBarOrientation.Horizontal)
			{
				this.a.b(A_1, a_, this.a, this.b, this.c, this.a, this.b);
			}
			else
			{
				this.a.a(A_1, a_, this.a, this.b, this.c, this.a, this.b);
			}
			this.a.g();
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00020A5C File Offset: 0x0001EC5C
		public bool h()
		{
			return this.c;
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00020A64 File Offset: 0x0001EC64
		public void c(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00020A7C File Offset: 0x0001EC7C
		protected override void OnPaintBackground(PaintEventArgs e)
		{
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00020A7E File Offset: 0x0001EC7E
		public bool i()
		{
			return this.d;
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x00020A86 File Offset: 0x0001EC86
		public void d(bool A_1)
		{
			this.d = A_1;
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00020A90 File Offset: 0x0001EC90
		protected override void OnPaint(PaintEventArgs e)
		{
			this.a = base.ClientRectangle;
			this.a.c(ThemedArea.ScrollButton);
			if (this.a.a(ThemedArea.ScrollButton))
			{
				this.a(e.Graphics);
				return;
			}
			this.b(e.Graphics);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00020ADF File Offset: 0x0001ECDF
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void a(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00020AF8 File Offset: 0x0001ECF8
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void b(EventHandler A_1)
		{
			this.a = (EventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00020B11 File Offset: 0x0001ED11
		protected virtual void OnScroll(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00020B28 File Offset: 0x0001ED28
		private void j()
		{
			this.a = new Container();
			this.a = new Timer(this.a);
			this.a.Interval = 150;
			this.a.Tick += this.a;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00020B78 File Offset: 0x0001ED78
		protected void a(object A_1, EventArgs A_2)
		{
			this.OnScroll(new EventArgs());
		}

		// Token: 0x04000244 RID: 580
		private Container a;

		// Token: 0x04000245 RID: 581
		private Timer a;

		// Token: 0x04000246 RID: 582
		private ButtonBar a;

		// Token: 0x04000247 RID: 583
		private ImageList a;

		// Token: 0x04000248 RID: 584
		private JNSL a;

		// Token: 0x04000249 RID: 585
		private ButtonBarOrientation a;

		// Token: 0x0400024A RID: 586
		private GroupAppearance a;

		// Token: 0x0400024B RID: 587
		public ScrollLocation a;

		// Token: 0x0400024C RID: 588
		internal int a;

		// Token: 0x0400024D RID: 589
		private bool a = true;

		// Token: 0x0400024E RID: 590
		private bool b;

		// Token: 0x0400024F RID: 591
		private GroupAppearance b;

		// Token: 0x04000250 RID: 592
		private BorderStyle a;

		// Token: 0x04000251 RID: 593
		internal JNSQ a = new JNSQ();

		// Token: 0x04000252 RID: 594
		internal int b = 255;

		// Token: 0x04000253 RID: 595
		internal BorderFlags a;

		// Token: 0x04000254 RID: 596
		private Rectangle a = Rectangle.Empty;

		// Token: 0x04000255 RID: 597
		private bool c;

		// Token: 0x04000256 RID: 598
		private bool d;

		// Token: 0x04000257 RID: 599
		private EventHandler a;
	}
}
