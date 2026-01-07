using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000028 RID: 40
	internal class JNSQ
	{
		// Token: 0x06000357 RID: 855 RVA: 0x00012BFC File Offset: 0x00010DFC
		internal JNSQ(bool useTextRenderer)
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

		// Token: 0x06000358 RID: 856 RVA: 0x00012C4E File Offset: 0x00010E4E
		public StringTrimming a()
		{
			return this.a;
		}

		// Token: 0x06000359 RID: 857 RVA: 0x00012C56 File Offset: 0x00010E56
		public void a(StringTrimming A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x00012C6E File Offset: 0x00010E6E
		public RightToLeft a()
		{
			return this.a;
		}

		// Token: 0x0600035B RID: 859 RVA: 0x00012C76 File Offset: 0x00010E76
		public void a(RightToLeft A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00012C8E File Offset: 0x00010E8E
		public StringAlignment a()
		{
			return this.a;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00012C98 File Offset: 0x00010E98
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

		// Token: 0x0600035E RID: 862 RVA: 0x00012CE5 File Offset: 0x00010EE5
		public StringAlignment b()
		{
			return this.b;
		}

		// Token: 0x0600035F RID: 863 RVA: 0x00012CED File Offset: 0x00010EED
		public void b(StringAlignment A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.c();
			}
		}

		// Token: 0x06000360 RID: 864 RVA: 0x00012D05 File Offset: 0x00010F05
		public bool a()
		{
			return this.c;
		}

		// Token: 0x06000361 RID: 865 RVA: 0x00012D0D File Offset: 0x00010F0D
		public void a(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.c();
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00012D25 File Offset: 0x00010F25
		public bool b()
		{
			return this.d;
		}

		// Token: 0x06000363 RID: 867 RVA: 0x00012D2D File Offset: 0x00010F2D
		public void b(bool A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.c();
			}
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00012D45 File Offset: 0x00010F45
		public bool c()
		{
			return this.e;
		}

		// Token: 0x06000365 RID: 869 RVA: 0x00012D4D File Offset: 0x00010F4D
		public void c(bool A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.c();
			}
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00012D65 File Offset: 0x00010F65
		public bool d()
		{
			return this.f;
		}

		// Token: 0x06000367 RID: 871 RVA: 0x00012D6D File Offset: 0x00010F6D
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

		// Token: 0x06000368 RID: 872 RVA: 0x00012D89 File Offset: 0x00010F89
		internal StringFormat a()
		{
			if (this.a == null)
			{
				this.a();
			}
			return this.a;
		}

		// Token: 0x06000369 RID: 873 RVA: 0x00012D9F File Offset: 0x00010F9F
		public TextFormatFlags a()
		{
			if (this.b)
			{
				this.b();
			}
			return this.a;
		}

		// Token: 0x0600036A RID: 874 RVA: 0x00012DB8 File Offset: 0x00010FB8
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

		// Token: 0x0600036B RID: 875 RVA: 0x00012EBC File Offset: 0x000110BC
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

		// Token: 0x0600036C RID: 876 RVA: 0x00012F20 File Offset: 0x00011120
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

		// Token: 0x0600036D RID: 877 RVA: 0x00013064 File Offset: 0x00011264
		public void c()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.b = true;
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00013088 File Offset: 0x00011288
		internal void a(Graphics A_1, string A_2, Rectangle A_3, Font A_4, Brush A_5)
		{
			if (this.a && A_5 is SolidBrush)
			{
				TextRenderer.DrawText(A_1, A_2, A_4, A_3, ((SolidBrush)A_5).Color, this.a());
				return;
			}
			A_1.DrawString(A_2, A_4, A_5, A_3, this.a());
		}

		// Token: 0x0600036F RID: 879 RVA: 0x000130DC File Offset: 0x000112DC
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

		// Token: 0x06000370 RID: 880 RVA: 0x00013148 File Offset: 0x00011348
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

		// Token: 0x0400017E RID: 382
		internal bool a;

		// Token: 0x0400017F RID: 383
		private bool b;

		// Token: 0x04000180 RID: 384
		private StringTrimming a;

		// Token: 0x04000181 RID: 385
		public RightToLeft a;

		// Token: 0x04000182 RID: 386
		private StringAlignment a;

		// Token: 0x04000183 RID: 387
		private StringAlignment b;

		// Token: 0x04000184 RID: 388
		private bool c;

		// Token: 0x04000185 RID: 389
		private bool d;

		// Token: 0x04000186 RID: 390
		private bool e;

		// Token: 0x04000187 RID: 391
		private bool f;

		// Token: 0x04000188 RID: 392
		private StringFormat a;

		// Token: 0x04000189 RID: 393
		private TextFormatFlags a;
	}
}
