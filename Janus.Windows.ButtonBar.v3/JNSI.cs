using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x02000015 RID: 21
	internal class JNSI
	{
		// Token: 0x06000308 RID: 776 RVA: 0x00017398 File Offset: 0x00015598
		internal JNSI(bool useTextRenderer)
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

		// Token: 0x06000309 RID: 777 RVA: 0x000173EA File Offset: 0x000155EA
		public StringTrimming a()
		{
			return this.a;
		}

		// Token: 0x0600030A RID: 778 RVA: 0x000173F2 File Offset: 0x000155F2
		public void a(StringTrimming A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0001740A File Offset: 0x0001560A
		public RightToLeft a()
		{
			return this.a;
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00017412 File Offset: 0x00015612
		public void a(RightToLeft A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0001742A File Offset: 0x0001562A
		public StringAlignment a()
		{
			return this.a;
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00017434 File Offset: 0x00015634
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

		// Token: 0x0600030F RID: 783 RVA: 0x00017481 File Offset: 0x00015681
		public StringAlignment b()
		{
			return this.b;
		}

		// Token: 0x06000310 RID: 784 RVA: 0x00017489 File Offset: 0x00015689
		public void b(StringAlignment A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.c();
			}
		}

		// Token: 0x06000311 RID: 785 RVA: 0x000174A1 File Offset: 0x000156A1
		public bool a()
		{
			return this.c;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x000174A9 File Offset: 0x000156A9
		public void a(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.c();
			}
		}

		// Token: 0x06000313 RID: 787 RVA: 0x000174C1 File Offset: 0x000156C1
		public bool b()
		{
			return this.d;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x000174C9 File Offset: 0x000156C9
		public void b(bool A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.c();
			}
		}

		// Token: 0x06000315 RID: 789 RVA: 0x000174E1 File Offset: 0x000156E1
		public bool c()
		{
			return this.e;
		}

		// Token: 0x06000316 RID: 790 RVA: 0x000174E9 File Offset: 0x000156E9
		public void c(bool A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.c();
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x00017501 File Offset: 0x00015701
		public bool d()
		{
			return this.f;
		}

		// Token: 0x06000318 RID: 792 RVA: 0x00017509 File Offset: 0x00015709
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

		// Token: 0x06000319 RID: 793 RVA: 0x00017525 File Offset: 0x00015725
		internal StringFormat a()
		{
			if (this.a == null)
			{
				this.a();
			}
			return this.a;
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0001753B File Offset: 0x0001573B
		public TextFormatFlags a()
		{
			if (this.b)
			{
				this.b();
			}
			return this.a;
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00017554 File Offset: 0x00015754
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

		// Token: 0x0600031C RID: 796 RVA: 0x00017658 File Offset: 0x00015858
		private TextFormatFlags b()
		{
			TextFormatFlags textFormatFlags = TextFormatFlags.PreserveGraphicsClipping;
			if (this.a == RightToLeft.Yes)
			{
				textFormatFlags |= TextFormatFlags.RightToLeft;
			}
			textFormatFlags |= TextFormatFlags.PreserveGraphicsTranslateTransform;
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

		// Token: 0x0600031D RID: 797 RVA: 0x000176C4 File Offset: 0x000158C4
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

		// Token: 0x0600031E RID: 798 RVA: 0x00017808 File Offset: 0x00015A08
		public void c()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.b = true;
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0001782C File Offset: 0x00015A2C
		internal void a(Graphics A_1, string A_2, Rectangle A_3, Font A_4, Brush A_5)
		{
			if (this.a && A_5 is SolidBrush)
			{
				TextRenderer.DrawText(A_1, A_2, A_4, A_3, ((SolidBrush)A_5).Color, this.a());
				return;
			}
			A_1.DrawString(A_2, A_4, A_5, A_3, this.a());
		}

		// Token: 0x06000320 RID: 800 RVA: 0x00017880 File Offset: 0x00015A80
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

		// Token: 0x06000321 RID: 801 RVA: 0x000178EC File Offset: 0x00015AEC
		internal SizeF a(Graphics A_1, string A_2, Font A_3, int A_4)
		{
			if (this.a)
			{
				TextFormatFlags flags = this.b();
				if (A_1 != null)
				{
					return TextRenderer.MeasureText(A_1, A_2, A_3, new Size(A_4, 0), flags);
				}
				return TextRenderer.MeasureText(A_2, A_3, new Size(A_4, 0), flags);
			}
			else
			{
				if (A_1 != null)
				{
					return A_1.MeasureString(A_2, A_3, A_4, this.a());
				}
				return new SizeF((float)A_4, 0f);
			}
		}

		// Token: 0x0400013C RID: 316
		internal bool a;

		// Token: 0x0400013D RID: 317
		private bool b;

		// Token: 0x0400013E RID: 318
		private StringTrimming a;

		// Token: 0x0400013F RID: 319
		public RightToLeft a;

		// Token: 0x04000140 RID: 320
		private StringAlignment a;

		// Token: 0x04000141 RID: 321
		private StringAlignment b;

		// Token: 0x04000142 RID: 322
		private bool c;

		// Token: 0x04000143 RID: 323
		private bool d;

		// Token: 0x04000144 RID: 324
		private bool e;

		// Token: 0x04000145 RID: 325
		private bool f;

		// Token: 0x04000146 RID: 326
		private StringFormat a;

		// Token: 0x04000147 RID: 327
		private TextFormatFlags a;
	}
}
