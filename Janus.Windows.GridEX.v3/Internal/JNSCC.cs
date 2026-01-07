using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x02000022 RID: 34
	internal class JNSCC
	{
		// Token: 0x06000877 RID: 2167 RVA: 0x00047010 File Offset: 0x00045210
		internal JNSCC(bool useTextRenderer)
		{
			this.a = useTextRenderer;
			this.b = true;
			this.a = RightToLeft.No;
			this.d = false;
			this.a = StringAlignment.Near;
			this.b = StringAlignment.Center;
			this.a = StringTrimming.None;
			this.e = false;
			this.f = false;
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00047062 File Offset: 0x00045262
		internal JNSCC(bool useTextRenderer, StringTrimming trimming) : this(useTextRenderer)
		{
			this.a = trimming;
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x00047072 File Offset: 0x00045272
		public StringTrimming a()
		{
			return this.a;
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x0004707A File Offset: 0x0004527A
		public void a(StringTrimming A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x00047092 File Offset: 0x00045292
		public RightToLeft a()
		{
			return this.a;
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x0004709A File Offset: 0x0004529A
		public void a(RightToLeft A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x000470B2 File Offset: 0x000452B2
		public StringAlignment a()
		{
			return this.a;
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x000470BC File Offset: 0x000452BC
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

		// Token: 0x0600087F RID: 2175 RVA: 0x00047109 File Offset: 0x00045309
		public StringAlignment b()
		{
			return this.b;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x00047111 File Offset: 0x00045311
		public void b(StringAlignment A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.c();
			}
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x00047129 File Offset: 0x00045329
		public bool a()
		{
			return this.c;
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x00047131 File Offset: 0x00045331
		public void a(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.c();
			}
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00047149 File Offset: 0x00045349
		public bool b()
		{
			return this.d;
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x00047151 File Offset: 0x00045351
		public void b(bool A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.c();
			}
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x00047169 File Offset: 0x00045369
		public bool c()
		{
			return this.e;
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x00047171 File Offset: 0x00045371
		public void c(bool A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.c();
			}
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00047189 File Offset: 0x00045389
		public bool d()
		{
			return this.f;
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x00047191 File Offset: 0x00045391
		public void d(bool A_1)
		{
			if (this.f != A_1)
			{
				this.f = A_1;
				this.c();
			}
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x000471A9 File Offset: 0x000453A9
		public bool e()
		{
			return this.g;
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x000471B1 File Offset: 0x000453B1
		public void e(bool A_1)
		{
			if (this.g != A_1)
			{
				this.g = A_1;
				if (A_1)
				{
					this.a = false;
				}
			}
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x000471CD File Offset: 0x000453CD
		internal StringFormat a()
		{
			if (this.a == null)
			{
				this.a();
			}
			return this.a;
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x000471E3 File Offset: 0x000453E3
		public TextFormatFlags a()
		{
			if (this.b)
			{
				this.b();
			}
			return this.a;
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x000471FC File Offset: 0x000453FC
		private void a()
		{
			StringFormatFlags stringFormatFlags = StringFormatFlags.FitBlackBox | StringFormatFlags.MeasureTrailingSpaces;
			if (!this.b())
			{
				stringFormatFlags |= StringFormatFlags.NoWrap;
				stringFormatFlags |= StringFormatFlags.LineLimit;
			}
			else
			{
				stringFormatFlags |= StringFormatFlags.LineLimit;
			}
			if (this.g)
			{
				stringFormatFlags |= StringFormatFlags.DirectionVertical;
			}
			if (this.a == RightToLeft.Yes)
			{
				stringFormatFlags |= StringFormatFlags.DirectionRightToLeft;
			}
			this.a = new StringFormat(stringFormatFlags);
			this.a.LineAlignment = this.b;
			this.a.Alignment = this.a;
			this.a.Trimming = this.a;
			if (this.f)
			{
				this.a.HotkeyPrefix = HotkeyPrefix.Show;
			}
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x000472A0 File Offset: 0x000454A0
		private TextFormatFlags b()
		{
			TextFormatFlags textFormatFlags = TextFormatFlags.PreserveGraphicsClipping;
			if (this.a == RightToLeft.Yes)
			{
				textFormatFlags |= TextFormatFlags.RightToLeft;
			}
			textFormatFlags = textFormatFlags;
			if (this.c())
			{
				textFormatFlags |= TextFormatFlags.NoPadding;
			}
			if (!this.b())
			{
				textFormatFlags |= TextFormatFlags.SingleLine;
			}
			else
			{
				textFormatFlags |= TextFormatFlags.WordBreak;
				textFormatFlags |= TextFormatFlags.TextBoxControl;
			}
			if (!this.f)
			{
				textFormatFlags |= TextFormatFlags.NoPrefix;
			}
			return textFormatFlags;
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00047304 File Offset: 0x00045504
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
			if (this.c)
			{
				this.a |= TextFormatFlags.NoClipping;
			}
			this.b = false;
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x00047462 File Offset: 0x00045662
		public void c()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.b = true;
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x00047488 File Offset: 0x00045688
		internal void a(Graphics A_1, string A_2, Rectangle A_3, Font A_4, Brush A_5)
		{
			SolidBrush solidBrush = A_5 as SolidBrush;
			if (this.a && solidBrush != null)
			{
				TextRenderer.DrawText(A_1, A_2, A_4, A_3, solidBrush.Color, this.a());
				return;
			}
			A_1.DrawString(A_2, A_4, A_5, A_3, this.a());
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x000474D8 File Offset: 0x000456D8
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

		// Token: 0x06000893 RID: 2195 RVA: 0x00047544 File Offset: 0x00045744
		internal SizeF a(Graphics A_1, string A_2, Font A_3, int A_4)
		{
			if (!this.a)
			{
				return A_1.MeasureString(A_2, A_3, A_4, this.a());
			}
			TextFormatFlags flags = this.b();
			if (this.c())
			{
				return TextRenderer.MeasureText(A_1, A_2, A_3, new Size(A_4, 0), flags);
			}
			return TextRenderer.MeasureText(A_2, A_3, new Size(A_4, 0), flags);
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x000475A8 File Offset: 0x000457A8
		internal SizeF a(Graphics A_1, string A_2, Font A_3, int A_4, bool A_5)
		{
			if (A_5)
			{
				string[] array = A_2.Split(new char[]
				{
					'\n'
				});
				SizeF result = new SizeF(0f, 0f);
				bool flag = this.d;
				this.d = false;
				if (array == null || array.Length == 1)
				{
					result = this.a(A_1, A_2, A_3, A_4);
				}
				else
				{
					for (int i = 0; i < array.Length; i++)
					{
						SizeF sizeF = this.a(A_1, array[i], A_3, A_4);
						if (sizeF.Height > result.Height)
						{
							result.Height = sizeF.Height;
						}
						if (sizeF.Width > result.Width)
						{
							result.Width = sizeF.Width;
						}
					}
				}
				this.d = flag;
				return result;
			}
			return this.a(A_1, A_2, A_3, A_4);
		}

		// Token: 0x040002D3 RID: 723
		private const StringFormatFlags _Deleted;

		// Token: 0x040002D4 RID: 724
		internal bool a;

		// Token: 0x040002D5 RID: 725
		private bool b;

		// Token: 0x040002D6 RID: 726
		private StringTrimming a;

		// Token: 0x040002D7 RID: 727
		public RightToLeft a;

		// Token: 0x040002D8 RID: 728
		private StringAlignment a;

		// Token: 0x040002D9 RID: 729
		private StringAlignment b;

		// Token: 0x040002DA RID: 730
		private bool c;

		// Token: 0x040002DB RID: 731
		private bool d;

		// Token: 0x040002DC RID: 732
		private bool e;

		// Token: 0x040002DD RID: 733
		private bool f;

		// Token: 0x040002DE RID: 734
		private bool g;

		// Token: 0x040002DF RID: 735
		private StringFormat a;

		// Token: 0x040002E0 RID: 736
		private TextFormatFlags a;
	}
}
