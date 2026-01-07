using System;
using System.Drawing;
using C1.C1Excel;

namespace \u009C\u008E\u0004
{
	// Token: 0x02000031 RID: 49
	internal class \u007F\u008F\u0004
	{
		// Token: 0x0600021F RID: 543 RVA: 0x0001001C File Offset: 0x0000C81C
		internal \u007F\u008F\u0004(\u009F\u008E\u0004 br)
		{
			this.\u0001 = br.\u009F\u0097\u0004();
			this.\u0002 = br.\u009F\u0097\u0004();
			this.\u0003 = br.\u009F\u0097\u0004();
			this.\u0004 = br.\u009F\u0097\u0004();
			this.\u0005 = br.\u009F\u0097\u0004();
			this.\u0006 = br.ReadByte();
			this.\u0007 = br.ReadByte();
			this.\u0008 = br.ReadByte();
			this.\u000E = br.ReadByte();
			this.\u000F = br.\u001D\u0005\u0002(true);
			FontStyle fontStyle = FontStyle.Regular;
			if ((this.\u0002 & 1) != 0)
			{
				fontStyle |= FontStyle.Bold;
			}
			if ((this.\u0002 & 2) != 0)
			{
				fontStyle |= FontStyle.Italic;
			}
			if ((this.\u0002 & 4) != 0)
			{
				fontStyle |= FontStyle.Underline;
			}
			if ((this.\u0002 & 8) != 0)
			{
				fontStyle |= FontStyle.Strikeout;
			}
			if (this.\u0004 >= 700)
			{
				fontStyle |= FontStyle.Bold;
			}
			if (this.\u0006 != 0)
			{
				fontStyle |= FontStyle.Underline;
			}
			float num = (float)this.\u0001 / 20f;
			if (num <= 0f)
			{
				num = 0.1f;
			}
			try
			{
				this.\u0010 = new Font(this.\u000F, num, fontStyle, GraphicsUnit.Point, this.\u0008);
			}
			catch
			{
				foreach (FontStyle style in \u007F\u008F\u0004.\u0011)
				{
					try
					{
						this.\u0010 = new Font(this.\u000F, num, style, GraphicsUnit.Point, this.\u0008);
						break;
					}
					catch
					{
					}
				}
			}
			if (this.\u0010 == null)
			{
				this.\u0010 = new Font("Arial", num, fontStyle, GraphicsUnit.Point, this.\u0008);
			}
		}

		// Token: 0x06000220 RID: 544 RVA: 0x000101B4 File Offset: 0x0000C9B4
		internal \u007F\u008F\u0004(string fontName, float fontSize) : this(new Font(fontName, fontSize), Color.Black)
		{
		}

		// Token: 0x06000221 RID: 545 RVA: 0x000101C8 File Offset: 0x0000C9C8
		internal \u007F\u008F\u0004(Font font, Color color)
		{
			this.\u0010 = font;
			this.\u0006 = (font.Underline ? 1 : 0);
			this.\u0003 = XLStyle.\u009D\u009D\u0004(color);
		}

		// Token: 0x06000222 RID: 546 RVA: 0x000101F8 File Offset: 0x0000C9F8
		internal void Save(\u0001\u008F\u0004 bw)
		{
			this.\u0001 = (short)(this.\u0010.Size * 20f);
			int num = 0;
			if (this.\u0010.Bold)
			{
				num |= 1;
			}
			if (this.\u0010.Italic)
			{
				num |= 2;
			}
			if (this.\u0010.Underline)
			{
				num |= 4;
			}
			if (this.\u0010.Strikeout)
			{
				num |= 8;
			}
			this.\u0002 = (short)num;
			this.\u0004 = (this.\u0010.Bold ? 700 : 400);
			this.\u0006 = (this.\u0010.Underline ? 1 : 0);
			this.\u0007 = 0;
			this.\u0008 = this.\u0010.GdiCharSet;
			this.\u000F = this.\u0010.Name;
			bw.\u0005\u0093\u0002(\u0007\u008F\u0004.\u0003);
			bw.Write(this.\u0001);
			bw.Write(this.\u0002);
			bw.Write(this.\u0003);
			bw.Write(this.\u0004);
			bw.Write(this.\u0005);
			bw.Write(this.\u0006);
			bw.Write(this.\u0007);
			bw.Write(this.\u0008);
			bw.Write(this.\u000E);
			if (this.\u0010.GdiVerticalFont)
			{
				bw.\u0008\u0098\u0004("@" + this.\u000F);
			}
			else
			{
				bw.\u0008\u0098\u0004(this.\u000F);
			}
			bw.Close();
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000223 RID: 547 RVA: 0x00010378 File Offset: 0x0000CB78
		internal Font Font
		{
			get
			{
				return this.\u0010;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000224 RID: 548 RVA: 0x00010380 File Offset: 0x0000CB80
		internal int ColorIndex
		{
			get
			{
				return (int)this.\u0003;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000225 RID: 549 RVA: 0x00010388 File Offset: 0x0000CB88
		public float SizeInPoints
		{
			get
			{
				return this.\u0010.SizeInPoints;
			}
		}

		// Token: 0x04000285 RID: 645
		internal short \u0001;

		// Token: 0x04000286 RID: 646
		internal short \u0002;

		// Token: 0x04000287 RID: 647
		internal short \u0003;

		// Token: 0x04000288 RID: 648
		internal short \u0004;

		// Token: 0x04000289 RID: 649
		internal short \u0005;

		// Token: 0x0400028A RID: 650
		internal byte \u0006;

		// Token: 0x0400028B RID: 651
		internal byte \u0007;

		// Token: 0x0400028C RID: 652
		internal byte \u0008;

		// Token: 0x0400028D RID: 653
		internal byte \u000E;

		// Token: 0x0400028E RID: 654
		internal string \u000F;

		// Token: 0x0400028F RID: 655
		internal Font \u0010;

		// Token: 0x04000290 RID: 656
		private static FontStyle[] \u0011 = new FontStyle[]
		{
			FontStyle.Regular,
			FontStyle.Bold,
			FontStyle.Italic,
			FontStyle.Bold | FontStyle.Italic
		};
	}
}
