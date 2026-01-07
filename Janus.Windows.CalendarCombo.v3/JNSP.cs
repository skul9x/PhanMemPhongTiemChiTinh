using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000014 RID: 20
	internal class JNSP : Control
	{
		// Token: 0x06000252 RID: 594 RVA: 0x0000DB48 File Offset: 0x0000BD48
		internal JNSP(bool useTextRenderer)
		{
			this.b = useTextRenderer;
			this.a();
			base.SetStyle(ControlStyles.Opaque, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000DBB8 File Offset: 0x0000BDB8
		private void a()
		{
			this.a = new Timer();
			this.a.Interval = 150;
			this.a.Tick += this.a;
			base.TabIndex = 0;
			base.Size = new Size(0, 0);
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0000DC0C File Offset: 0x0000BE0C
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 128;
				return createParams;
			}
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000DC33 File Offset: 0x0000BE33
		protected void a(object A_1, EventArgs A_2)
		{
			this.a(this.c.AddMonths(this.b));
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000DC4C File Offset: 0x0000BE4C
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

		// Token: 0x06000257 RID: 599 RVA: 0x0000DD58 File Offset: 0x0000BF58
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.a(false);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000DD68 File Offset: 0x0000BF68
		internal void a(bool A_1)
		{
			this.a = false;
			JNSG.b(base.Handle, this.a);
			this.a.Enabled = false;
			JNSN.a(this, false);
			this.a = false;
			if (this.a != null)
			{
				this.a.a(this.b());
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000DDC4 File Offset: 0x0000BFC4
		internal void a(Point A_1, Size A_2, DateTime A_3)
		{
			this.a = true;
			this.a = A_2.Height;
			A_1.Y = A_1.Y - this.a * 3 - 1;
			A_2.Height = A_2.Height * 7 + 2;
			base.Size = A_2;
			this.c = A_3.AddMonths(-3);
			this.a = JNSG.b(base.Handle, IntPtr.Zero);
			JNSG.a(base.Handle, (IntPtr)(-1), 0, 0, 0, 0, 67);
			base.Location = A_1;
			base.Visible = true;
			JNSN.a(this, true);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000DE6C File Offset: 0x0000C06C
		protected override void OnPaint(PaintEventArgs e)
		{
			JNSQ jnsq = new JNSQ(this.b);
			jnsq.a(StringAlignment.Center);
			Brush brush = new SolidBrush(this.BackColor);
			Color a_ = this.a.ForeColor;
			if (a_.IsEmpty)
			{
				a_ = SystemColors.HighlightText;
			}
			Rectangle clientRectangle = base.ClientRectangle;
			int num = clientRectangle.Top + 1;
			DateTime dateTime = this.c;
			for (int i = 0; i < 7; i++)
			{
				Rectangle rectangle = new Rectangle(clientRectangle.Left, num, clientRectangle.Width, this.a);
				if (this.a != null && dateTime.Month == ((DateTime)this.a).Month && dateTime.Year == ((DateTime)this.a).Year)
				{
					e.Graphics.FillRectangle(this.a.a(rectangle), rectangle);
					jnsq.a(e.Graphics, dateTime.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), Application.CurrentCulture), rectangle, this.Font, a_);
				}
				else
				{
					e.Graphics.FillRectangle(brush, rectangle);
					jnsq.a(e.Graphics, dateTime.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), Application.CurrentCulture), rectangle, this.Font, this.ForeColor);
				}
				num += this.a;
				dateTime = dateTime.AddMonths(1);
			}
			brush.Dispose();
			Pen pen = new Pen(this.a);
			JNSN.a(e.Graphics, pen, base.ClientRectangle);
			pen.Dispose();
			this.a.c();
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000E01D File Offset: 0x0000C21D
		internal object b()
		{
			return this.a;
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000E025 File Offset: 0x0000C225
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

		// Token: 0x0600025D RID: 605 RVA: 0x0000E054 File Offset: 0x0000C254
		internal DateTime c()
		{
			return this.c;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000E05C File Offset: 0x0000C25C
		internal void a(DateTime A_1)
		{
			if (this.c != A_1 && A_1.AddMonths(6) <= this.a && A_1.AddMonths(3) >= this.b)
			{
				this.c = A_1;
				base.Invalidate();
				base.Update();
			}
		}

		// Token: 0x040000CF RID: 207
		protected Timer a;

		// Token: 0x040000D0 RID: 208
		protected int a;

		// Token: 0x040000D1 RID: 209
		internal bool a;

		// Token: 0x040000D2 RID: 210
		private IntPtr a;

		// Token: 0x040000D3 RID: 211
		internal Calendar a;

		// Token: 0x040000D4 RID: 212
		public DateTime a = DateTime.MaxValue.AddMonths(-1);

		// Token: 0x040000D5 RID: 213
		public DateTime b = DateTime.MinValue.AddMonths(1);

		// Token: 0x040000D6 RID: 214
		private int b;

		// Token: 0x040000D7 RID: 215
		internal Color a;

		// Token: 0x040000D8 RID: 216
		internal CalendarFormatStyle a;

		// Token: 0x040000D9 RID: 217
		private object a;

		// Token: 0x040000DA RID: 218
		internal DateTime c;

		// Token: 0x040000DB RID: 219
		public bool b;
	}
}
