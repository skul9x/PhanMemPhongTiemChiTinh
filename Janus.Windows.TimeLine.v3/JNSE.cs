using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000013 RID: 19
	internal class JNSE
	{
		// Token: 0x06000463 RID: 1123 RVA: 0x0001F788 File Offset: 0x0001D988
		internal JNSE(bool useTextRenderer)
		{
			this.a = useTextRenderer;
			this.b = true;
			this.a = RightToLeft.No;
			this.c = false;
			this.a = StringAlignment.Center;
			this.b = StringAlignment.Center;
			this.a = StringTrimming.None;
			this.d = false;
			this.e = false;
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0001F7DA File Offset: 0x0001D9DA
		public StringTrimming a()
		{
			return this.a;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0001F7E2 File Offset: 0x0001D9E2
		public void a(StringTrimming A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0001F7FA File Offset: 0x0001D9FA
		public Font a()
		{
			return this.a;
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0001F802 File Offset: 0x0001DA02
		public void a(Font A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0001F80B File Offset: 0x0001DA0B
		public RightToLeft a()
		{
			return this.a;
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0001F813 File Offset: 0x0001DA13
		public void a(RightToLeft A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0001F82B File Offset: 0x0001DA2B
		public StringAlignment a()
		{
			return this.a;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0001F834 File Offset: 0x0001DA34
		public void a(StringAlignment A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a)
				{
					if (!this.b)
					{
						this.c();
						return;
					}
				}
				else if (this.a != null)
				{
					this.a.Alignment = this.a;
				}
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0001F881 File Offset: 0x0001DA81
		public StringAlignment b()
		{
			return this.b;
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0001F889 File Offset: 0x0001DA89
		public void b(StringAlignment A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.c();
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0001F8A1 File Offset: 0x0001DAA1
		public bool a()
		{
			return this.c;
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0001F8A9 File Offset: 0x0001DAA9
		public void a(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.c();
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0001F8C1 File Offset: 0x0001DAC1
		public bool b()
		{
			return this.d;
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0001F8C9 File Offset: 0x0001DAC9
		public void b(bool A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.c();
			}
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0001F8E1 File Offset: 0x0001DAE1
		public bool c()
		{
			return this.e;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0001F8E9 File Offset: 0x0001DAE9
		public void c(bool A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.c();
			}
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0001F901 File Offset: 0x0001DB01
		public bool d()
		{
			return this.f;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0001F909 File Offset: 0x0001DB09
		public void d(bool A_1)
		{
			if (this.f != A_1)
			{
				this.f = A_1;
				if (A_1)
				{
					this.a = false;
				}
			}
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0001F925 File Offset: 0x0001DB25
		internal StringFormat a()
		{
			if (this.a == null)
			{
				this.a();
			}
			return this.a;
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0001F93B File Offset: 0x0001DB3B
		public TextFormatFlags a()
		{
			if (this.b)
			{
				this.b();
			}
			return this.a;
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0001F954 File Offset: 0x0001DB54
		private void a()
		{
			this.a = new StringFormat();
			this.a.LineAlignment = StringAlignment.Center;
			this.a.FormatFlags |= StringFormatFlags.FitBlackBox;
			this.a.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
			this.a.FormatFlags |= StringFormatFlags.LineLimit;
			if (!this.a())
			{
				this.a.FormatFlags |= StringFormatFlags.NoWrap;
			}
			this.a.LineAlignment = this.b();
			this.a.Alignment = this.a();
			this.a.Trimming = this.a();
			if (this.e)
			{
				this.a.HotkeyPrefix = HotkeyPrefix.Show;
			}
			if (this.f)
			{
				this.a.FormatFlags |= StringFormatFlags.DirectionVertical;
			}
			if (this.a == RightToLeft.Yes)
			{
				this.a.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0001FA58 File Offset: 0x0001DC58
		private TextFormatFlags b()
		{
			TextFormatFlags textFormatFlags = TextFormatFlags.PreserveGraphicsClipping;
			if (this.a == RightToLeft.Yes)
			{
				textFormatFlags |= TextFormatFlags.RightToLeft;
			}
			textFormatFlags = textFormatFlags;
			if (this.b())
			{
				textFormatFlags |= TextFormatFlags.NoPadding;
			}
			if (!this.a())
			{
				textFormatFlags |= TextFormatFlags.SingleLine;
			}
			else
			{
				textFormatFlags |= TextFormatFlags.WordBreak;
				textFormatFlags |= TextFormatFlags.TextBoxControl;
			}
			if (!this.e)
			{
				textFormatFlags |= TextFormatFlags.NoPrefix;
			}
			return textFormatFlags;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0001FABC File Offset: 0x0001DCBC
		private void b()
		{
			this.a = this.b();
			if (this.a == RightToLeft.Yes)
			{
				this.a |= TextFormatFlags.RightToLeft;
			}
			if (this.a == StringAlignment.Center)
			{
				this.a |= TextFormatFlags.HorizontalCenter;
			}
			else if (this.a == StringAlignment.Near)
			{
				if (this.a == RightToLeft.Yes)
				{
					this.a |= TextFormatFlags.Right;
				}
				else
				{
					this.a = this.a;
				}
			}
			else if (this.a == StringAlignment.Far)
			{
				if (this.a == RightToLeft.Yes)
				{
					this.a = this.a;
				}
				else
				{
					this.a |= TextFormatFlags.Right;
				}
			}
			if (this.b == StringAlignment.Center)
			{
				this.a |= TextFormatFlags.VerticalCenter;
			}
			else if (this.b == StringAlignment.Far)
			{
				this.a |= TextFormatFlags.Bottom;
			}
			else
			{
				this.a = this.a;
			}
			if (this.a() == StringTrimming.EllipsisCharacter)
			{
				this.a |= TextFormatFlags.EndEllipsis;
			}
			else if (this.a() == StringTrimming.EllipsisWord)
			{
				this.a |= TextFormatFlags.WordEllipsis;
			}
			else if (this.a() == StringTrimming.EllipsisPath)
			{
				this.a |= TextFormatFlags.PathEllipsis;
			}
			this.b = false;
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0001FC00 File Offset: 0x0001DE00
		public void c()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.b = true;
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0001FC24 File Offset: 0x0001DE24
		internal void a(Graphics A_1, string A_2, Rectangle A_3, Font A_4, Brush A_5)
		{
			if (this.a && A_5 is SolidBrush)
			{
				TextRenderer.DrawText(A_1, A_2, A_4, A_3, ((SolidBrush)A_5).Color, this.a());
				return;
			}
			A_1.DrawString(A_2, A_4, A_5, A_3, this.a());
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0001FC78 File Offset: 0x0001DE78
		internal void a(Graphics A_1, string A_2, Rectangle A_3, Font A_4, Color A_5)
		{
			if (!A_5.IsEmpty)
			{
				if (this.a)
				{
					TextRenderer.DrawText(A_1, A_2, A_4, A_3, A_5, this.a());
					return;
				}
				using (Brush brush = new SolidBrush(A_5))
				{
					A_1.DrawString(A_2, A_4, brush, A_3, this.a());
				}
			}
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0001FCE4 File Offset: 0x0001DEE4
		internal SizeF a(Graphics A_1, string A_2, Font A_3, int A_4)
		{
			if (!this.a)
			{
				return A_1.MeasureString(A_2, A_3, A_4, this.a());
			}
			TextFormatFlags flags = this.b();
			if (this.b())
			{
				return TextRenderer.MeasureText(A_1, A_2, A_3, new Size(A_4, 0), flags);
			}
			return TextRenderer.MeasureText(A_2, A_3, new Size(A_4, 0), flags);
		}

		// Token: 0x0400019D RID: 413
		internal bool a;

		// Token: 0x0400019E RID: 414
		private bool b;

		// Token: 0x0400019F RID: 415
		private StringTrimming a;

		// Token: 0x040001A0 RID: 416
		private Font a;

		// Token: 0x040001A1 RID: 417
		public RightToLeft a;

		// Token: 0x040001A2 RID: 418
		private StringAlignment a;

		// Token: 0x040001A3 RID: 419
		private StringAlignment b;

		// Token: 0x040001A4 RID: 420
		private bool c;

		// Token: 0x040001A5 RID: 421
		private bool d;

		// Token: 0x040001A6 RID: 422
		private bool e;

		// Token: 0x040001A7 RID: 423
		private bool f;

		// Token: 0x040001A8 RID: 424
		private StringFormat a;

		// Token: 0x040001A9 RID: 425
		private TextFormatFlags a;
	}
}
