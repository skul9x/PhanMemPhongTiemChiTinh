using System;
using System.Drawing;
using System.Drawing.Text;
using Aspose.Words.NS069;

namespace Aspose.Words.NS067
{
	// Token: 0x0200051A RID: 1306
	internal class c000595
	{
		// Token: 0x06003125 RID: 12581 RVA: 0x00114144 File Offset: 0x00112344
		private c000595(string fontName, int fontSize, FontStyle fontStyle, c000591 measureContext, c000589 cacheContext)
		{
			this.f000fa9 = measureContext;
			this.f000faa = cacheContext;
			float num = c000603.m00109b(fontSize);
			if (0f >= num)
			{
				num = float.Epsilon;
			}
			try
			{
				this.f0007c4 = new Font(fontName, num, fontStyle, GraphicsUnit.Point);
			}
			catch
			{
				this.f0007c4 = new Font("Times New Roman", num, FontStyle.Regular, GraphicsUnit.Point);
			}
			FontFamily fontFamily = this.f0007c4.FontFamily;
			int emHeight = fontFamily.GetEmHeight(fontStyle);
			float num2 = this.f0007c4.SizeInPoints / (float)emHeight;
			this.f001a7c = c000603.m00109a((float)fontFamily.GetCellAscent(fontStyle) * num2);
			this.f001a7d = c000603.m00109a((float)fontFamily.GetCellDescent(fontStyle) * num2);
			this.f00109f = c000603.m00109a((float)fontFamily.GetLineSpacing(fontStyle) * num2);
		}

		// Token: 0x06003127 RID: 12583 RVA: 0x00114234 File Offset: 0x00112434
		internal static c000595 m000f62(string p0, int p1, FontStyle p2, c000591 p3, c000589 p4)
		{
			c000593 key = new c000593(new object[]
			{
				p0,
				p1,
				p2
			});
			c000595 c = p4.f001a4f[key] as c000595;
			if (c == null)
			{
				c = (p4.f001a4f[key] = new c000595(p0, p1, p2, p3, p4));
			}
			return c;
		}

		// Token: 0x06003128 RID: 12584 RVA: 0x00114298 File Offset: 0x00112498
		public static implicit operator Font(c000595 font)
		{
			return font.f0007c4;
		}

		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06003129 RID: 12585 RVA: 0x001142A0 File Offset: 0x001124A0
		internal c000594 p000415
		{
			get
			{
				if (this.f001a7b == null)
				{
					this.f001a7b = c000594.m000f62(this, this.f000faa);
				}
				return this.f001a7b;
			}
		}

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x0600312A RID: 12586 RVA: 0x001142C4 File Offset: 0x001124C4
		internal int p000416
		{
			get
			{
				return this.f001a7c + this.f001a7d;
			}
		}

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x0600312B RID: 12587 RVA: 0x001142D4 File Offset: 0x001124D4
		internal int p000417
		{
			get
			{
				return this.f00109f - this.p000416;
			}
		}

		// Token: 0x0600312C RID: 12588 RVA: 0x001142E4 File Offset: 0x001124E4
		internal int[] m000f65(string p0)
		{
			return c000595.m000f65(p0, this, this.f000fa9.p00040f, this.f000fa9.p000143);
		}

		// Token: 0x0600312D RID: 12589 RVA: 0x00114308 File Offset: 0x00112508
		internal static int[] m000f65(string p0, Font p1, Graphics p2, StringFormat p3)
		{
			int length = p0.Length;
			RectangleF[] array = new RectangleF[length];
			c000595.f001a7e.Length = 1;
			for (int i = 0; i < length; i++)
			{
				c000595.f001a7e.First = i;
				c000595.f001a7f[0] = c000595.f001a7e;
				p3.SetMeasurableCharacterRanges(c000595.f001a7f);
				array[i] = p2.MeasureCharacterRanges(p0, p1, RectangleF.Empty, p3)[0].GetBounds(p2);
			}
			int[] array2 = new int[array.Length];
			for (int j = 0; j < array.Length; j++)
			{
				array2[j] = c000603.m00109a(array[j].Width);
			}
			return array2;
		}

		// Token: 0x0600312E RID: 12590 RVA: 0x001143BC File Offset: 0x001125BC
		internal SizeF m000559(string p0)
		{
			return this.m000559(p0, this);
		}

		// Token: 0x0600312F RID: 12591 RVA: 0x001143CC File Offset: 0x001125CC
		internal SizeF m000559(string p0, Font p1)
		{
			SizeF result;
			try
			{
				if (p0 == null || 0 >= p0.Length)
				{
					result = new SizeF(0f, 0f);
				}
				else if (p0.Length > 1024)
				{
					result = new SizeF(10240f, 0f);
				}
				else
				{
					float num = 0f;
					SizeF sizeF = SizeF.Empty;
					int i = 0;
					int length = p0.Length;
					while (i < length)
					{
						int num2 = Math.Min(length - i, 1024);
						string text = p0.Substring(i, num2);
						if (this.f000fa9.p00040f.TextRenderingHint == TextRenderingHint.AntiAlias || this.f000fa9.p00040f.TextRenderingHint == TextRenderingHint.AntiAliasGridFit)
						{
							sizeF = this.f000fa9.p00040f.MeasureString(text, this, 0, this.f000fa9.p000143);
						}
						else
						{
							c000595.f001a7e.First = 0;
							c000595.f001a7e.Length = text.Length;
							c000595.f001a7f[0] = c000595.f001a7e;
							this.f000fa9.p000143.SetMeasurableCharacterRanges(c000595.f001a7f);
							sizeF = this.f000fa9.p00040f.MeasureCharacterRanges(text, this, RectangleF.Empty, this.f000fa9.p000143)[0].GetBounds(this.f000fa9.p00040f).Size;
						}
						num += sizeF.Width;
						i += num2;
					}
					result = new SizeF(num, sizeF.Height);
				}
			}
			catch
			{
				throw;
			}
			return result;
		}

		// Token: 0x06003130 RID: 12592 RVA: 0x00114574 File Offset: 0x00112774
		~c000595()
		{
			if (this.f0007c4 != null)
			{
				this.f0007c4.Dispose();
			}
		}

		// Token: 0x04002627 RID: 9767
		private c000594 f001a7b;

		// Token: 0x04002628 RID: 9768
		private readonly c000591 f000fa9;

		// Token: 0x04002629 RID: 9769
		private readonly c000589 f000faa;

		// Token: 0x0400262A RID: 9770
		internal readonly int f00109f;

		// Token: 0x0400262B RID: 9771
		internal readonly int f001a7c;

		// Token: 0x0400262C RID: 9772
		internal readonly int f001a7d;

		// Token: 0x0400262D RID: 9773
		internal readonly Font f0007c4;

		// Token: 0x0400262E RID: 9774
		private static CharacterRange f001a7e = new CharacterRange(0, 1);

		// Token: 0x0400262F RID: 9775
		private static readonly CharacterRange[] f001a7f = new CharacterRange[1];
	}
}
