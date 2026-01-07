using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls
{
	// Token: 0x02000056 RID: 86
	internal class JNSE
	{
		// Token: 0x06000E86 RID: 3718 RVA: 0x0005FD8E File Offset: 0x0005DF8E
		internal JNSE(JNSDD drawingStyle, ControlStyle controlStyle)
		{
			this.a = drawingStyle;
			this.a = controlStyle;
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x0005FDA4 File Offset: 0x0005DFA4
		internal void a(Graphics A_1, Rectangle A_2, Font A_3, string A_4, bool A_5, bool A_6, bool A_7)
		{
			if (this.a.a() != null)
			{
				this.a.a().DrawEditButtonBackground(A_1, A_2, A_6, A_5, false);
				this.a.a().DrawBorder(A_1, A_2, A_6, A_5, false, false);
				JNSCC jnscc = new JNSCC(this.a.b());
				jnscc.a(StringAlignment.Center);
				JNSDI.a(A_1, SystemBrushes.ControlText, A_4, null, A_2, ImageHorizontalAlignment.BeforeText, ImageVerticalAlignment.Center, jnscc, A_3, A_7, -1, null, false);
				return;
			}
			if (this.a.a())
			{
				this.c(A_1, A_2, A_3, A_4, A_5, A_6, A_7);
				return;
			}
			if (this.a.b)
			{
				JNSEF.a(A_1, A_2, A_6, A_5, false);
				JNSCC jnscc2 = new JNSCC(this.a.b());
				jnscc2.a(StringAlignment.Center);
				JNSDI.a(A_1, SystemBrushes.ControlText, A_4, null, A_2, ImageHorizontalAlignment.BeforeText, ImageVerticalAlignment.Center, jnscc2, A_3, A_7, -1, null, false);
				return;
			}
			this.b(A_1, A_2, A_3, A_4, A_5, A_6, A_7);
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x0005FE9C File Offset: 0x0005E09C
		private void b(Graphics A_1, Rectangle A_2, Font A_3, string A_4, bool A_5, bool A_6, bool A_7)
		{
			this.a.a(A_1, A_2, A_6, A_5);
			A_2.Inflate(-2, -2);
			if (A_5 && this.a.b())
			{
				A_2.Offset(1, 1);
			}
			JNSE.a(A_1, A_4, A_2, A_3, this.a.ControlTextColor, A_7, this.a.b());
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x0005FF04 File Offset: 0x0005E104
		private void c(Graphics A_1, Rectangle A_2, Font A_3, string A_4, bool A_5, bool A_6, bool A_7)
		{
			Color color;
			Color color2;
			if (A_5)
			{
				color = this.a.a().a(GridColors.PressedElement);
				color2 = this.a.a().a(GridColors.PressedElementGradient);
			}
			else if (A_6)
			{
				color = this.a.a().a(GridColors.HotElement);
				color2 = this.a.a().a(GridColors.HotElementGradient);
			}
			else
			{
				color = this.a.a().a(GridColors.Button);
				color2 = this.a.a().a(GridColors.ButtonGradient);
			}
			Brush brush = new LinearGradientBrush(Rectangle.Inflate(A_2, 1, 1), color, color2, 90f);
			A_1.FillRectangle(brush, A_2);
			brush.Dispose();
			Pen pen = new Pen(this.a.a().a(GridColors.ControlBorder));
			JNSDI.a(A_1, pen, A_2);
			pen.Dispose();
			JNSE.a(A_1, A_4, A_2, A_3, SystemColors.ControlText, A_7, this.a.b());
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x0005FFF8 File Offset: 0x0005E1F8
		private static void a(Graphics A_0, string A_1, Rectangle A_2, Font A_3, Color A_4, bool A_5, bool A_6)
		{
			JNSCC jnscc = new JNSCC(A_6);
			jnscc.a(StringAlignment.Center);
			if (A_5)
			{
				jnscc.a(RightToLeft.Yes);
			}
			jnscc.a(A_0, A_1, A_2, A_3, A_4);
			jnscc.c();
		}

		// Token: 0x040004D0 RID: 1232
		private JNSDD a;

		// Token: 0x040004D1 RID: 1233
		private ControlStyle a;
	}
}
