using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Schedule
{
	// Token: 0x020000BA RID: 186
	internal class JNSAS : Control
	{
		// Token: 0x06000E10 RID: 3600 RVA: 0x0006A7FC File Offset: 0x000689FC
		internal JNSAS(Schedule schedule, DateTime date, int direction, HiddenAppointmentMode mode)
		{
			this.a = schedule;
			this.a = date;
			this.a = direction;
			this.a = mode;
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			this.c();
			if (schedule.f() != null)
			{
				this.BackColor = schedule.f().InfoColor;
				this.ForeColor = schedule.f().ControlTextColor;
				return;
			}
			this.BackColor = SystemColors.Info;
			this.ForeColor = SystemColors.ControlText;
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x0006A892 File Offset: 0x00068A92
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x0006A8B1 File Offset: 0x00068AB1
		public int a()
		{
			return this.a;
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x0006A8B9 File Offset: 0x00068AB9
		public void a(int A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x0006A8D4 File Offset: 0x00068AD4
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (!this.b())
			{
				if (this.a == HiddenAppointmentMode.Automatic)
				{
					if (base.ClientRectangle.Contains(e.X, e.Y))
					{
						this.a.View = ScheduleView.DayView;
						this.a.Date = this.a;
						this.a.n = true;
						return;
					}
				}
				else
				{
					this.a.i(this.a);
				}
			}
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x0006A94F File Offset: 0x00068B4F
		public bool b()
		{
			return this.a;
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x0006A957 File Offset: 0x00068B57
		public void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000E17 RID: 3607 RVA: 0x0006A960 File Offset: 0x00068B60
		protected override void OnPaint(PaintEventArgs e)
		{
			Brush brush = new SolidBrush(this.BackColor);
			if (!this.a)
			{
				Brush brush2 = new SolidBrush(this.ForeColor);
				Point[] array = new Point[3];
				int left = base.ClientRectangle.Left;
				int top = base.ClientRectangle.Top;
				Rectangle rect;
				if (this.a == 1)
				{
					array[0] = new Point(left + 1, top + 6);
					array[1] = new Point(left + 10, top + 6);
					array[2] = new Point(left + 5, top + 1);
					rect = new Rectangle(left + 10, top + 4, 2, 2);
				}
				else
				{
					array[0] = new Point(left + 2, top + 2);
					array[1] = new Point(left + 9, top + 2);
					array[2] = new Point(left + 5, top + 6);
					rect = new Rectangle(left + 10, top + 2, 2, 2);
				}
				e.Graphics.FillRectangle(brush, left, top, 19, 7);
				using (Pen pen = new Pen(brush2))
				{
					e.Graphics.DrawRectangle(pen, left, top, base.ClientRectangle.Right - 1, base.ClientRectangle.Height - 1);
				}
				e.Graphics.FillPolygon(brush2, array);
				e.Graphics.FillRectangle(brush2, rect);
				rect.X += 3;
				e.Graphics.FillRectangle(brush2, rect);
				rect.X += 3;
				e.Graphics.FillRectangle(brush2, rect);
				brush2.Dispose();
			}
			else
			{
				e.Graphics.FillRectangle(brush, base.ClientRectangle);
				using (Pen pen2 = new Pen(this.ForeColor))
				{
					e.Graphics.DrawRectangle(pen2, 0, 0, base.ClientRectangle.Width - 1, base.ClientRectangle.Height - 1);
				}
				JNSA jnsa = new JNSA(!this.a.UseCompatibleTextRendering);
				jnsa.a(StringAlignment.Center);
				jnsa.b(StringAlignment.Center);
				jnsa.b(true);
				jnsa.a(e.Graphics, this.a.ToShortDateString(), base.ClientRectangle, this.Font, this.ForeColor);
			}
			brush.Dispose();
		}

		// Token: 0x06000E18 RID: 3608 RVA: 0x0006AC10 File Offset: 0x00068E10
		private void c()
		{
			this.a = new Container();
		}

		// Token: 0x040006F2 RID: 1778
		private Container a;

		// Token: 0x040006F3 RID: 1779
		private int a = -1;

		// Token: 0x040006F4 RID: 1780
		internal HiddenAppointmentMode a;

		// Token: 0x040006F5 RID: 1781
		internal DateTime a;

		// Token: 0x040006F6 RID: 1782
		internal Schedule a;

		// Token: 0x040006F7 RID: 1783
		private bool a;
	}
}
