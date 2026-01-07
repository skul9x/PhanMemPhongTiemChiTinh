using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Janus.Windows.Common
{
	// Token: 0x0200003E RID: 62
	internal class JNSM
	{
		// Token: 0x060002B8 RID: 696 RVA: 0x0001C9A4 File Offset: 0x0001B9A4
		internal JNSM(bool useTextRenderer)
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

		// Token: 0x060002B9 RID: 697 RVA: 0x0001C9F6 File Offset: 0x0001B9F6
		public StringTrimming a()
		{
			return this.a;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0001C9FE File Offset: 0x0001B9FE
		public void a(StringTrimming A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0001CA16 File Offset: 0x0001BA16
		public RightToLeft a()
		{
			return this.a;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0001CA1E File Offset: 0x0001BA1E
		public void a(RightToLeft A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0001CA36 File Offset: 0x0001BA36
		public StringAlignment a()
		{
			return this.a;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0001CA40 File Offset: 0x0001BA40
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

		// Token: 0x060002BF RID: 703 RVA: 0x0001CA8D File Offset: 0x0001BA8D
		public StringAlignment b()
		{
			return this.b;
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0001CA95 File Offset: 0x0001BA95
		public void b(StringAlignment A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.c();
			}
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0001CAAD File Offset: 0x0001BAAD
		public bool a()
		{
			return this.c;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0001CAB5 File Offset: 0x0001BAB5
		public void a(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.c();
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0001CACD File Offset: 0x0001BACD
		public bool b()
		{
			return this.d;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0001CAD5 File Offset: 0x0001BAD5
		public void b(bool A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.c();
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0001CAED File Offset: 0x0001BAED
		public bool c()
		{
			return this.e;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0001CAF5 File Offset: 0x0001BAF5
		public void c(bool A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.c();
			}
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0001CB0D File Offset: 0x0001BB0D
		public bool d()
		{
			return this.f;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0001CB15 File Offset: 0x0001BB15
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

		// Token: 0x060002C9 RID: 713 RVA: 0x0001CB31 File Offset: 0x0001BB31
		internal StringFormat a()
		{
			if (this.a == null)
			{
				this.a();
			}
			return this.a;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0001CB47 File Offset: 0x0001BB47
		public TextFormatFlags a()
		{
			if (this.b)
			{
				this.b();
			}
			return this.a;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0001CB60 File Offset: 0x0001BB60
		private void a()
		{
			this.a = new StringFormat();
			this.a.FormatFlags |= StringFormatFlags.FitBlackBox;
			this.a.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
			this.a.FormatFlags |= StringFormatFlags.NoClip;
			this.a.FormatFlags |= StringFormatFlags.LineLimit;
			this.a.LineAlignment = this.b();
			this.a.Alignment = this.a();
			this.a.Trimming = this.a();
			if (!this.a())
			{
				this.a.FormatFlags |= StringFormatFlags.NoWrap;
			}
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

		// Token: 0x060002CC RID: 716 RVA: 0x0001CC70 File Offset: 0x0001BC70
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
				textFormatFlags |= TextFormatFlags.NoFullWidthCharacterBreak;
			}
			if (!this.e)
			{
				textFormatFlags |= TextFormatFlags.NoPrefix;
			}
			return textFormatFlags;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0001CCD4 File Offset: 0x0001BCD4
		private void b()
		{
			this.a = this.b();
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

		// Token: 0x060002CE RID: 718 RVA: 0x0001CDFD File Offset: 0x0001BDFD
		public void c()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.b = true;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0001CE20 File Offset: 0x0001BE20
		internal void a(Graphics A_1, string A_2, Rectangle A_3, Font A_4, Brush A_5)
		{
			if (this.a && A_5 is SolidBrush)
			{
				TextRenderer.DrawText(A_1, A_2, A_4, A_3, ((SolidBrush)A_5).Color, this.a());
				return;
			}
			A_1.DrawString(A_2, A_4, A_5, A_3, this.a());
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0001CE74 File Offset: 0x0001BE74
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

		// Token: 0x060002D1 RID: 721 RVA: 0x0001CEE0 File Offset: 0x0001BEE0
		internal SizeF a(Graphics A_1, string A_2, Font A_3, int A_4, int A_5)
		{
			if (!this.a)
			{
				SizeF sizeF = A_1.MeasureString(A_2, A_3, new SizeF((float)A_4, (float)A_5), this.a());
				return new SizeF(sizeF.Width + 1f, sizeF.Height);
			}
			TextFormatFlags textFormatFlags = this.b();
			if (A_4 > 0 && this.a != StringTrimming.None)
			{
				if (this.a() == StringTrimming.EllipsisCharacter)
				{
					textFormatFlags |= TextFormatFlags.EndEllipsis;
				}
				else if (this.a() == StringTrimming.EllipsisWord)
				{
					textFormatFlags |= TextFormatFlags.WordEllipsis;
				}
				else if (this.a() == StringTrimming.EllipsisPath)
				{
					textFormatFlags |= TextFormatFlags.PathEllipsis;
				}
			}
			if (this.b() && A_1 != null)
			{
				return TextRenderer.MeasureText(A_1, A_2, A_3, new Size(A_4, A_5), textFormatFlags);
			}
			return TextRenderer.MeasureText(A_2, A_3, new Size(A_4, A_5), textFormatFlags);
		}

		// Token: 0x040002B6 RID: 694
		internal bool a;

		// Token: 0x040002B7 RID: 695
		private bool b;

		// Token: 0x040002B8 RID: 696
		private StringTrimming a;

		// Token: 0x040002B9 RID: 697
		public RightToLeft a;

		// Token: 0x040002BA RID: 698
		private StringAlignment a;

		// Token: 0x040002BB RID: 699
		private StringAlignment b;

		// Token: 0x040002BC RID: 700
		private bool c;

		// Token: 0x040002BD RID: 701
		private bool d;

		// Token: 0x040002BE RID: 702
		private bool e;

		// Token: 0x040002BF RID: 703
		private bool f;

		// Token: 0x040002C0 RID: 704
		private StringFormat a;

		// Token: 0x040002C1 RID: 705
		private TextFormatFlags a;
	}
}
