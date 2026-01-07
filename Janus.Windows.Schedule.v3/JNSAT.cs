using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000B9 RID: 185
	internal class JNSAT : Control
	{
		// Token: 0x06000E06 RID: 3590 RVA: 0x0006A668 File Offset: 0x00068868
		public JNSAT(Schedule schedule, string text, FindButtonType buttonType)
		{
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.Selectable, false);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
			this.b();
			this.BackColor = Color.Transparent;
			this.Text = text;
			this.a = schedule;
			this.a = buttonType;
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x0006A6D9 File Offset: 0x000688D9
		internal bool a()
		{
			return this.b;
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x0006A6E1 File Offset: 0x000688E1
		internal void a(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x0006A6F9 File Offset: 0x000688F9
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.a(false);
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x0006A709 File Offset: 0x00068909
		protected override void OnMouseEnter(EventArgs e)
		{
			base.OnMouseEnter(e);
			this.a(true);
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0006A719 File Offset: 0x00068919
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.a == FindButtonType.FindNext)
			{
				this.a.e(true);
				return;
			}
			this.a.f(true);
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x0006A748 File Offset: 0x00068948
		internal void a(Graphics A_1, bool A_2)
		{
			this.a = A_2;
			if (!A_2)
			{
				this.a = new Rectangle(base.ClientRectangle.Left, base.ClientRectangle.Top + 32, base.ClientRectangle.Width, base.ClientRectangle.Height - 64);
				return;
			}
			this.a = Rectangle.Empty;
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x0006A7B4 File Offset: 0x000689B4
		protected override void OnPaint(PaintEventArgs e)
		{
			this.a.aM().a(e.Graphics, this);
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x0006A7CD File Offset: 0x000689CD
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x0006A7EC File Offset: 0x000689EC
		private void b()
		{
			this.a = new Container();
		}

		// Token: 0x040006EC RID: 1772
		internal Schedule a;

		// Token: 0x040006ED RID: 1773
		internal FindButtonType a;

		// Token: 0x040006EE RID: 1774
		internal bool a;

		// Token: 0x040006EF RID: 1775
		internal Rectangle a;

		// Token: 0x040006F0 RID: 1776
		private bool b;

		// Token: 0x040006F1 RID: 1777
		private IContainer a;
	}
}
