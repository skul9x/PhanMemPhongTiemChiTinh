using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Janus.Windows.UI
{
	// Token: 0x020000C3 RID: 195
	internal class JNSBW
	{
		// Token: 0x06001709 RID: 5897 RVA: 0x00094F90 File Offset: 0x00093190
		internal JNSBW(bool useTextRenderer)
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

		// Token: 0x0600170A RID: 5898 RVA: 0x00094FE2 File Offset: 0x000931E2
		public StringTrimming a()
		{
			return this.a;
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x00094FEA File Offset: 0x000931EA
		public void a(StringTrimming A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x00095002 File Offset: 0x00093202
		public RightToLeft a()
		{
			return this.a;
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x0009500A File Offset: 0x0009320A
		public void a(RightToLeft A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.c();
			}
		}

		// Token: 0x0600170E RID: 5902 RVA: 0x00095022 File Offset: 0x00093222
		public StringAlignment a()
		{
			return this.a;
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x0009502C File Offset: 0x0009322C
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

		// Token: 0x06001710 RID: 5904 RVA: 0x00095079 File Offset: 0x00093279
		public StringAlignment b()
		{
			return this.b;
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x00095081 File Offset: 0x00093281
		public void b(StringAlignment A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.c();
			}
		}

		// Token: 0x06001712 RID: 5906 RVA: 0x00095099 File Offset: 0x00093299
		public bool a()
		{
			return this.c;
		}

		// Token: 0x06001713 RID: 5907 RVA: 0x000950A1 File Offset: 0x000932A1
		public void a(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.c();
			}
		}

		// Token: 0x06001714 RID: 5908 RVA: 0x000950B9 File Offset: 0x000932B9
		public bool b()
		{
			return this.d;
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x000950C1 File Offset: 0x000932C1
		public void b(bool A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.c();
			}
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x000950D9 File Offset: 0x000932D9
		public bool c()
		{
			return this.e;
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x000950E1 File Offset: 0x000932E1
		public void c(bool A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.c();
			}
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x000950F9 File Offset: 0x000932F9
		public bool d()
		{
			return this.f;
		}

		// Token: 0x06001719 RID: 5913 RVA: 0x00095101 File Offset: 0x00093301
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

		// Token: 0x0600171A RID: 5914 RVA: 0x0009511D File Offset: 0x0009331D
		internal StringFormat a()
		{
			if (this.a == null)
			{
				this.a();
			}
			return this.a;
		}

		// Token: 0x0600171B RID: 5915 RVA: 0x00095133 File Offset: 0x00093333
		public TextFormatFlags a()
		{
			if (this.b)
			{
				this.b();
			}
			return this.a;
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x0009514C File Offset: 0x0009334C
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

		// Token: 0x0600171D RID: 5917 RVA: 0x00095250 File Offset: 0x00093450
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

		// Token: 0x0600171E RID: 5918 RVA: 0x000952AC File Offset: 0x000934AC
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

		// Token: 0x0600171F RID: 5919 RVA: 0x000953F0 File Offset: 0x000935F0
		public void c()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			this.b = true;
		}

		// Token: 0x06001720 RID: 5920 RVA: 0x00095414 File Offset: 0x00093614
		internal void a(Graphics A_1, string A_2, Rectangle A_3, Font A_4, Brush A_5)
		{
			if (this.a && A_5 is SolidBrush)
			{
				TextRenderer.DrawText(A_1, A_2, A_4, A_3, ((SolidBrush)A_5).Color, this.a());
				return;
			}
			A_1.DrawString(A_2, A_4, A_5, A_3, this.a());
		}

		// Token: 0x06001721 RID: 5921 RVA: 0x00095468 File Offset: 0x00093668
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

		// Token: 0x06001722 RID: 5922 RVA: 0x000954D4 File Offset: 0x000936D4
		internal SizeF a(Graphics A_1, string A_2, Font A_3, int A_4)
		{
			if (!this.a)
			{
				return A_1.MeasureString(A_2, A_3, A_4, this.a());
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
				return TextRenderer.MeasureText(A_1, A_2, A_3, new Size(A_4, 0), textFormatFlags);
			}
			return TextRenderer.MeasureText(A_2, A_3, new Size(A_4, 0), textFormatFlags);
		}

		// Token: 0x040008F8 RID: 2296
		internal bool a;

		// Token: 0x040008F9 RID: 2297
		private bool b;

		// Token: 0x040008FA RID: 2298
		private StringTrimming a;

		// Token: 0x040008FB RID: 2299
		public RightToLeft a;

		// Token: 0x040008FC RID: 2300
		private StringAlignment a;

		// Token: 0x040008FD RID: 2301
		private StringAlignment b;

		// Token: 0x040008FE RID: 2302
		private bool c;

		// Token: 0x040008FF RID: 2303
		private bool d;

		// Token: 0x04000900 RID: 2304
		private bool e;

		// Token: 0x04000901 RID: 2305
		private bool f;

		// Token: 0x04000902 RID: 2306
		private StringFormat a;

		// Token: 0x04000903 RID: 2307
		private TextFormatFlags a;
	}
}
