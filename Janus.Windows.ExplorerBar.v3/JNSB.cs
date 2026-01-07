using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000029 RID: 41
	internal class JNSB
	{
		// Token: 0x06000459 RID: 1113 RVA: 0x0001AFF8 File Offset: 0x000191F8
		internal JNSB(bool useTextRenderer)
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

		// Token: 0x0600045A RID: 1114 RVA: 0x0001B04A File Offset: 0x0001924A
		public StringTrimming a()
		{
			return this.a;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0001B052 File Offset: 0x00019252
		public void a(StringTrimming A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x0001B06A File Offset: 0x0001926A
		public Font a()
		{
			return this.a;
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x0001B072 File Offset: 0x00019272
		public void a(Font A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0001B07B File Offset: 0x0001927B
		public RightToLeft a()
		{
			return this.a;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x0001B083 File Offset: 0x00019283
		public void a(RightToLeft A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x0001B09B File Offset: 0x0001929B
		public StringAlignment a()
		{
			return this.a;
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x0001B0A4 File Offset: 0x000192A4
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

		// Token: 0x06000462 RID: 1122 RVA: 0x0001B0F1 File Offset: 0x000192F1
		public StringAlignment b()
		{
			return this.b;
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x0001B0F9 File Offset: 0x000192F9
		public void b(StringAlignment A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.c();
			}
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0001B111 File Offset: 0x00019311
		public bool a()
		{
			return this.c;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0001B119 File Offset: 0x00019319
		public void a(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.c();
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x0001B131 File Offset: 0x00019331
		public bool b()
		{
			return this.d;
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0001B139 File Offset: 0x00019339
		public void b(bool A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.c();
			}
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x0001B151 File Offset: 0x00019351
		public bool c()
		{
			return this.e;
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0001B159 File Offset: 0x00019359
		public void c(bool A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.c();
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0001B171 File Offset: 0x00019371
		public bool d()
		{
			return this.f;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0001B179 File Offset: 0x00019379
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

		// Token: 0x0600046C RID: 1132 RVA: 0x0001B195 File Offset: 0x00019395
		internal StringFormat a()
		{
			if (this.a == null)
			{
				this.a();
			}
			return this.a;
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0001B1AB File Offset: 0x000193AB
		public TextFormatFlags a()
		{
			if (this.b)
			{
				this.b();
			}
			return this.a;
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0001B1C4 File Offset: 0x000193C4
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

		// Token: 0x0600046F RID: 1135 RVA: 0x0001B2C8 File Offset: 0x000194C8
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
			}
			if (!this.e)
			{
				textFormatFlags |= TextFormatFlags.NoPrefix;
			}
			return textFormatFlags;
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0001B324 File Offset: 0x00019524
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

		// Token: 0x06000471 RID: 1137 RVA: 0x0001B468 File Offset: 0x00019668
		public void c()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.b = true;
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0001B48C File Offset: 0x0001968C
		internal void a(Graphics A_1, string A_2, Rectangle A_3, Font A_4, Brush A_5)
		{
			if (this.a && A_5 is SolidBrush)
			{
				TextRenderer.DrawText(A_1, A_2, A_4, A_3, ((SolidBrush)A_5).Color, this.a());
				return;
			}
			A_1.DrawString(A_2, A_4, A_5, A_3, this.a());
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0001B4E0 File Offset: 0x000196E0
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

		// Token: 0x06000474 RID: 1140 RVA: 0x0001B54C File Offset: 0x0001974C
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

		// Token: 0x04000210 RID: 528
		internal bool a;

		// Token: 0x04000211 RID: 529
		private bool b;

		// Token: 0x04000212 RID: 530
		private StringTrimming a;

		// Token: 0x04000213 RID: 531
		private Font a;

		// Token: 0x04000214 RID: 532
		public RightToLeft a;

		// Token: 0x04000215 RID: 533
		private StringAlignment a;

		// Token: 0x04000216 RID: 534
		private StringAlignment b;

		// Token: 0x04000217 RID: 535
		private bool c;

		// Token: 0x04000218 RID: 536
		private bool d;

		// Token: 0x04000219 RID: 537
		private bool e;

		// Token: 0x0400021A RID: 538
		private bool f;

		// Token: 0x0400021B RID: 539
		private StringFormat a;

		// Token: 0x0400021C RID: 540
		private TextFormatFlags a;
	}
}
