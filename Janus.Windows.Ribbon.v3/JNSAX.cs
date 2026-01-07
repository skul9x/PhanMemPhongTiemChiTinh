using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000C7 RID: 199
	internal class JNSAX : JNSC
	{
		// Token: 0x06000EB5 RID: 3765 RVA: 0x00062CE6 File Offset: 0x00060EE6
		public JNSAX(Control parentControl, JNSAX.ScrollButtonType buttonType)
		{
			this.a = parentControl;
			this.a = buttonType;
		}

		// Token: 0x06000EB6 RID: 3766 RVA: 0x00062CFC File Offset: 0x00060EFC
		public new JNSAX.ScrollButtonType a()
		{
			return this.a;
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x00062D04 File Offset: 0x00060F04
		// (set) Token: 0x06000EB8 RID: 3768 RVA: 0x00062D0C File Offset: 0x00060F0C
		public override bool Hot
		{
			get
			{
				return base.Hot;
			}
			set
			{
				if (this.Hot != value)
				{
					base.Hot = value;
					this.a();
				}
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x00062D24 File Offset: 0x00060F24
		// (set) Token: 0x06000EBA RID: 3770 RVA: 0x00062D2C File Offset: 0x00060F2C
		public override bool Pushed
		{
			get
			{
				return base.Pushed;
			}
			set
			{
				if (this.Pushed != value)
				{
					base.Pushed = value;
					this.a();
				}
			}
		}

		// Token: 0x06000EBB RID: 3771 RVA: 0x00062D44 File Offset: 0x00060F44
		private new void a()
		{
			if (this.a != null)
			{
				this.a.Invalidate(this.a);
			}
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x00062D60 File Offset: 0x00060F60
		public new void a(Graphics A_1, JNSDG A_2)
		{
			if (this.Hot && this.b)
			{
				if (this.Pushed)
				{
					JNSBL.a(A_1, this.a, A_2, true);
				}
				else
				{
					JNSBL.e(A_1, this.a, A_2, true);
				}
			}
			else if (this.b)
			{
				using (Pen pen = new Pen(A_2.at))
				{
					JNSDL.a(A_1, pen, this.a);
				}
				Rectangle rectangle = this.a;
				rectangle.Inflate(-1, -1);
				Brush brush = new LinearGradientBrush(rectangle, Color.FromArgb(10, Color.White), Color.FromArgb(130, Color.White), LinearGradientMode.Vertical);
				Pen pen2 = new Pen(brush);
				JNSDL.a(A_1, pen2, rectangle);
				brush.Dispose();
				pen2.Dispose();
				rectangle.Inflate(-1, -1);
				Rectangle rect = new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height / 2);
				Rectangle rect2 = new Rectangle(rectangle.X, rect.Bottom, rectangle.Width, rectangle.Bottom - rect.Bottom);
				if (rect.Width <= 0 || rect.Height <= 0)
				{
					return;
				}
				LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, A_2.bW, A_2.bX, LinearGradientMode.Vertical);
				A_1.FillRectangle(linearGradientBrush, rect);
				linearGradientBrush.Dispose();
				linearGradientBrush = new LinearGradientBrush(rect2, A_2.bY, A_2.bZ, LinearGradientMode.Vertical);
				A_1.FillRectangle(linearGradientBrush, rect2);
				linearGradientBrush.Dispose();
			}
			else
			{
				using (Pen pen3 = new Pen(A_2.S))
				{
					JNSDL.a(A_1, pen3, this.a);
				}
				Rectangle rectangle2 = this.a;
				rectangle2.Inflate(-1, -1);
				Brush brush2 = new LinearGradientBrush(rectangle2, Color.FromArgb(10, Color.White), Color.FromArgb(130, Color.White), LinearGradientMode.Vertical);
				Pen pen4 = new Pen(brush2);
				JNSDL.a(A_1, pen4, rectangle2);
				brush2.Dispose();
				pen4.Dispose();
				rectangle2.Inflate(-1, -1);
				Rectangle rect3 = new Rectangle(rectangle2.X, rectangle2.Y, rectangle2.Width, rectangle2.Height / 2);
				Rectangle rect4 = new Rectangle(rectangle2.X, rect3.Bottom, rectangle2.Width, rectangle2.Bottom - rect3.Bottom);
				if (rect3.Width <= 0 || rect3.Height <= 0)
				{
					return;
				}
				LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(rect3, A_2.ca, A_2.cb, LinearGradientMode.Vertical);
				A_1.FillRectangle(linearGradientBrush2, rect3);
				linearGradientBrush2.Dispose();
				linearGradientBrush2 = new LinearGradientBrush(rect4, A_2.cc, A_2.cd, LinearGradientMode.Vertical);
				A_1.FillRectangle(linearGradientBrush2, rect4);
				linearGradientBrush2.Dispose();
			}
			Pen pen5 = new Pen(Color.FromArgb(130, Color.White));
			Pen pen6;
			if (this.b)
			{
				pen6 = new Pen(A_2.bU);
			}
			else
			{
				pen6 = new Pen(A_2.bV);
			}
			Rectangle rectangle3 = this.a;
			rectangle3.Inflate(-1, -1);
			Rectangle a_ = rectangle3;
			switch (this.a)
			{
			case JNSAX.ScrollButtonType.ScrollUp:
				a_.Offset(0, -1);
				JNSDL.a(A_1, a_.Width, a_, -1, pen5);
				JNSDL.a(A_1, rectangle3.Width, rectangle3, -1, pen6);
				break;
			case JNSAX.ScrollButtonType.ScrollDown:
				a_.Offset(0, 1);
				JNSDL.a(A_1, a_.Width, a_, 1, pen5);
				JNSDL.a(A_1, rectangle3.Width, rectangle3, 1, pen6);
				break;
			case JNSAX.ScrollButtonType.Expand:
			{
				int num = rectangle3.Width / 2;
				if (num % 2 == 0)
				{
					num--;
				}
				int num2 = num / 2 + 1;
				int num3 = rectangle3.Top + (rectangle3.Height - num2 - 2) / 2;
				int num4 = rectangle3.X + (rectangle3.Width - num) / 2;
				A_1.DrawLine(pen6, num4, num3, num4 + num - 1, num3);
				using (Pen pen7 = new Pen(Color.FromArgb(30, Color.White)))
				{
					A_1.DrawLine(pen7, num4, num3 + 1, num4 + num - 1, num3 + 1);
				}
				a_.Offset(0, 3);
				rectangle3.Offset(0, 2);
				JNSDL.a(A_1, a_.Width, a_, 1, pen5);
				JNSDL.a(A_1, rectangle3.Width, rectangle3, 1, pen6);
				break;
			}
			}
			pen6.Dispose();
			pen5.Dispose();
		}

		// Token: 0x040007C8 RID: 1992
		private new Control a;

		// Token: 0x040007C9 RID: 1993
		private new JNSAX.ScrollButtonType a;

		// Token: 0x020000C8 RID: 200
		internal enum ScrollButtonType
		{
			// Token: 0x040007CB RID: 1995
			ScrollUp,
			// Token: 0x040007CC RID: 1996
			ScrollDown,
			// Token: 0x040007CD RID: 1997
			Expand
		}
	}
}
