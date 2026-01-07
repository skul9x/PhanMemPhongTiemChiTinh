using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000079 RID: 121
	internal class JNSAH : Control
	{
		// Token: 0x06000C2D RID: 3117 RVA: 0x0005CDE4 File Offset: 0x0005AFE4
		internal JNSAH(bool useTextRenderer)
		{
			this.b = useTextRenderer;
			this.a();
			base.SetStyle(ControlStyles.Opaque, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.Selectable, true);
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000C2E RID: 3118 RVA: 0x0005CE60 File Offset: 0x0005B060
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 128;
				return createParams;
			}
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x0005CE88 File Offset: 0x0005B088
		private void a()
		{
			this.a = new Timer();
			this.a.Interval = 150;
			this.a.Tick += this.a;
			base.TabIndex = 0;
			base.Size = new Size(0, 0);
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x0005CEDB File Offset: 0x0005B0DB
		protected void a(object A_1, EventArgs A_2)
		{
			this.a(this.c.AddMonths(this.b));
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x0005CEF4 File Offset: 0x0005B0F4
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			Rectangle clientRectangle = base.ClientRectangle;
			this.b = 0;
			if (clientRectangle.Contains(e.X, e.Y))
			{
				int num = e.Y - clientRectangle.Top;
				int months = num / this.a;
				this.a(this.c.AddMonths(months));
			}
			else
			{
				this.a(DateTime.MinValue);
				try
				{
					if (e.Y < clientRectangle.Top)
					{
						this.b = -1;
						this.a(this.c.AddMonths(-1));
					}
					else if (e.Y > clientRectangle.Bottom)
					{
						this.b = 1;
						this.a(this.c.AddMonths(1));
					}
				}
				catch
				{
					this.b = 0;
					this.a(this.c);
				}
			}
			this.a.Enabled = (this.b != 0);
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x0005D000 File Offset: 0x0005B200
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.a(false);
		}

		// Token: 0x06000C33 RID: 3123 RVA: 0x0005D010 File Offset: 0x0005B210
		internal void a(bool A_1)
		{
			base.Visible = false;
			JNSC.a(base.Handle, this.a);
			this.a.Enabled = false;
			JNSW.b(this, false);
			this.a = false;
			if (this.a != null)
			{
				this.a.a(this.b());
			}
		}

		// Token: 0x06000C34 RID: 3124 RVA: 0x0005D06C File Offset: 0x0005B26C
		internal void a(Point A_1, Size A_2, DateTime A_3)
		{
			this.a = true;
			this.a = A_2.Height;
			A_1.Y = A_1.Y - this.a * 3 - 1;
			A_2.Height = A_2.Height * 7 + 2;
			base.Size = A_2;
			this.c = A_3.AddMonths(-3);
			this.a = JNSC.a(base.Handle, IntPtr.Zero);
			JNSC.a(base.Handle, (IntPtr)(-1), 0, 0, 0, 0, 67);
			base.Location = A_1;
			JNSW.b(this, true);
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x0005D10A File Offset: 0x0005B30A
		private void a(Graphics A_1)
		{
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x0005D10C File Offset: 0x0005B30C
		protected override void OnPaint(PaintEventArgs e)
		{
			JNSA jnsa = new JNSA(this.b);
			jnsa.a(StringAlignment.Center);
			jnsa.b(StringAlignment.Center);
			Brush brush = new SolidBrush(this.BackColor);
			Rectangle clientRectangle = base.ClientRectangle;
			int num = clientRectangle.Top + 1;
			DateTime dateTime = this.c;
			for (int i = 0; i < 7; i++)
			{
				Rectangle rectangle = new Rectangle(clientRectangle.Left, num, clientRectangle.Width, this.a);
				if (this.a != null && dateTime.Month == ((DateTime)this.a).Month && dateTime.Year == ((DateTime)this.a).Year)
				{
					Brush brush2 = this.a.a(rectangle);
					if (brush2 != null)
					{
						e.Graphics.FillRectangle(brush2, rectangle);
					}
					jnsa.a(e.Graphics, dateTime.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), Application.CurrentCulture), rectangle, this.Font, this.a.a(SystemColors.HighlightText));
				}
				else
				{
					e.Graphics.FillRectangle(brush, rectangle);
					jnsa.a(e.Graphics, dateTime.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), Application.CurrentCulture), rectangle, this.Font, this.ForeColor);
				}
				num += this.a;
				dateTime = dateTime.AddMonths(1);
			}
			brush.Dispose();
			Pen pen = new Pen(this.a);
			JNSW.a(e.Graphics, pen, base.ClientRectangle);
			pen.Dispose();
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x0005D2B3 File Offset: 0x0005B4B3
		internal object b()
		{
			return this.a;
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x0005D2BB File Offset: 0x0005B4BB
		internal void a(object A_1)
		{
			if (A_1 != null && !(A_1 is DateTime))
			{
				throw new ArgumentException();
			}
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
				base.Update();
			}
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x0005D2EA File Offset: 0x0005B4EA
		internal DateTime c()
		{
			return this.c;
		}

		// Token: 0x06000C3A RID: 3130 RVA: 0x0005D2F4 File Offset: 0x0005B4F4
		internal void a(DateTime A_1)
		{
			if (this.c != A_1 && A_1.AddMonths(6) <= this.a && A_1.AddMonths(3) >= this.b)
			{
				this.c = A_1;
				base.Invalidate();
				base.Update();
			}
		}

		// Token: 0x06000C3B RID: 3131 RVA: 0x0005D34C File Offset: 0x0005B54C
		internal Calendar.a d()
		{
			return this.a;
		}

		// Token: 0x06000C3C RID: 3132 RVA: 0x0005D354 File Offset: 0x0005B554
		internal void a(Calendar.a A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0400059D RID: 1437
		protected Timer a;

		// Token: 0x0400059E RID: 1438
		protected int a;

		// Token: 0x0400059F RID: 1439
		internal bool a;

		// Token: 0x040005A0 RID: 1440
		internal Calendar a;

		// Token: 0x040005A1 RID: 1441
		internal Color a;

		// Token: 0x040005A2 RID: 1442
		public DateTime a = DateTime.MaxValue.AddMonths(-1);

		// Token: 0x040005A3 RID: 1443
		public DateTime b = DateTime.MinValue.AddMonths(1);

		// Token: 0x040005A4 RID: 1444
		private int b;

		// Token: 0x040005A5 RID: 1445
		internal ScheduleFormatStyle a;

		// Token: 0x040005A6 RID: 1446
		private object a;

		// Token: 0x040005A7 RID: 1447
		private IntPtr a;

		// Token: 0x040005A8 RID: 1448
		internal DateTime c;

		// Token: 0x040005A9 RID: 1449
		public bool b;

		// Token: 0x040005AA RID: 1450
		private Calendar.a a;
	}
}
