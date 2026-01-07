using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000042 RID: 66
	internal class JNSA
	{
		// Token: 0x060008BF RID: 2239 RVA: 0x000465E0 File Offset: 0x000447E0
		internal JNSA(bool useTextRenderer)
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

		// Token: 0x060008C0 RID: 2240 RVA: 0x00046632 File Offset: 0x00044832
		public StringTrimming a()
		{
			return this.a;
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x0004663A File Offset: 0x0004483A
		public void a(StringTrimming A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x00046652 File Offset: 0x00044852
		public Font a()
		{
			return this.a;
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x0004665A File Offset: 0x0004485A
		public void a(Font A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00046663 File Offset: 0x00044863
		public RightToLeft a()
		{
			return this.a;
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x0004666B File Offset: 0x0004486B
		public void a(RightToLeft A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x00046683 File Offset: 0x00044883
		public StringAlignment a()
		{
			return this.a;
		}

		// Token: 0x060008C7 RID: 2247 RVA: 0x0004668C File Offset: 0x0004488C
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

		// Token: 0x060008C8 RID: 2248 RVA: 0x000466D9 File Offset: 0x000448D9
		public StringAlignment b()
		{
			return this.b;
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x000466E1 File Offset: 0x000448E1
		public void b(StringAlignment A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.c();
			}
		}

		// Token: 0x060008CA RID: 2250 RVA: 0x000466F9 File Offset: 0x000448F9
		public bool a()
		{
			return this.c;
		}

		// Token: 0x060008CB RID: 2251 RVA: 0x00046701 File Offset: 0x00044901
		public void a(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.c();
			}
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x00046719 File Offset: 0x00044919
		public bool b()
		{
			return this.d;
		}

		// Token: 0x060008CD RID: 2253 RVA: 0x00046721 File Offset: 0x00044921
		public void b(bool A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.c();
			}
		}

		// Token: 0x060008CE RID: 2254 RVA: 0x00046739 File Offset: 0x00044939
		public bool c()
		{
			return this.e;
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x00046741 File Offset: 0x00044941
		public void c(bool A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.c();
			}
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00046759 File Offset: 0x00044959
		public bool d()
		{
			return this.f;
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x00046761 File Offset: 0x00044961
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

		// Token: 0x060008D2 RID: 2258 RVA: 0x0004677D File Offset: 0x0004497D
		internal StringFormat a()
		{
			if (this.a == null)
			{
				this.a();
			}
			return this.a;
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x00046793 File Offset: 0x00044993
		public TextFormatFlags a()
		{
			if (this.b)
			{
				this.b();
			}
			return this.a;
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x000467AC File Offset: 0x000449AC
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

		// Token: 0x060008D5 RID: 2261 RVA: 0x000468B0 File Offset: 0x00044AB0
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

		// Token: 0x060008D6 RID: 2262 RVA: 0x00046914 File Offset: 0x00044B14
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

		// Token: 0x060008D7 RID: 2263 RVA: 0x00046A58 File Offset: 0x00044C58
		public void c()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.b = true;
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x00046A7C File Offset: 0x00044C7C
		internal void a(Graphics A_1, string A_2, Rectangle A_3, Font A_4, Brush A_5)
		{
			if (this.a && A_5 is SolidBrush)
			{
				TextRenderer.DrawText(A_1, A_2, A_4, A_3, ((SolidBrush)A_5).Color, this.a());
				return;
			}
			A_1.DrawString(A_2, A_4, A_5, A_3, this.a());
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x00046AD0 File Offset: 0x00044CD0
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

		// Token: 0x060008DA RID: 2266 RVA: 0x00046B3C File Offset: 0x00044D3C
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

		// Token: 0x040003CA RID: 970
		internal bool a;

		// Token: 0x040003CB RID: 971
		private bool b;

		// Token: 0x040003CC RID: 972
		private StringTrimming a;

		// Token: 0x040003CD RID: 973
		private Font a;

		// Token: 0x040003CE RID: 974
		public RightToLeft a;

		// Token: 0x040003CF RID: 975
		private StringAlignment a;

		// Token: 0x040003D0 RID: 976
		private StringAlignment b;

		// Token: 0x040003D1 RID: 977
		private bool c;

		// Token: 0x040003D2 RID: 978
		private bool d;

		// Token: 0x040003D3 RID: 979
		private bool e;

		// Token: 0x040003D4 RID: 980
		private bool f;

		// Token: 0x040003D5 RID: 981
		private StringFormat a;

		// Token: 0x040003D6 RID: 982
		private TextFormatFlags a;
	}
}
