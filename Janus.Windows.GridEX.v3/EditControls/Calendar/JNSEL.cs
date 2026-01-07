using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls.Calendar
{
	// Token: 0x020001BC RID: 444
	[ToolboxItem(false)]
	internal class JNSEL : Control
	{
		// Token: 0x06001C59 RID: 7257 RVA: 0x000A9AF2 File Offset: 0x000A7CF2
		public JNSEL()
		{
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			this.a();
		}

		// Token: 0x06001C5A RID: 7258 RVA: 0x000A9B20 File Offset: 0x000A7D20
		private void a()
		{
			this.a = new Timer();
			this.a.Interval = 150;
			this.a.Tick += this.a;
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x000A9B54 File Offset: 0x000A7D54
		protected void a(object A_1, EventArgs A_2)
		{
			this.a(this.a.AddMonths(this.a));
		}

		// Token: 0x06001C5C RID: 7260 RVA: 0x000A9B70 File Offset: 0x000A7D70
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			Rectangle clientRectangle = base.ClientRectangle;
			this.a = 0;
			if (clientRectangle.Contains(e.X, e.Y))
			{
				int num = e.Y - clientRectangle.Top;
				int months = num / this.b;
				this.a(this.a.AddMonths(months));
			}
			else
			{
				this.a(null);
				if (e.Y < clientRectangle.Top)
				{
					this.a(this.a.AddMonths(-1));
					this.a = -1;
				}
				else if (e.Y > clientRectangle.Bottom)
				{
					this.a(this.a.AddMonths(1));
					this.a = 1;
				}
			}
			this.a.Enabled = (this.a != 0);
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x000A9C48 File Offset: 0x000A7E48
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.d();
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x000A9C58 File Offset: 0x000A7E58
		protected override void OnPaint(PaintEventArgs e)
		{
			Brush brush = new SolidBrush(this.BackColor);
			JNSCC jnscc = new JNSCC(this.a);
			jnscc.a(StringAlignment.Center);
			Rectangle clientRectangle = base.ClientRectangle;
			int num = clientRectangle.Top;
			DateTime dateTime = this.a;
			for (int i = 0; i < 7; i++)
			{
				Rectangle rectangle = new Rectangle(clientRectangle.Left, num, clientRectangle.Width, this.b);
				if (this.a != null && dateTime.Month == ((DateTime)this.a).Month && dateTime.Year == ((DateTime)this.a).Year)
				{
					Brush brush2 = new SolidBrush(this.a);
					e.Graphics.FillRectangle(brush2, rectangle);
					brush2.Dispose();
					jnscc.a(e.Graphics, dateTime.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), JNSDI.a()), rectangle, this.Font, this.b);
				}
				else
				{
					e.Graphics.FillRectangle(brush, rectangle);
					jnscc.a(e.Graphics, dateTime.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), JNSDI.a()), rectangle, this.Font, this.ForeColor);
				}
				num += this.b;
				dateTime = dateTime.AddMonths(1);
			}
			JNSDI.a(e.Graphics, SystemPens.WindowFrame, base.ClientRectangle);
			jnscc.c();
			brush.Dispose();
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x000A9DE0 File Offset: 0x000A7FE0
		internal object b()
		{
			return this.a;
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x000A9DE8 File Offset: 0x000A7FE8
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

		// Token: 0x06001C61 RID: 7265 RVA: 0x000A9E17 File Offset: 0x000A8017
		internal DateTime c()
		{
			return this.a;
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x000A9E1F File Offset: 0x000A801F
		internal void a(DateTime A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				base.Invalidate();
				base.Update();
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06001C63 RID: 7267 RVA: 0x000A9E44 File Offset: 0x000A8044
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 128;
				return createParams;
			}
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x000A9E6C File Offset: 0x000A806C
		internal void a(Point A_1, Size A_2, DateTime A_3, bool A_4)
		{
			this.a = A_4;
			this.b = A_2.Height;
			A_1.Y = A_1.Y - this.b * 3 - 1;
			A_2.Height = A_2.Height * 7 + 2;
			base.Size = A_2;
			this.a(A_3.AddMonths(-3));
			this.a = JNSDB.a(base.Handle, IntPtr.Zero);
			base.Location = A_1;
			JNSDB.a(base.Handle, new IntPtr(-1), 0, 0, 0, 0, 67);
			JNSDI.a(this, true);
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x000A9F0B File Offset: 0x000A810B
		internal void d()
		{
			JNSDB.a(base.Handle, this.a);
			this.a = IntPtr.Zero;
			this.a.a(this.b());
		}

		// Token: 0x04000C51 RID: 3153
		private Timer a;

		// Token: 0x04000C52 RID: 3154
		internal JNSDN a;

		// Token: 0x04000C53 RID: 3155
		private int a;

		// Token: 0x04000C54 RID: 3156
		protected int b;

		// Token: 0x04000C55 RID: 3157
		internal Color a;

		// Token: 0x04000C56 RID: 3158
		internal Color b;

		// Token: 0x04000C57 RID: 3159
		private object a;

		// Token: 0x04000C58 RID: 3160
		private DateTime a;

		// Token: 0x04000C59 RID: 3161
		private IntPtr a;

		// Token: 0x04000C5A RID: 3162
		private bool a;
	}
}
