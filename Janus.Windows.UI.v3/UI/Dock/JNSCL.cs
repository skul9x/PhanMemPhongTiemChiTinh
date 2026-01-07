using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x0200016F RID: 367
	internal class JNSCL : Control
	{
		// Token: 0x06001DC4 RID: 7620 RVA: 0x000B9D20 File Offset: 0x000B7F20
		internal JNSCL()
		{
			this.f();
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.TabStop = false;
		}

		// Token: 0x06001DC5 RID: 7621 RVA: 0x000B9D7E File Offset: 0x000B7F7E
		public int a()
		{
			return this.a;
		}

		// Token: 0x06001DC6 RID: 7622 RVA: 0x000B9D86 File Offset: 0x000B7F86
		public void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06001DC7 RID: 7623 RVA: 0x000B9D8F File Offset: 0x000B7F8F
		public bool b()
		{
			return this.c;
		}

		// Token: 0x06001DC8 RID: 7624 RVA: 0x000B9D97 File Offset: 0x000B7F97
		public void a(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06001DC9 RID: 7625 RVA: 0x000B9DAF File Offset: 0x000B7FAF
		public int c()
		{
			return this.b;
		}

		// Token: 0x06001DCA RID: 7626 RVA: 0x000B9DB7 File Offset: 0x000B7FB7
		public void b(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06001DCB RID: 7627 RVA: 0x000B9DC0 File Offset: 0x000B7FC0
		public int d()
		{
			return this.c;
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x000B9DC8 File Offset: 0x000B7FC8
		public void c(int A_1)
		{
			this.c = A_1;
		}

		// Token: 0x06001DCD RID: 7629 RVA: 0x000B9DD1 File Offset: 0x000B7FD1
		public int e()
		{
			return this.d;
		}

		// Token: 0x06001DCE RID: 7630 RVA: 0x000B9DDC File Offset: 0x000B7FDC
		public void d(int A_1)
		{
			if (A_1 < this.b)
			{
				A_1 = this.b;
			}
			if (A_1 > this.c)
			{
				A_1 = this.c;
			}
			if (A_1 != this.d)
			{
				this.d = A_1;
				this.OnScroll(EventArgs.Empty);
			}
			if (A_1 > this.c || A_1 < this.b)
			{
				this.h();
			}
		}

		// Token: 0x06001DCF RID: 7631 RVA: 0x000B9E3E File Offset: 0x000B803E
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001DD0 RID: 7632 RVA: 0x000B9E5D File Offset: 0x000B805D
		private void f()
		{
			this.a = new Container();
		}

		// Token: 0x06001DD1 RID: 7633 RVA: 0x000B9E6C File Offset: 0x000B806C
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.a != PanelVisualStyle.Office2003 && this.a != PanelVisualStyle.VS2005 && this.a != PanelVisualStyle.Office2007)
			{
				if (this.c)
				{
					JNSBD.a(e.Graphics, JNSBD.a(ColorName.Control, this.a), base.ClientRectangle, BorderStyle.SunkenLight3D);
					goto IL_2AE;
				}
				using (Pen pen = new Pen(JNSBD.a(ColorName.ControlDark, this.a)))
				{
					JNSBD.a(e.Graphics, pen, base.ClientRectangle);
					goto IL_2AE;
				}
			}
			Color color = Color.Empty;
			Color color2;
			Color color3;
			if (this.a == PanelVisualStyle.Office2007)
			{
				new JNSAX(global::a.a("ᒽᓘᓘᓕᒫᓊᓛ"), this.a, this.a, this.a);
				if (this.c)
				{
					color2 = this.a.a(PanelColors.HotElement);
					color = this.a.a(PanelColors.HotElementGradient);
					color3 = this.a.a(PanelColors.HotElementBorder);
				}
				else
				{
					color2 = this.a.a(PanelColors.OutlookResizeBarGradient);
					color3 = this.a.a(PanelColors.Border);
				}
			}
			else if (this.a && JNSG.a())
			{
				JNSAX jnsax = new JNSAX(global::a.a("ᒽᓘᓘᓕᒫᓊᓛ"), this.a, this.a, this.a);
				if (this.c)
				{
					color2 = jnsax.C;
					color3 = jnsax.c;
				}
				else
				{
					color2 = jnsax.I;
					color3 = jnsax.O;
				}
			}
			else
			{
				Color color4 = JNSBD.a(ColorName.Control, this.a);
				Color color5 = JNSBD.a(ColorName.Highlight, this.a);
				if (this.c)
				{
					color3 = color5;
					Color a_ = JNSBD.a(ColorName.Window, this.a);
					Color a_2 = JNSBD.a(color4, color5, 0.1f);
					color2 = JNSBD.a(a_2, a_, 0.33f);
					float num = (float)(color2.R + color2.G + color2.B) / 3f / 255f;
					if (num >= 0.85f)
					{
						float num2 = num - 0.45f;
						color2 = JNSBD.a(JNSBD.a(a_2, Color.Black, 1f - num2), a_, 0.33f);
					}
				}
				else
				{
					color3 = JNSBD.a(ColorName.ControlDark, this.a);
					color2 = color4;
				}
			}
			Brush brush;
			if (color.IsEmpty)
			{
				brush = new SolidBrush(color2);
			}
			else if (this.b)
			{
				brush = new LinearGradientBrush(base.ClientRectangle, color2, color, LinearGradientMode.Vertical);
			}
			else
			{
				brush = new LinearGradientBrush(base.ClientRectangle, color2, color, LinearGradientMode.Horizontal);
			}
			Pen pen2 = new Pen(color3);
			e.Graphics.FillRectangle(brush, base.ClientRectangle);
			JNSBD.a(e.Graphics, pen2, base.ClientRectangle);
			pen2.Dispose();
			brush.Dispose();
			IL_2AE:
			Image image;
			if (this.a < 0)
			{
				image = JNSBD.a(JNSAC.l());
			}
			else
			{
				image = JNSBD.a(JNSAC.F());
			}
			if (!this.b)
			{
				image.RotateFlip(RotateFlipType.Rotate90FlipX);
			}
			JNSBD.b(e.Graphics, image, base.ClientRectangle);
			base.OnPaint(e);
		}

		// Token: 0x06001DD2 RID: 7634 RVA: 0x000BA188 File Offset: 0x000B8388
		protected override void OnMouseEnter(EventArgs e)
		{
			base.OnMouseEnter(e);
			this.a(true);
			this.g();
		}

		// Token: 0x06001DD3 RID: 7635 RVA: 0x000BA19E File Offset: 0x000B839E
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.a(false);
			this.h();
		}

		// Token: 0x06001DD4 RID: 7636 RVA: 0x000BA1B4 File Offset: 0x000B83B4
		private void g()
		{
			if (this.a == null)
			{
				this.a = new Timer();
				this.a.Interval = 150;
				this.a.Tick += this.a;
				this.a.Enabled = true;
			}
		}

		// Token: 0x06001DD5 RID: 7637 RVA: 0x000BA208 File Offset: 0x000B8408
		private void h()
		{
			if (this.a != null)
			{
				try
				{
					Timer timer = this.a;
					this.a = null;
					timer.Enabled = false;
					timer.Tick -= this.a;
					if (timer != null)
					{
						timer.Dispose();
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06001DD6 RID: 7638 RVA: 0x000BA264 File Offset: 0x000B8464
		private void a(object A_1, EventArgs A_2)
		{
			this.a.Interval = 50;
			this.d(this.e() + this.a());
		}

		// Token: 0x06001DD7 RID: 7639 RVA: 0x000BA286 File Offset: 0x000B8486
		public void a(EventHandler A_1)
		{
			base.Events.AddHandler(JNSCL.a, A_1);
		}

		// Token: 0x06001DD8 RID: 7640 RVA: 0x000BA299 File Offset: 0x000B8499
		public void b(EventHandler A_1)
		{
			base.Events.RemoveHandler(JNSCL.a, A_1);
		}

		// Token: 0x06001DD9 RID: 7641 RVA: 0x000BA2AC File Offset: 0x000B84AC
		protected virtual void OnScroll(EventArgs e)
		{
			EventHandler eventHandler = base.Events[JNSCL.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x04000CC3 RID: 3267
		private Timer a;

		// Token: 0x04000CC4 RID: 3268
		private IContainer a;

		// Token: 0x04000CC5 RID: 3269
		internal PanelVisualStyle a = PanelVisualStyle.Standard;

		// Token: 0x04000CC6 RID: 3270
		internal Office2007ColorScheme a;

		// Token: 0x04000CC7 RID: 3271
		internal Color a;

		// Token: 0x04000CC8 RID: 3272
		internal JanusColorScheme a;

		// Token: 0x04000CC9 RID: 3273
		internal bool a = true;

		// Token: 0x04000CCA RID: 3274
		internal bool b = true;

		// Token: 0x04000CCB RID: 3275
		internal JNSDH a;

		// Token: 0x04000CCC RID: 3276
		private int a;

		// Token: 0x04000CCD RID: 3277
		private bool c;

		// Token: 0x04000CCE RID: 3278
		private int b;

		// Token: 0x04000CCF RID: 3279
		private int c;

		// Token: 0x04000CD0 RID: 3280
		private int d;

		// Token: 0x04000CD1 RID: 3281
		private static readonly object a = new object();
	}
}
