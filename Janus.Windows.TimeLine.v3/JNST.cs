using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000032 RID: 50
	internal class JNST : Control
	{
		// Token: 0x060006C0 RID: 1728 RVA: 0x0002C5A0 File Offset: 0x0002A7A0
		internal JNST(bool useCompatibleTextRendering)
		{
			this.a = useCompatibleTextRendering;
			this.a();
			base.SetStyle(ControlStyles.Opaque, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x0002C610 File Offset: 0x0002A810
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 128;
				return createParams;
			}
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x0002C638 File Offset: 0x0002A838
		private void a()
		{
			this.a = new Timer();
			this.a.Interval = 150;
			this.a.Tick += this.a;
			base.TabIndex = 0;
			base.Size = new Size(0, 0);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x0002C68B File Offset: 0x0002A88B
		protected void a(object A_1, EventArgs A_2)
		{
			this.a(this.c.AddMonths(this.a));
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x0002C6A4 File Offset: 0x0002A8A4
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			Rectangle clientRectangle = base.ClientRectangle;
			this.a = 0;
			if (clientRectangle.Contains(e.X, e.Y))
			{
				int num = e.Y - clientRectangle.Top;
				int months = num / this.b;
				this.a(this.c.AddMonths(months));
			}
			else
			{
				this.a(DateTime.MinValue);
				try
				{
					if (e.Y < clientRectangle.Top)
					{
						this.a = -1;
						this.a(this.c.AddMonths(-1));
					}
					else if (e.Y > clientRectangle.Bottom)
					{
						this.a = 1;
						this.a(this.c.AddMonths(1));
					}
				}
				catch
				{
					this.a = 0;
					this.a(this.c);
				}
			}
			this.a.Enabled = (this.a != 0);
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0002C7B0 File Offset: 0x0002A9B0
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.UnDrop(false);
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x0002C7C0 File Offset: 0x0002A9C0
		internal virtual void UnDrop(bool cancel)
		{
			JNSO.a(base.Handle, this.a);
			this.a.Enabled = false;
			JNSAP.b(this, false);
			this.b = false;
			if (this.a != null)
			{
				this.a.a(this.b());
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0002C814 File Offset: 0x0002AA14
		internal virtual void Drop(Point pt, Size szHeader, DateTime month)
		{
			this.b = true;
			this.b = szHeader.Height;
			pt.Y = pt.Y - this.b * 3 - 1;
			szHeader.Height = szHeader.Height * 7 + 2;
			base.Size = szHeader;
			this.a(month.AddMonths(-3));
			this.a = JNSO.a(base.Handle, IntPtr.Zero);
			base.Location = pt;
			base.Visible = true;
			JNSAP.b(this, true);
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x0002C8A4 File Offset: 0x0002AAA4
		protected override void OnPaint(PaintEventArgs e)
		{
			JNSE jnse = new JNSE(!this.a);
			jnse.a(StringAlignment.Center);
			jnse.b(StringAlignment.Center);
			Brush brush = new SolidBrush(this.BackColor);
			Rectangle clientRectangle = base.ClientRectangle;
			int num = clientRectangle.Top + 1;
			DateTime dateTime = this.c;
			for (int i = 0; i < 7; i++)
			{
				Rectangle rectangle = new Rectangle(clientRectangle.Left, num, clientRectangle.Width, this.b);
				if (this.a != null && dateTime.Month == ((DateTime)this.a).Month && dateTime.Year == ((DateTime)this.a).Year)
				{
					Brush brush2 = this.a.a(rectangle);
					if (brush2 != null)
					{
						e.Graphics.FillRectangle(brush2, rectangle);
					}
					jnse.a(e.Graphics, dateTime.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), Application.CurrentCulture), rectangle, this.Font, this.a.a(SystemColors.HighlightText));
				}
				else
				{
					e.Graphics.FillRectangle(brush, rectangle);
					jnse.a(e.Graphics, dateTime.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), Application.CurrentCulture), rectangle, this.Font, this.ForeColor);
				}
				num += this.b;
				dateTime = dateTime.AddMonths(1);
			}
			jnse.c();
			brush.Dispose();
			Pen pen = new Pen(this.a);
			JNSAP.a(e.Graphics, pen, base.ClientRectangle);
			pen.Dispose();
			this.a.c();
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x0002CA60 File Offset: 0x0002AC60
		internal object b()
		{
			return this.a;
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x0002CA68 File Offset: 0x0002AC68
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

		// Token: 0x060006CB RID: 1739 RVA: 0x0002CA97 File Offset: 0x0002AC97
		internal DateTime c()
		{
			return this.c;
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0002CAA0 File Offset: 0x0002ACA0
		internal void a(DateTime A_1)
		{
			if (this.c != A_1 && A_1.AddMonths(6) <= this.a && A_1.AddMonths(3) >= this.b)
			{
				this.c = A_1;
				base.Invalidate();
				base.Update();
			}
		}

		// Token: 0x040002C3 RID: 707
		protected Timer a;

		// Token: 0x040002C4 RID: 708
		private IntPtr a;

		// Token: 0x040002C5 RID: 709
		internal Calendar a;

		// Token: 0x040002C6 RID: 710
		public bool a;

		// Token: 0x040002C7 RID: 711
		public DateTime a = DateTime.MaxValue.AddMonths(-1);

		// Token: 0x040002C8 RID: 712
		public DateTime b = DateTime.MinValue.AddMonths(1);

		// Token: 0x040002C9 RID: 713
		private int a;

		// Token: 0x040002CA RID: 714
		protected int b;

		// Token: 0x040002CB RID: 715
		internal bool b;

		// Token: 0x040002CC RID: 716
		internal Color a;

		// Token: 0x040002CD RID: 717
		internal TimeLineFormatStyle a;

		// Token: 0x040002CE RID: 718
		private object a;

		// Token: 0x040002CF RID: 719
		private DateTime c;
	}
}
