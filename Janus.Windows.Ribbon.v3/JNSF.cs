using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000016 RID: 22
	internal class JNSF
	{
		// Token: 0x06000414 RID: 1044 RVA: 0x00012484 File Offset: 0x00010684
		internal JNSF(bool useTextRenderer)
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

		// Token: 0x06000415 RID: 1045 RVA: 0x000124D6 File Offset: 0x000106D6
		public StringTrimming a()
		{
			return this.a;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x000124DE File Offset: 0x000106DE
		public void a(StringTrimming A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x000124F6 File Offset: 0x000106F6
		public RightToLeft a()
		{
			return this.a;
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x000124FE File Offset: 0x000106FE
		public void a(RightToLeft A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00012516 File Offset: 0x00010716
		public StringAlignment a()
		{
			return this.a;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x00012520 File Offset: 0x00010720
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

		// Token: 0x0600041B RID: 1051 RVA: 0x0001256D File Offset: 0x0001076D
		public StringAlignment b()
		{
			return this.b;
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00012575 File Offset: 0x00010775
		public void b(StringAlignment A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.c();
			}
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0001258D File Offset: 0x0001078D
		public bool a()
		{
			return this.c;
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00012595 File Offset: 0x00010795
		public void a(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.c();
			}
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x000125AD File Offset: 0x000107AD
		public bool b()
		{
			return this.d;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x000125B5 File Offset: 0x000107B5
		public void b(bool A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.c();
			}
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x000125CD File Offset: 0x000107CD
		public bool c()
		{
			return this.e;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x000125D5 File Offset: 0x000107D5
		public void c(bool A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.c();
			}
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x000125ED File Offset: 0x000107ED
		public bool d()
		{
			return this.f;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x000125F5 File Offset: 0x000107F5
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

		// Token: 0x06000425 RID: 1061 RVA: 0x00012611 File Offset: 0x00010811
		internal StringFormat a()
		{
			if (this.a == null)
			{
				this.a();
			}
			return this.a;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00012627 File Offset: 0x00010827
		public TextFormatFlags a()
		{
			if (this.b)
			{
				this.b();
			}
			return this.a;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00012640 File Offset: 0x00010840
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

		// Token: 0x06000428 RID: 1064 RVA: 0x00012750 File Offset: 0x00010950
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

		// Token: 0x06000429 RID: 1065 RVA: 0x000127B4 File Offset: 0x000109B4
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

		// Token: 0x0600042A RID: 1066 RVA: 0x000128DD File Offset: 0x00010ADD
		public void c()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.b = true;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00012900 File Offset: 0x00010B00
		internal void a(Graphics A_1, string A_2, Rectangle A_3, RibbonForegroundStyle A_4, Font A_5, Color A_6, Color A_7, bool A_8)
		{
			Font a_ = A_4.a(A_5);
			this.a(A_1, A_2, A_3, a_, A_4.a(A_6, A_7, A_8));
			A_4.b();
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00012938 File Offset: 0x00010B38
		internal void a(Graphics A_1, string A_2, Rectangle A_3, Font A_4, Brush A_5)
		{
			if (this.a && A_5 is SolidBrush)
			{
				TextRenderer.DrawText(A_1, A_2, A_4, A_3, ((SolidBrush)A_5).Color, this.a());
				return;
			}
			A_1.DrawString(A_2, A_4, A_5, A_3, this.a());
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0001298C File Offset: 0x00010B8C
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

		// Token: 0x0600042E RID: 1070 RVA: 0x000129F8 File Offset: 0x00010BF8
		internal SizeF a(Graphics A_1, string A_2, RibbonForegroundStyle A_3, Font A_4, int A_5, int A_6)
		{
			Font a_ = A_4;
			if (A_3 != null)
			{
				a_ = A_3.a(A_4);
			}
			SizeF result = this.a(A_1, A_2, a_, A_5, A_6);
			if (A_3 != null)
			{
				A_3.b();
			}
			return result;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x00012A2C File Offset: 0x00010C2C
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

		// Token: 0x04000144 RID: 324
		internal bool a;

		// Token: 0x04000145 RID: 325
		private bool b;

		// Token: 0x04000146 RID: 326
		private StringTrimming a;

		// Token: 0x04000147 RID: 327
		public RightToLeft a;

		// Token: 0x04000148 RID: 328
		private StringAlignment a;

		// Token: 0x04000149 RID: 329
		private StringAlignment b;

		// Token: 0x0400014A RID: 330
		private bool c;

		// Token: 0x0400014B RID: 331
		private bool d;

		// Token: 0x0400014C RID: 332
		private bool e;

		// Token: 0x0400014D RID: 333
		private bool f;

		// Token: 0x0400014E RID: 334
		private StringFormat a;

		// Token: 0x0400014F RID: 335
		private TextFormatFlags a;
	}
}
