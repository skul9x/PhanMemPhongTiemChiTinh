using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon.Design
{
	// Token: 0x02000086 RID: 134
	internal class JNSAB : Control
	{
		// Token: 0x06000C36 RID: 3126 RVA: 0x00050B2D File Offset: 0x0004ED2D
		public JNSAB(string text, JNSDG colorScheme)
		{
			this.a();
			this.Text = text;
			this.a = colorScheme;
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x00050B4C File Offset: 0x0004ED4C
		protected override void OnPaint(PaintEventArgs e)
		{
			using (Brush brush = new SolidBrush(this.a.x))
			{
				e.Graphics.FillRectangle(brush, base.ClientRectangle);
			}
			this.a(e.Graphics);
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x00050BA4 File Offset: 0x0004EDA4
		private void a(Graphics A_1)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			int width = (int)A_1.MeasureString(this.Text, this.Font).Width + 10;
			Rectangle bounds = new Rectangle(5, 0, width, base.Height);
			bounds.Height++;
			Rectangle rect = bounds;
			rect.Inflate(-1, -1);
			rect.Height++;
			if (rect.Height <= 0 || rect.Width <= 0)
			{
				return;
			}
			using (Brush brush = new LinearGradientBrush(rect, this.a.ak, this.a.al, LinearGradientMode.ForwardDiagonal))
			{
				A_1.FillRectangle(brush, rect);
			}
			Pen pen = new Pen(this.a.y);
			int bottom = bounds.Bottom;
			A_1.DrawArc(pen, bounds.X, bounds.Y, 6, 6, -180, 90);
			A_1.DrawLine(pen, bounds.X + 2, bounds.Y, bounds.Right - 3, bounds.Y);
			A_1.DrawArc(pen, bounds.Right - 7, bounds.Y, 6, 6, -90, 90);
			A_1.DrawLine(pen, bounds.Right - 1, bounds.Y + 2, bounds.Right - 1, bounds.Bottom - 1);
			A_1.DrawLine(pen, bounds.X, bounds.Bottom - 1, bounds.X, bounds.Y + 2);
			Pen pen2 = new Pen(Color.FromArgb(120, this.a.E));
			bounds.Inflate(-1, -1);
			A_1.DrawArc(pen2, bounds.X, bounds.Y, 6, 6, -180, 90);
			A_1.DrawArc(pen2, bounds.Right - 7, bounds.Y, 6, 6, -90, 90);
			A_1.DrawLine(pen2, bounds.X, bounds.Y + 2, bounds.X, bounds.Bottom);
			A_1.DrawLine(pen2, bounds.Right - 1, bounds.Y + 2, bounds.Right - 1, bounds.Bottom);
			A_1.DrawLine(pen2, bounds.X, bounds.Bottom - 1, bounds.X - 1, bounds.Bottom);
			A_1.DrawLine(pen2, bounds.Right - 1, bounds.Bottom - 1, bounds.Right, bounds.Bottom);
			Pen pen3 = new Pen(Color.FromArgb(80, Color.White));
			A_1.DrawLine(pen3, bounds.X + 2, bounds.Y, bounds.Right - 3, bounds.Y);
			bounds.Inflate(-1, -1);
			bounds.Height++;
			A_1.DrawLine(pen3, bounds.X, bounds.Y + 1, bounds.X, bounds.Bottom);
			A_1.DrawLine(pen3, bounds.Right - 1, bounds.Y + 1, bounds.Right - 1, bounds.Bottom);
			A_1.DrawArc(pen3, bounds.X, bounds.Y, 6, 6, -180, 90);
			A_1.DrawArc(pen3, bounds.Right - 7, bounds.Y, 6, 6, -90, 90);
			bounds = base.Bounds;
			bounds.X--;
			Color d = this.a.D;
			Brush brush2 = new LinearGradientBrush(bounds, Color.FromArgb(10, d), Color.FromArgb(20, d), LinearGradientMode.Vertical);
			Pen pen4 = new Pen(brush2);
			A_1.DrawLine(pen4, bounds.X, bounds.Y + 2, bounds.X, bounds.Bottom - 1);
			A_1.DrawLine(pen4, bounds.Right + 2, bounds.Y + 4, bounds.Right + 2, bounds.Bottom - 1);
			brush2.Dispose();
			pen4.Dispose();
			brush2 = new LinearGradientBrush(bounds, Color.FromArgb(5, d), Color.FromArgb(15, d), LinearGradientMode.Vertical);
			pen4 = new Pen(brush2);
			A_1.DrawLine(pen4, bounds.X - 1, bounds.Y + 3, bounds.X - 1, bounds.Bottom - 1);
			A_1.DrawArc(pen4, bounds.X, bounds.Y, 6, 6, -180, 90);
			bounds.X++;
			brush2.Dispose();
			pen4.Dispose();
			brush2 = new LinearGradientBrush(bounds, Color.FromArgb(50, d), Color.FromArgb(60, d), LinearGradientMode.Vertical);
			pen4 = new Pen(brush2);
			A_1.DrawLine(pen4, bounds.Right, bounds.Y + 2, bounds.Right, bounds.Bottom - 1);
			A_1.DrawArc(pen4, bounds.Right - 7, bounds.Y, 6, 6, -90, 90);
			pen4.Dispose();
			brush2.Dispose();
			pen2.Dispose();
			pen2.Dispose();
			pen.Dispose();
			A_1.SmoothingMode = smoothingMode;
			bounds = new Rectangle(5, 0, width, base.Height);
			StringFormat stringFormat = new StringFormat();
			stringFormat.LineAlignment = StringAlignment.Center;
			stringFormat.Alignment = StringAlignment.Center;
			A_1.DrawString(this.Text, this.Font, Brushes.Black, bounds, stringFormat);
			stringFormat.Dispose();
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x0005113C File Offset: 0x0004F33C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x0005115B File Offset: 0x0004F35B
		private void a()
		{
			this.a = new Container();
		}

		// Token: 0x0400064B RID: 1611
		private JNSDG a;

		// Token: 0x0400064C RID: 1612
		private IContainer a;
	}
}
