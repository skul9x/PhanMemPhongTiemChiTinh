using System;
using System.Drawing;

namespace Janus.Windows.Common
{
	// Token: 0x02000016 RID: 22
	public class Office2007SchemeInformation
	{
		// Token: 0x06000166 RID: 358 RVA: 0x00007878 File Offset: 0x00006878
		internal static void a()
		{
			Office2007SchemeInformation.a = null;
			Office2007SchemeInformation.a = null;
			Office2007SchemeInformation.a = null;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x0000788C File Offset: 0x0000688C
		private static Color[] a()
		{
			if (Office2007SchemeInformation.a == null)
			{
				Office2007SchemeInformation.a = Office2007SchemeInformation.a(VisualStyleManager.DefaultOffice2007ColorScheme, VisualStyleManager.DefaultOffice2007CustomColor);
			}
			return Office2007SchemeInformation.a;
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000078AE File Offset: 0x000068AE
		public static Color[] GetSchemeColors()
		{
			return Office2007SchemeInformation.a();
		}

		// Token: 0x06000169 RID: 361 RVA: 0x000078B5 File Offset: 0x000068B5
		public static Color[] GetSchemeColors(Office2007ColorScheme officeColorScheme)
		{
			return Office2007SchemeInformation.GetSchemeColors(officeColorScheme, Color.Empty);
		}

		// Token: 0x0600016A RID: 362 RVA: 0x000078C4 File Offset: 0x000068C4
		public static Color[] GetSchemeColors(Office2007ColorScheme officeColorScheme, Color customColor)
		{
			if (customColor == Color.Empty)
			{
				customColor = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			if (officeColorScheme == Office2007ColorScheme.Default)
			{
				officeColorScheme = VisualStyleManager.DefaultOffice2007ColorScheme;
			}
			if (officeColorScheme == VisualStyleManager.DefaultOffice2007ColorScheme && customColor == VisualStyleManager.DefaultOffice2007CustomColor)
			{
				return Office2007SchemeInformation.a();
			}
			return Office2007SchemeInformation.a(officeColorScheme, customColor);
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00007911 File Offset: 0x00006911
		private static Office2007ScrollBarRenderer a()
		{
			if (Office2007SchemeInformation.a == null)
			{
				Office2007SchemeInformation.a = new Office2007ScrollBarRenderer(VisualStyleManager.DefaultOffice2007ColorScheme, VisualStyleManager.DefaultOffice2007CustomColor);
			}
			return Office2007SchemeInformation.a;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00007934 File Offset: 0x00006934
		public static Office2007ScrollBarRenderer GetScrollbarRenderer(Office2007ColorScheme officeColorScheme, Color customColor)
		{
			if (customColor == Color.Empty)
			{
				customColor = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			if (officeColorScheme == Office2007ColorScheme.Default)
			{
				officeColorScheme = VisualStyleManager.DefaultOffice2007ColorScheme;
			}
			if (officeColorScheme == VisualStyleManager.DefaultOffice2007ColorScheme && customColor == VisualStyleManager.DefaultOffice2007CustomColor)
			{
				return Office2007SchemeInformation.a();
			}
			return new Office2007ScrollBarRenderer(officeColorScheme, customColor);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00007981 File Offset: 0x00006981
		private static Office2007ControlRenderer a()
		{
			if (Office2007SchemeInformation.a == null)
			{
				Office2007SchemeInformation.a = new Office2007ControlRenderer(VisualStyleManager.DefaultOffice2007ColorScheme, VisualStyleManager.DefaultOffice2007CustomColor);
			}
			return Office2007SchemeInformation.a;
		}

		// Token: 0x0600016E RID: 366 RVA: 0x000079A4 File Offset: 0x000069A4
		public static Office2007ControlRenderer GetControlRenderer(Office2007ColorScheme officeColorScheme, Color customColor)
		{
			if (customColor == Color.Empty)
			{
				customColor = VisualStyleManager.DefaultOffice2007CustomColor;
			}
			if (officeColorScheme == Office2007ColorScheme.Default)
			{
				officeColorScheme = VisualStyleManager.DefaultOffice2007ColorScheme;
			}
			if (officeColorScheme == VisualStyleManager.DefaultOffice2007ColorScheme && customColor == VisualStyleManager.DefaultOffice2007CustomColor)
			{
				return Office2007SchemeInformation.a();
			}
			return new Office2007ControlRenderer(officeColorScheme, customColor);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x000079F4 File Offset: 0x000069F4
		private static Color[] a(Office2007ColorScheme A_0, Color A_1)
		{
			switch (A_0)
			{
			case Office2007ColorScheme.Silver:
				return Office2007SchemeInformation.b();
			case Office2007ColorScheme.Black:
				return Office2007SchemeInformation.d();
			case Office2007ColorScheme.Custom:
				return Office2007SchemeInformation.a(A_1);
			default:
				return Office2007SchemeInformation.c();
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00007A34 File Offset: 0x00006A34
		private static Color[] a(Color A_0)
		{
			float brightness = A_0.GetBrightness();
			if ((double)brightness <= 0.25)
			{
				return Office2007SchemeInformation.b(A_0);
			}
			if ((double)brightness >= 0.75)
			{
				return Office2007SchemeInformation.c(A_0);
			}
			return Office2007SchemeInformation.d(A_0);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00007A78 File Offset: 0x00006A78
		private static Color[] b(Color A_0)
		{
			Color[] array = new Color[271];
			Color color = A_0;
			A_0 = Office2007SchemeInformation.a(A_0, Color.White, 50);
			Color color2 = A_0;
			Color color3 = Office2007SchemeInformation.a(color, Color.White, 25);
			Color color4 = Office2007SchemeInformation.a(color, Color.White, 10);
			Color color5 = color;
			Color color6 = Office2007SchemeInformation.a(color, Color.White, 65);
			Color color7 = Office2007SchemeInformation.a(color, Color.White, 75);
			Color color8 = Office2007SchemeInformation.a(color, Color.White, 90);
			Office2007SchemeInformation.a(array);
			array[13] = Office2007SchemeInformation.a(color, Color.White, 10);
			array[219] = Office2007SchemeInformation.a(color, Color.White, 40);
			array[12] = Office2007SchemeInformation.a(color, Color.White, 35);
			array[192] = color2;
			array[14] = color3;
			array[11] = color6;
			array[17] = color3;
			array[18] = color6;
			array[19] = color4;
			array[16] = color3;
			array[20] = Office2007SchemeInformation.a(A_0, Color.White, 60);
			array[21] = Office2007SchemeInformation.a(color2, Color.White, 55);
			array[22] = Office2007SchemeInformation.a(color2, Color.White, 40);
			array[23] = Office2007SchemeInformation.a(color2, Color.White, 90);
			array[24] = color6;
			array[25] = color2;
			array[32] = color3;
			array[33] = color5;
			array[26] = Office2007SchemeInformation.a(color2, Color.White, 65);
			array[27] = Office2007SchemeInformation.a(color2, Color.White, 85);
			array[28] = color8;
			array[29] = Color.White;
			array[30] = color7;
			array[31] = color3;
			array[34] = array[32];
			array[35] = array[33];
			array[167] = Color.FromArgb(254, 209, 94);
			array[161] = Color.White;
			array[15] = Color.FromArgb(255, 208, 32);
			array[36] = Office2007SchemeInformation.a(color2, Color.Black, 10);
			array[37] = color4;
			array[39] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[40] = Office2007SchemeInformation.a(A_0, Color.White, 30);
			array[41] = Office2007SchemeInformation.a(A_0, Color.White, 10);
			array[42] = Office2007SchemeInformation.a(A_0, Color.White, 80);
			array[205] = color3;
			array[206] = color5;
			array[209] = Office2007SchemeInformation.a(A_0, Color.White, 75);
			array[210] = Office2007SchemeInformation.a(A_0, Color.White, 85);
			array[207] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[208] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[50] = Office2007SchemeInformation.a(A_0, Color.White, 80);
			array[51] = Office2007SchemeInformation.a(A_0, Color.White, 60);
			array[53] = Office2007SchemeInformation.a(color, Color.White, 85);
			array[54] = Office2007SchemeInformation.a(color, Color.White, 90);
			array[55] = Office2007SchemeInformation.a(color, Color.White, 82);
			array[56] = Office2007SchemeInformation.a(color, Color.White, 92);
			array[52] = color4;
			array[57] = Office2007SchemeInformation.a(color, Color.White, 85);
			array[58] = Office2007SchemeInformation.a(color, Color.White, 97);
			array[59] = color4;
			array[175] = Office2007SchemeInformation.a(color, Color.White, 30);
			array[176] = Office2007SchemeInformation.a(color, Color.White, 15);
			array[177] = Office2007SchemeInformation.a(color, Color.White, 10);
			array[178] = Office2007SchemeInformation.a(color, Color.White, 10);
			array[179] = Office2007SchemeInformation.a(color, Color.White, 15);
			array[180] = Office2007SchemeInformation.a(color, Color.Black, 20);
			array[181] = Office2007SchemeInformation.a(color, Color.White, 10);
			array[62] = color4;
			array[63] = Office2007SchemeInformation.a(color, Color.White, 35);
			array[64] = Office2007SchemeInformation.a(color, Color.White, 50);
			array[65] = Office2007SchemeInformation.a(color, Color.White, 35);
			array[182] = Office2007SchemeInformation.a(A_0, Color.White, 55);
			array[183] = Office2007SchemeInformation.a(A_0, Color.White, 40);
			array[184] = Office2007SchemeInformation.a(A_0, Color.White, 35);
			array[185] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[43] = Office2007SchemeInformation.a(color, Color.White, 40);
			array[44] = Office2007SchemeInformation.a(color, Color.White, 20);
			array[193] = Color.FromArgb(32, Color.White);
			array[45] = Color.FromArgb(80, 255, 255, 255);
			array[46] = Color.FromArgb(40, 255, 255, 255);
			array[201] = Color.FromArgb(8, 255, 255, 255);
			array[194] = Color.FromArgb(48, 255, 255, 255);
			array[195] = Color.FromArgb(4, 255, 255, 255);
			array[66] = Office2007SchemeInformation.a(A_0, Color.White, 30);
			array[67] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[68] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[69] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[60] = Office2007SchemeInformation.a(color, Color.White, 25);
			array[61] = Office2007SchemeInformation.a(color, Color.White, 35);
			array[48] = Office2007SchemeInformation.a(A_0, Color.White, 15);
			array[49] = Office2007SchemeInformation.a(A_0, Color.White, 20);
			array[47] = color3;
			array[138] = color4;
			array[139] = Office2007SchemeInformation.a(A_0, Color.FromArgb(183, 183, 183), 80);
			array[140] = color8;
			array[141] = color7;
			array[142] = color6;
			array[143] = color8;
			array[144] = Office2007SchemeInformation.a(A_0, Color.White, 95);
			array[145] = Office2007SchemeInformation.a(A_0, Color.White, 85);
			array[146] = Office2007SchemeInformation.a(A_0, Color.White, 75);
			array[147] = Office2007SchemeInformation.a(A_0, Color.White, 85);
			array[148] = Office2007SchemeInformation.a(color, Color.White, 25);
			array[149] = Office2007SchemeInformation.a(color, Color.White, 33);
			array[150] = Office2007SchemeInformation.a(color, Color.White, 40);
			array[151] = Office2007SchemeInformation.a(color, Color.White, 45);
			array[152] = Office2007SchemeInformation.a(color, Color.White, 37);
			array[153] = Office2007SchemeInformation.a(color, Color.White, 34);
			array[204] = Office2007SchemeInformation.a(color, Color.White, 47);
			array[154] = Office2007SchemeInformation.a(color, Color.White, 30);
			array[155] = Office2007SchemeInformation.a(color, Color.White, 50);
			array[156] = Office2007SchemeInformation.a(color, Color.White, 65);
			array[157] = Color.FromArgb(0, 0, 0, 0);
			array[158] = Office2007SchemeInformation.a(A_0, Color.FromArgb(146, 146, 146), 80);
			array[159] = color2;
			array[160] = color6;
			array[249] = color5;
			array[250] = color4;
			array[251] = color3;
			array[252] = Color.White;
			array[253] = Office2007SchemeInformation.a(color, Color.White, 30);
			array[254] = Office2007SchemeInformation.a(color, Color.White, 50);
			array[255] = Office2007SchemeInformation.a(color, Color.White, 65);
			array[256] = Color.Transparent;
			array[162] = color;
			array[203] = Color.FromArgb(255, 255, 255);
			array[163] = Office2007SchemeInformation.a(color, Color.White, 85);
			array[164] = Office2007SchemeInformation.a(color, Color.White, 25);
			array[165] = Office2007SchemeInformation.a(color, Color.White, 20);
			array[166] = Office2007SchemeInformation.a(color, Color.White, 15);
			array[196] = Office2007SchemeInformation.a(color, Color.White, 25);
			array[197] = Color.White;
			array[198] = Office2007SchemeInformation.a(color, Color.White, 87);
			array[199] = Office2007SchemeInformation.a(color, Color.White, 78);
			array[200] = Office2007SchemeInformation.a(color, Color.White, 97);
			array[118] = color3;
			array[119] = color3;
			array[120] = Color.White;
			array[121] = Color.White;
			array[122] = color6;
			array[123] = Office2007SchemeInformation.a(color, Color.White, 35);
			array[124] = color6;
			array[125] = Color.White;
			array[168] = color3;
			array[169] = color2;
			array[170] = Office2007SchemeInformation.a(color, Color.White, 90);
			array[171] = Office2007SchemeInformation.a(color, Color.White, 60);
			array[172] = Office2007SchemeInformation.a(color, Color.White, 50);
			array[173] = Office2007SchemeInformation.a(color, Color.White, 70);
			array[174] = Office2007SchemeInformation.a(color, Color.White, 40);
			array[186] = color7;
			array[187] = color4;
			array[188] = color5;
			array[189] = color2;
			array[190] = Office2007SchemeInformation.a(A_0, Color.White, 95);
			array[191] = color4;
			array[7] = color7;
			array[8] = color2;
			array[9] = color3;
			array[10] = color4;
			array[1] = Office2007SchemeInformation.a(A_0, Color.White, 95);
			array[0] = color4;
			array[2] = color8;
			array[3] = color6;
			array[4] = color7;
			array[5] = color6;
			array[6] = color2;
			array[116] = Color.FromArgb(242, 149, 54);
			array[117] = Color.FromArgb(255, 227, 149);
			array[211] = Office2007SchemeInformation.a(A_0, Color.Black, 0);
			array[212] = Office2007SchemeInformation.a(A_0, Color.Black, 5);
			array[213] = color5;
			array[214] = color4;
			array[215] = Office2007SchemeInformation.a(A_0, Color.White, 90);
			array[216] = Office2007SchemeInformation.a(A_0, Color.White, 75);
			array[217] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[218] = Office2007SchemeInformation.a(A_0, Color.White, 90);
			array[220] = Office2007SchemeInformation.a(color, Color.White, 50);
			array[221] = Office2007SchemeInformation.a(color, Color.White, 30);
			array[222] = Color.FromArgb(12, 255, 255, 255);
			array[223] = Color.FromArgb(16, 255, 255, 255);
			array[224] = Color.FromArgb(32, 255, 255, 255);
			array[225] = Color.FromArgb(160, Color.White);
			array[226] = Color.FromArgb(96, Color.White);
			array[227] = Office2007SchemeInformation.a(color, Color.White, 35);
			array[228] = Office2007SchemeInformation.a(color, Color.White, 35);
			array[229] = Office2007SchemeInformation.a(color, Color.White, 40);
			array[230] = Color.FromArgb(32, 255, 255, 255);
			array[231] = Color.FromArgb(0, 0, 0, 0);
			array[232] = Office2007SchemeInformation.a(color, Color.White, 30);
			array[233] = Office2007SchemeInformation.a(color, Color.Black, 20);
			array[234] = Color.FromArgb(12, 240, 250, 255);
			array[235] = Color.FromArgb(16, 240, 250, 255);
			array[236] = Color.FromArgb(64, color);
			array[237] = Color.FromArgb(160, color2);
			array[238] = Color.FromArgb(96, color2);
			array[239] = Office2007SchemeInformation.a(color, Color.White, 10);
			array[240] = Office2007SchemeInformation.a(color, Color.White, 5);
			array[241] = Office2007SchemeInformation.a(color, Color.White, 8);
			array[242] = Color.FromArgb(20, 255, 255, 255);
			array[243] = Color.FromArgb(48, color);
			array[244] = Color.White;
			array[245] = Office2007SchemeInformation.a(A_0, Color.FromArgb(144, 144, 144), 80);
			array[246] = color7;
			array[247] = Office2007SchemeInformation.a(A_0, Color.FromArgb(128, 128, 128), 75);
			array[248] = Office2007SchemeInformation.a(A_0, Color.FromArgb(96, 96, 96), 80);
			array[257] = Color.Black;
			array[258] = Office2007SchemeInformation.a(A_0, Color.FromArgb(144, 144, 144), 75);
			array[259] = Office2007SchemeInformation.a(color, Color.White, 30);
			array[260] = Office2007SchemeInformation.a(color, Color.White, 5);
			array[261] = Office2007SchemeInformation.a(color, Color.White, 15);
			array[262] = Office2007SchemeInformation.a(color, Color.White, 15);
			array[263] = Office2007SchemeInformation.a(color, Color.White, 20);
			array[264] = Office2007SchemeInformation.a(color, Color.White, 10);
			array[265] = Office2007SchemeInformation.a(color, Color.White, 60);
			array[266] = Office2007SchemeInformation.a(color, Color.White, 50);
			array[267] = Office2007SchemeInformation.a(color, Color.White, 40);
			array[268] = Office2007SchemeInformation.a(color, Color.White, 25);
			array[269] = Office2007SchemeInformation.a(color, Color.White, 10);
			array[270] = Color.FromArgb(255, 255, 255);
			return array;
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00008FDC File Offset: 0x00007FDC
		private static Color[] c(Color A_0)
		{
			Color[] array = new Color[271];
			Color color = A_0;
			if ((double)A_0.GetBrightness() > 0.95)
			{
				A_0 = Office2007SchemeInformation.a(A_0, Color.Black, 10);
			}
			Color color2 = Office2007SchemeInformation.a(A_0, Color.Black, 10);
			Color color3 = Office2007SchemeInformation.a(A_0, Color.Black, 25);
			Color color4 = Office2007SchemeInformation.a(A_0, Color.Black, 35);
			Color color5 = Office2007SchemeInformation.a(A_0, Color.White, 25);
			Color color6 = Office2007SchemeInformation.a(A_0, Color.White, 40);
			Color color7 = Office2007SchemeInformation.a(A_0, Color.White, 50);
			Office2007SchemeInformation.a(array);
			array[13] = color2;
			array[219] = color3;
			array[12] = color5;
			array[192] = color7;
			array[14] = color2;
			array[11] = color5;
			array[17] = color2;
			array[18] = color6;
			array[19] = color3;
			array[16] = color2;
			array[20] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[21] = Office2007SchemeInformation.a(color, Color.White, 60);
			array[22] = Office2007SchemeInformation.a(color, Color.White, 30);
			array[23] = Office2007SchemeInformation.a(color, Color.White, 60);
			array[24] = color5;
			array[25] = color;
			array[32] = color2;
			array[33] = color4;
			array[26] = Office2007SchemeInformation.a(color, Color.White, 65);
			array[27] = Office2007SchemeInformation.a(color, Color.White, 85);
			array[28] = color7;
			array[29] = Color.White;
			array[30] = color6;
			array[31] = color2;
			array[34] = array[32];
			array[35] = array[33];
			array[167] = Color.FromArgb(254, 209, 94);
			array[161] = Color.FromArgb(166, 164, 164);
			array[15] = Color.FromArgb(253, 170, 0);
			array[36] = Office2007SchemeInformation.a(color, Color.Black, 10);
			array[37] = color3;
			array[39] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[40] = Office2007SchemeInformation.a(A_0, Color.White, 30);
			array[41] = Office2007SchemeInformation.a(A_0, Color.White, 10);
			array[42] = Office2007SchemeInformation.a(A_0, Color.White, 80);
			array[205] = color2;
			array[206] = color4;
			array[209] = Office2007SchemeInformation.a(A_0, Color.White, 80);
			array[210] = Office2007SchemeInformation.a(A_0, Color.White, 75);
			array[207] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[208] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[50] = Office2007SchemeInformation.a(A_0, Color.White, 80);
			array[51] = Office2007SchemeInformation.a(A_0, Color.White, 60);
			array[53] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[54] = Office2007SchemeInformation.a(A_0, Color.White, 55);
			array[55] = Office2007SchemeInformation.a(A_0, Color.White, 20);
			array[56] = Office2007SchemeInformation.a(A_0, Color.White, 60);
			array[52] = color3;
			array[57] = color6;
			array[58] = color7;
			array[59] = color3;
			array[175] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[176] = Office2007SchemeInformation.a(A_0, Color.White, 60);
			array[177] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[178] = Office2007SchemeInformation.a(A_0, Color.White, 45);
			array[179] = Office2007SchemeInformation.a(A_0, Color.White, 40);
			array[180] = Office2007SchemeInformation.a(A_0, Color.White, 30);
			array[181] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[62] = color3;
			array[63] = color5;
			array[64] = color6;
			array[65] = color5;
			array[182] = Office2007SchemeInformation.a(A_0, Color.White, 75);
			array[183] = Office2007SchemeInformation.a(A_0, Color.White, 55);
			array[184] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[185] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[43] = color;
			array[44] = color2;
			array[193] = Color.FromArgb(0, Color.White);
			array[193] = Color.FromArgb(32, Color.White);
			array[45] = color7;
			array[46] = color5;
			array[201] = color6;
			array[194] = color6;
			array[195] = color7;
			array[66] = Office2007SchemeInformation.a(A_0, Color.White, 40);
			array[67] = Office2007SchemeInformation.a(A_0, Color.White, 80);
			array[68] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[69] = Office2007SchemeInformation.a(A_0, Color.White, 80);
			array[60] = color;
			array[61] = color6;
			array[48] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[49] = Office2007SchemeInformation.a(A_0, Color.White, 55);
			array[47] = color2;
			array[138] = color3;
			array[139] = Office2007SchemeInformation.a(A_0, Color.FromArgb(183, 183, 183), 80);
			array[140] = color7;
			array[141] = color6;
			array[142] = color5;
			array[143] = color7;
			array[144] = Office2007SchemeInformation.a(A_0, Color.White, 95);
			array[145] = Office2007SchemeInformation.a(A_0, Color.White, 85);
			array[146] = Office2007SchemeInformation.a(A_0, Color.White, 75);
			array[147] = Office2007SchemeInformation.a(A_0, Color.White, 85);
			array[148] = color3;
			array[149] = color5;
			array[150] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[151] = Office2007SchemeInformation.a(A_0, Color.White, 75);
			array[152] = Office2007SchemeInformation.a(A_0, Color.White, 60);
			array[153] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[204] = Color.White;
			array[154] = color4;
			array[155] = color3;
			array[156] = color2;
			array[157] = Color.White;
			array[158] = Office2007SchemeInformation.a(A_0, Color.FromArgb(146, 146, 146), 80);
			array[159] = color;
			array[160] = color5;
			array[249] = color4;
			array[250] = color3;
			array[251] = color2;
			array[252] = Color.White;
			array[253] = color4;
			array[254] = color3;
			array[255] = color2;
			array[256] = Color.White;
			array[162] = color4;
			array[203] = color4;
			array[163] = color6;
			array[164] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[165] = Office2007SchemeInformation.a(A_0, Color.White, 75);
			array[166] = Office2007SchemeInformation.a(A_0, Color.White, 60);
			array[196] = Office2007SchemeInformation.a(A_0, Color.White, 75);
			array[197] = color7;
			array[198] = color7;
			array[199] = color6;
			array[200] = color7;
			array[118] = color2;
			array[119] = color2;
			array[120] = Color.White;
			array[121] = Color.White;
			array[122] = color5;
			array[123] = color;
			array[124] = color5;
			array[125] = Color.White;
			array[168] = color2;
			array[169] = color;
			array[170] = color7;
			array[171] = color;
			array[172] = Office2007SchemeInformation.a(A_0, Color.White, 30);
			array[173] = color6;
			array[174] = color2;
			array[186] = color6;
			array[187] = color3;
			array[188] = color4;
			array[189] = color;
			array[190] = Office2007SchemeInformation.a(A_0, Color.White, 95);
			array[191] = color3;
			array[7] = color6;
			array[8] = color;
			array[9] = color2;
			array[10] = color3;
			array[1] = Office2007SchemeInformation.a(A_0, Color.White, 95);
			array[0] = color3;
			array[2] = color7;
			array[3] = color;
			array[4] = color6;
			array[5] = color5;
			array[6] = color;
			array[116] = Color.FromArgb(242, 149, 54);
			array[117] = Color.FromArgb(255, 227, 149);
			array[211] = Office2007SchemeInformation.a(A_0, Color.Black, 0);
			array[212] = Office2007SchemeInformation.a(A_0, Color.Black, 5);
			array[213] = color4;
			array[214] = color3;
			array[215] = Office2007SchemeInformation.a(A_0, Color.White, 90);
			array[216] = Office2007SchemeInformation.a(A_0, Color.White, 75);
			array[217] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[218] = Office2007SchemeInformation.a(A_0, Color.White, 90);
			array[220] = Office2007SchemeInformation.a(A_0, Color.White, 85);
			array[221] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[222] = Color.FromArgb(12, 255, 255, 255);
			array[223] = Color.FromArgb(16, 255, 255, 255);
			array[224] = Color.FromArgb(32, 255, 255, 255);
			array[225] = Color.FromArgb(160, Color.White);
			array[226] = Color.FromArgb(96, Color.White);
			array[227] = Office2007SchemeInformation.a(A_0, Color.White, 40);
			array[228] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[229] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[230] = Color.FromArgb(32, 255, 255, 255);
			array[231] = Color.FromArgb(0, 0, 0, 0);
			array[232] = color2;
			array[233] = color3;
			array[234] = Color.FromArgb(12, 240, 250, 255);
			array[235] = Color.FromArgb(16, 240, 250, 255);
			array[236] = Color.FromArgb(32, 255, 255, 255);
			array[237] = Color.FromArgb(160, Color.White);
			array[238] = Color.FromArgb(96, Color.White);
			array[239] = color2;
			array[240] = color2;
			array[241] = color;
			array[242] = Color.FromArgb(20, 255, 255, 255);
			array[243] = Color.FromArgb(0, 0, 0, 0);
			array[244] = Office2007SchemeInformation.a(A_0, Color.FromArgb(128, 128, 128), 75);
			array[245] = Office2007SchemeInformation.a(A_0, Color.FromArgb(144, 144, 144), 80);
			array[246] = color4;
			array[247] = Office2007SchemeInformation.a(A_0, Color.FromArgb(128, 128, 128), 75);
			array[248] = Office2007SchemeInformation.a(A_0, Color.FromArgb(96, 96, 96), 80);
			array[257] = Color.Black;
			array[258] = Office2007SchemeInformation.a(A_0, Color.FromArgb(144, 144, 144), 75);
			array[259] = Office2007SchemeInformation.a(A_0, Color.Black, 20);
			array[260] = Office2007SchemeInformation.a(A_0, Color.Black, 20);
			array[261] = Office2007SchemeInformation.a(A_0, Color.White, 60);
			array[262] = Office2007SchemeInformation.a(A_0, Color.White, 40);
			array[263] = Office2007SchemeInformation.a(A_0, Color.White, 30);
			array[264] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[265] = Office2007SchemeInformation.a(A_0, Color.White, 60);
			array[266] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[267] = Office2007SchemeInformation.a(A_0, Color.White, 25);
			array[268] = Office2007SchemeInformation.a(A_0, Color.White, 0);
			array[269] = Office2007SchemeInformation.a(A_0, Color.Black, 30);
			array[270] = Color.FromArgb(255, 255, 255);
			return array;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000A3A0 File Offset: 0x000093A0
		private static Color[] d(Color A_0)
		{
			Color[] array = new Color[271];
			Color color = Office2007SchemeInformation.a(A_0, Color.White, 25);
			Color color2 = Office2007SchemeInformation.a(A_0, Color.Black, 25);
			Color color3 = Office2007SchemeInformation.a(A_0, Color.Black, 50);
			Color color4 = Office2007SchemeInformation.a(A_0, Color.White, 50);
			Color color5 = Office2007SchemeInformation.a(A_0, Color.White, 75);
			Color color6 = Office2007SchemeInformation.a(A_0, Color.White, 90);
			Office2007SchemeInformation.a(array);
			array[13] = A_0;
			array[219] = color2;
			array[12] = color4;
			array[192] = color6;
			array[14] = A_0;
			array[11] = color4;
			array[17] = A_0;
			array[18] = color5;
			array[19] = color2;
			array[16] = A_0;
			array[20] = Office2007SchemeInformation.a(color, Color.White, 70);
			array[21] = Office2007SchemeInformation.a(color, Color.White, 80);
			array[22] = Office2007SchemeInformation.a(color, Color.White, 60);
			array[23] = Office2007SchemeInformation.a(color, Color.White, 90);
			array[24] = color5;
			array[25] = color;
			array[32] = A_0;
			array[33] = color3;
			array[26] = Office2007SchemeInformation.a(color, Color.White, 80);
			array[27] = Office2007SchemeInformation.a(color, Color.White, 90);
			array[28] = Office2007SchemeInformation.a(color, Color.White, 70);
			array[29] = Color.White;
			array[30] = color5;
			array[31] = Office2007SchemeInformation.a(color, Color.Black, 10);
			array[34] = array[32];
			array[35] = array[33];
			array[167] = Color.FromArgb(254, 209, 94);
			array[161] = Color.FromArgb(166, 164, 164);
			array[15] = Color.FromArgb(253, 170, 0);
			array[36] = Office2007SchemeInformation.a(color, Color.Black, 10);
			array[37] = color2;
			array[39] = array[20];
			array[40] = Office2007SchemeInformation.a(color, Color.White, 60);
			array[41] = Office2007SchemeInformation.a(color, Color.White, 45);
			array[42] = Office2007SchemeInformation.a(color, Color.White, 60);
			array[205] = A_0;
			array[206] = color3;
			array[209] = color6;
			array[210] = Office2007SchemeInformation.a(color6, Color.Black, 5);
			array[207] = Office2007SchemeInformation.a(color6, Color.Black, 10);
			array[208] = color5;
			array[50] = Office2007SchemeInformation.a(A_0, Color.White, 90);
			array[51] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[53] = color6;
			array[54] = color6;
			array[55] = color5;
			array[56] = color6;
			array[52] = color2;
			array[57] = color5;
			array[58] = color6;
			array[59] = color2;
			array[175] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[176] = Office2007SchemeInformation.a(A_0, Color.White, 80);
			array[177] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[178] = Office2007SchemeInformation.a(A_0, Color.White, 65);
			array[179] = Office2007SchemeInformation.a(A_0, Color.White, 60);
			array[180] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[181] = Office2007SchemeInformation.a(A_0, Color.White, 85);
			array[62] = color2;
			array[63] = color4;
			array[64] = color5;
			array[65] = color4;
			array[182] = Office2007SchemeInformation.a(A_0, Color.White, 85);
			array[183] = Office2007SchemeInformation.a(A_0, Color.White, 75);
			array[184] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[185] = Office2007SchemeInformation.a(A_0, Color.White, 75);
			array[43] = color;
			array[44] = A_0;
			array[193] = Color.FromArgb(0, Color.White);
			array[193] = Color.FromArgb(32, Color.White);
			array[45] = color6;
			array[46] = color4;
			array[201] = color5;
			array[194] = color5;
			array[195] = color6;
			array[66] = Office2007SchemeInformation.a(A_0, Color.White, 40);
			array[67] = Office2007SchemeInformation.a(A_0, Color.White, 80);
			array[68] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[69] = Office2007SchemeInformation.a(A_0, Color.White, 80);
			array[60] = color;
			array[61] = color5;
			array[48] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[49] = Office2007SchemeInformation.a(A_0, Color.White, 55);
			array[47] = A_0;
			array[138] = color2;
			array[139] = Office2007SchemeInformation.a(A_0, Color.FromArgb(183, 183, 183), 80);
			array[140] = color6;
			array[141] = color5;
			array[142] = color4;
			array[143] = color6;
			array[144] = Office2007SchemeInformation.a(A_0, Color.White, 95);
			array[145] = Office2007SchemeInformation.a(A_0, Color.White, 85);
			array[146] = Office2007SchemeInformation.a(A_0, Color.White, 75);
			array[147] = Office2007SchemeInformation.a(A_0, Color.White, 85);
			array[148] = color2;
			array[149] = color4;
			array[150] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[151] = Office2007SchemeInformation.a(A_0, Color.White, 75);
			array[152] = Office2007SchemeInformation.a(A_0, Color.White, 60);
			array[153] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[204] = Color.White;
			array[154] = color3;
			array[155] = color2;
			array[156] = A_0;
			array[157] = Color.White;
			array[158] = Office2007SchemeInformation.a(A_0, Color.FromArgb(146, 146, 146), 80);
			array[159] = color;
			array[160] = color4;
			array[249] = color3;
			array[250] = color2;
			array[251] = A_0;
			array[252] = Color.White;
			array[253] = color3;
			array[254] = color2;
			array[255] = A_0;
			array[256] = Color.White;
			array[162] = color3;
			array[203] = color3;
			array[163] = color5;
			array[164] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[165] = Office2007SchemeInformation.a(A_0, Color.White, 75);
			array[166] = Office2007SchemeInformation.a(A_0, Color.White, 60);
			array[196] = Office2007SchemeInformation.a(A_0, Color.White, 75);
			array[197] = color6;
			array[198] = color6;
			array[199] = color5;
			array[200] = color6;
			array[118] = A_0;
			array[119] = A_0;
			array[120] = Color.White;
			array[121] = Color.White;
			array[122] = color4;
			array[123] = color;
			array[124] = color4;
			array[125] = Color.White;
			array[168] = A_0;
			array[169] = color;
			array[170] = color6;
			array[171] = color;
			array[172] = Office2007SchemeInformation.a(A_0, Color.White, 30);
			array[173] = color5;
			array[174] = A_0;
			array[186] = color5;
			array[187] = color2;
			array[188] = color3;
			array[189] = color;
			array[190] = Office2007SchemeInformation.a(A_0, Color.White, 95);
			array[191] = color2;
			array[7] = color5;
			array[8] = color;
			array[9] = A_0;
			array[10] = color2;
			array[1] = Office2007SchemeInformation.a(A_0, Color.White, 95);
			array[0] = color2;
			array[2] = color6;
			array[3] = color;
			array[4] = color5;
			array[5] = color4;
			array[6] = color;
			array[116] = Color.FromArgb(242, 149, 54);
			array[117] = Color.FromArgb(255, 227, 149);
			array[211] = Office2007SchemeInformation.a(A_0, Color.Black, 0);
			array[212] = Office2007SchemeInformation.a(A_0, Color.Black, 5);
			array[213] = color3;
			array[214] = color2;
			array[215] = Office2007SchemeInformation.a(A_0, Color.White, 90);
			array[216] = Office2007SchemeInformation.a(A_0, Color.White, 75);
			array[217] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[218] = Office2007SchemeInformation.a(A_0, Color.White, 90);
			array[220] = Office2007SchemeInformation.a(A_0, Color.White, 85);
			array[221] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[222] = Color.FromArgb(12, 255, 255, 255);
			array[223] = Color.FromArgb(16, 255, 255, 255);
			array[224] = Color.FromArgb(32, 255, 255, 255);
			array[225] = Color.FromArgb(160, Color.White);
			array[226] = Color.FromArgb(96, Color.White);
			array[227] = Office2007SchemeInformation.a(A_0, Color.White, 40);
			array[228] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[229] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[230] = Color.FromArgb(32, 255, 255, 255);
			array[231] = Color.FromArgb(0, 0, 0, 0);
			array[232] = A_0;
			array[233] = color2;
			array[234] = Color.FromArgb(12, 240, 250, 255);
			array[235] = Color.FromArgb(16, 240, 250, 255);
			array[236] = Color.FromArgb(32, 255, 255, 255);
			array[237] = Color.FromArgb(160, Color.White);
			array[238] = Color.FromArgb(96, Color.White);
			array[239] = A_0;
			array[240] = A_0;
			array[241] = color;
			array[242] = Color.FromArgb(20, 255, 255, 255);
			array[243] = Color.FromArgb(0, 0, 0, 0);
			array[244] = Office2007SchemeInformation.a(A_0, Color.FromArgb(128, 128, 128), 75);
			array[245] = Office2007SchemeInformation.a(A_0, Color.FromArgb(144, 144, 144), 80);
			array[246] = A_0;
			array[247] = Office2007SchemeInformation.a(A_0, Color.FromArgb(128, 128, 128), 75);
			array[248] = Office2007SchemeInformation.a(A_0, Color.FromArgb(96, 96, 96), 80);
			array[257] = Color.Black;
			array[258] = Office2007SchemeInformation.a(A_0, Color.FromArgb(144, 144, 144), 75);
			array[176] = Office2007SchemeInformation.a(A_0, Color.White, 80);
			array[177] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[178] = Office2007SchemeInformation.a(A_0, Color.White, 65);
			array[179] = Office2007SchemeInformation.a(A_0, Color.White, 60);
			array[180] = Office2007SchemeInformation.a(A_0, Color.White, 50);
			array[181] = Office2007SchemeInformation.a(A_0, Color.White, 85);
			array[259] = Office2007SchemeInformation.a(A_0, Color.White, 10);
			array[260] = Office2007SchemeInformation.a(A_0, Color.White, 10);
			array[261] = Office2007SchemeInformation.a(A_0, Color.White, 80);
			array[262] = Office2007SchemeInformation.a(A_0, Color.White, 70);
			array[263] = Office2007SchemeInformation.a(A_0, Color.White, 65);
			array[264] = Office2007SchemeInformation.a(A_0, Color.White, 85);
			array[265] = Office2007SchemeInformation.a(A_0, Color.White, 80);
			array[266] = Office2007SchemeInformation.a(A_0, Color.White, 60);
			array[267] = Office2007SchemeInformation.a(A_0, Color.White, 40);
			array[268] = Office2007SchemeInformation.a(A_0, Color.White, 15);
			array[269] = Office2007SchemeInformation.a(A_0, Color.Black, 10);
			array[270] = Color.FromArgb(255, 255, 255);
			return array;
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000B7C4 File Offset: 0x0000A7C4
		private static Color a(Color A_0, Color A_1, int A_2)
		{
			if (A_2 > 100)
			{
				A_2 = 100;
			}
			int num = (int)A_0.R * (100 - A_2) / 100 + (int)A_1.R * A_2 / 100;
			int num2 = (int)A_0.G * (100 - A_2) / 100 + (int)A_1.G * A_2 / 100;
			int num3 = (int)A_0.B * (100 - A_2) / 100 + (int)A_1.B * A_2 / 100;
			if (num > 255)
			{
				num = 255;
			}
			if (num2 > 255)
			{
				num2 = 255;
			}
			if (num3 > 255)
			{
				num3 = 255;
			}
			return Color.FromArgb(num, num2, num3);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000B864 File Offset: 0x0000A864
		private static Color[] b()
		{
			Color[] array = new Color[271];
			Office2007SchemeInformation.a(array);
			array[167] = Color.FromArgb(254, 209, 94);
			array[161] = Color.FromArgb(166, 164, 164);
			array[15] = Color.FromArgb(253, 170, 0);
			array[219] = Color.FromArgb(150, 166, 191);
			array[13] = Color.FromArgb(190, 190, 190);
			array[192] = Color.FromArgb(176, 250, 255);
			array[12] = Color.FromArgb(208, 212, 221);
			array[14] = Color.FromArgb(194, 194, 194);
			array[11] = Color.FromArgb(222, 221, 222);
			array[17] = Color.FromArgb(111, 112, 116);
			array[18] = Color.FromArgb(198, 250, 255);
			array[19] = Color.FromArgb(169, 171, 179);
			array[16] = Color.FromArgb(190, 190, 190);
			array[20] = Color.FromArgb(243, 245, 249);
			array[21] = Color.FromArgb(225, 230, 238);
			array[22] = Color.FromArgb(213, 219, 231);
			array[23] = Color.FromArgb(249, 249, 249);
			array[24] = Color.FromArgb(223, 227, 239);
			array[25] = Color.FromArgb(195, 199, 209);
			array[32] = Color.FromArgb(190, 191, 193);
			array[33] = Color.FromArgb(133, 133, 133);
			array[26] = Color.FromArgb(250, 251, 252);
			array[27] = Color.FromArgb(243, 244, 247);
			array[28] = Color.FromArgb(238, 240, 245);
			array[29] = Color.FromArgb(247, 249, 249);
			array[30] = Color.FromArgb(223, 227, 239);
			array[31] = Color.FromArgb(179, 185, 199);
			array[34] = Color.FromArgb(190, 191, 193);
			array[35] = Color.FromArgb(133, 133, 133);
			array[36] = Color.FromArgb(183, 183, 183);
			array[37] = Color.FromArgb(145, 145, 145);
			array[39] = Color.FromArgb(246, 249, 249);
			array[40] = Color.FromArgb(206, 212, 220);
			array[41] = Color.FromArgb(196, 203, 214);
			array[42] = Color.FromArgb(224, 227, 226);
			array[205] = Color.FromArgb(188, 193, 213);
			array[206] = Color.FromArgb(142, 178, 179);
			array[209] = Color.FromArgb(245, 248, 248);
			array[210] = Color.FromArgb(242, 244, 247);
			array[207] = Color.FromArgb(238, 241, 245);
			array[208] = Color.FromArgb(234, 235, 235);
			array[50] = Color.FromArgb(247, 249, 250);
			array[51] = Color.FromArgb(225, 230, 239);
			array[53] = Color.FromArgb(241, 241, 243);
			array[54] = Color.FromArgb(240, 242, 242);
			array[55] = Color.FromArgb(231, 234, 238);
			array[56] = Color.FromArgb(246, 247, 248);
			array[52] = Color.FromArgb(170, 175, 180);
			array[57] = Color.FromArgb(232, 234, 236);
			array[58] = Color.FromArgb(240, 241, 242);
			array[59] = Color.FromArgb(169, 177, 184);
			array[175] = Color.FromArgb(233, 238, 247);
			array[176] = Color.FromArgb(231, 232, 235);
			array[177] = Color.FromArgb(218, 220, 223);
			array[178] = Color.FromArgb(212, 214, 218);
			array[179] = Color.FromArgb(202, 205, 209);
			array[180] = Color.FromArgb(186, 193, 202);
			array[181] = Color.FromArgb(233, 238, 247);
			array[62] = Color.FromArgb(114, 120, 128);
			array[63] = Color.FromArgb(222, 221, 222);
			array[64] = Color.FromArgb(187, 186, 186);
			array[65] = Color.FromArgb(222, 221, 222);
			array[182] = Color.FromArgb(243, 244, 245);
			array[183] = Color.FromArgb(229, 230, 232);
			array[184] = Color.FromArgb(221, 224, 229);
			array[185] = Color.FromArgb(244, 247, 251);
			array[43] = Color.FromArgb(194, 195, 197);
			array[44] = Color.FromArgb(174, 174, 176);
			array[193] = Color.FromArgb(0, Color.White);
			array[193] = Color.FromArgb(32, Color.White);
			array[45] = Color.FromArgb(215, 217, 219);
			array[46] = Color.FromArgb(128, 223, 225, 229);
			array[201] = Color.FromArgb(218, 220, 224);
			array[194] = Color.FromArgb(231, 231, 232);
			array[195] = Color.FromArgb(238, 239, 241);
			array[66] = Color.FromArgb(180, 185, 192);
			array[67] = Color.FromArgb(240, 240, 240);
			array[68] = Color.FromArgb(224, 224, 224);
			array[69] = Color.FromArgb(230, 229, 229);
			array[60] = Color.FromArgb(172, 175, 183);
			array[61] = Color.FromArgb(208, 212, 221);
			array[48] = Color.FromArgb(217, 222, 230);
			array[49] = Color.FromArgb(214, 219, 227);
			array[47] = Color.FromArgb(194, 201, 212);
			array[138] = Color.FromArgb(124, 124, 124);
			array[139] = Color.FromArgb(183, 183, 183);
			array[140] = Color.FromArgb(219, 223, 228);
			array[141] = Color.FromArgb(216, 221, 226);
			array[142] = Color.FromArgb(180, 185, 194);
			array[143] = Color.FromArgb(205, 210, 216);
			array[144] = Color.FromArgb(240, 243, 246);
			array[145] = Color.FromArgb(234, 237, 241);
			array[146] = Color.FromArgb(224, 228, 232);
			array[147] = Color.FromArgb(232, 235, 239);
			array[148] = Color.FromArgb(169, 174, 180);
			array[149] = Color.FromArgb(207, 212, 217);
			array[150] = Color.FromArgb(222, 226, 229);
			array[151] = Color.FromArgb(224, 228, 231);
			array[152] = Color.FromArgb(216, 220, 225);
			array[153] = Color.FromArgb(210, 215, 220);
			array[204] = Color.FromArgb(250, 250, 250);
			array[154] = Color.FromArgb(69, 69, 69);
			array[155] = Color.FromArgb(108, 121, 137);
			array[156] = Color.FromArgb(137, 155, 177);
			array[157] = Color.FromArgb(255, 255, 255);
			array[158] = Color.FromArgb(137, 137, 137);
			array[159] = Color.FromArgb(176, 185, 195);
			array[160] = Color.FromArgb(185, 190, 197);
			array[249] = Color.FromArgb(69, 69, 69);
			array[250] = Color.FromArgb(108, 121, 137);
			array[251] = Color.FromArgb(137, 155, 177);
			array[252] = Color.FromArgb(255, 255, 255);
			array[253] = Color.FromArgb(69, 69, 69);
			array[254] = Color.FromArgb(108, 121, 137);
			array[255] = Color.FromArgb(137, 155, 177);
			array[256] = Color.FromArgb(255, 255, 255);
			array[162] = Color.FromArgb(73, 83, 92);
			array[203] = Color.FromArgb(73, 83, 92);
			array[163] = Color.FromArgb(241, 242, 245);
			array[164] = Color.FromArgb(203, 208, 215);
			array[165] = Color.FromArgb(204, 209, 216);
			array[166] = Color.FromArgb(194, 200, 208);
			array[118] = Color.FromArgb(120, 120, 120);
			array[119] = Color.FromArgb(120, 120, 120);
			array[120] = Color.White;
			array[121] = Color.FromArgb(255, 255, 255);
			array[122] = Color.FromArgb(176, 176, 176);
			array[123] = Color.FromArgb(140, 140, 140);
			array[124] = Color.FromArgb(178, 178, 178);
			array[125] = Color.White;
			array[168] = Color.FromArgb(125, 125, 125);
			array[169] = Color.FromArgb(186, 186, 186);
			array[170] = Color.FromArgb(239, 234, 235);
			array[171] = Color.FromArgb(188, 192, 202);
			array[172] = Color.FromArgb(176, 183, 193);
			array[173] = Color.FromArgb(232, 234, 234);
			array[174] = Color.FromArgb(152, 152, 153);
			array[186] = Color.FromArgb(228, 228, 240);
			array[187] = Color.FromArgb(145, 153, 164);
			array[188] = Color.FromArgb(118, 118, 118);
			array[189] = Color.FromArgb(175, 176, 179);
			array[190] = Color.FromArgb(250, 250, 250);
			array[191] = Color.FromArgb(141, 148, 157);
			array[7] = Color.FromArgb(204, 204, 204);
			array[8] = Color.FromArgb(183, 183, 183);
			array[9] = Color.FromArgb(149, 149, 149);
			array[10] = Color.FromArgb(124, 124, 124);
			array[1] = Color.FromArgb(250, 250, 250);
			array[0] = Color.FromArgb(134, 134, 134);
			array[2] = Color.FromArgb(239, 239, 239);
			array[3] = Color.FromArgb(197, 197, 197);
			array[4] = Color.FromArgb(235, 235, 235);
			array[5] = Color.FromArgb(212, 216, 231);
			array[6] = Color.FromArgb(198, 198, 198);
			array[116] = Color.FromArgb(242, 149, 54);
			array[117] = Color.FromArgb(255, 227, 149);
			array[196] = Color.FromArgb(207, 221, 226);
			array[197] = Color.FromArgb(235, 240, 245);
			array[198] = Color.FromArgb(236, 240, 245);
			array[199] = Color.FromArgb(203, 210, 219);
			array[200] = Color.FromArgb(240, 244, 249);
			array[211] = Color.FromArgb(126, 136, 148);
			array[212] = Color.FromArgb(118, 123, 130);
			array[213] = Color.FromArgb(57, 62, 69);
			array[214] = Color.FromArgb(95, 103, 115);
			array[215] = Color.FromArgb(220, 223, 227);
			array[216] = Color.FromArgb(200, 205, 211);
			array[217] = Color.FromArgb(188, 194, 200);
			array[218] = Color.FromArgb(229, 232, 236);
			array[220] = Color.FromArgb(237, 241, 245);
			array[221] = Color.FromArgb(216, 227, 240);
			array[222] = Color.FromArgb(12, 255, 255, 255);
			array[223] = Color.FromArgb(16, 255, 255, 255);
			array[224] = Color.FromArgb(32, 255, 255, 255);
			array[225] = Color.FromArgb(160, Color.White);
			array[226] = Color.FromArgb(96, Color.White);
			array[227] = Color.FromArgb(200, 205, 212);
			array[228] = Color.FromArgb(179, 189, 204);
			array[229] = Color.FromArgb(215, 221, 229);
			array[230] = Color.FromArgb(32, 255, 255, 255);
			array[231] = Color.FromArgb(0, 0, 0, 0);
			array[232] = Color.FromArgb(153, 158, 164);
			array[233] = Color.FromArgb(115, 121, 130);
			array[234] = Color.FromArgb(12, 240, 250, 255);
			array[235] = Color.FromArgb(16, 240, 250, 255);
			array[236] = Color.FromArgb(32, 255, 255, 255);
			array[237] = Color.FromArgb(160, Color.White);
			array[238] = Color.FromArgb(96, Color.White);
			array[239] = Color.FromArgb(151, 156, 160);
			array[240] = Color.FromArgb(149, 154, 160);
			array[241] = Color.FromArgb(173, 178, 184);
			array[242] = Color.FromArgb(20, 255, 255, 255);
			array[243] = Color.FromArgb(0, 0, 0, 0);
			array[244] = Color.FromArgb(105, 112, 120);
			array[245] = Color.FromArgb(160, 160, 160);
			array[246] = Color.FromArgb(61, 106, 170);
			array[247] = Color.FromArgb(61, 106, 170);
			array[248] = Color.FromArgb(113, 111, 122);
			array[257] = Color.FromArgb(156, 144, 177);
			array[258] = Color.FromArgb(141, 141, 141);
			array[259] = Color.FromArgb(101, 104, 112);
			array[260] = Color.FromArgb(172, 175, 183);
			array[261] = Color.FromArgb(231, 232, 235);
			array[262] = Color.FromArgb(181, 187, 199);
			array[263] = Color.FromArgb(169, 175, 182);
			array[264] = Color.FromArgb(201, 203, 208);
			array[265] = Color.FromArgb(231, 232, 235);
			array[266] = Color.FromArgb(182, 187, 199);
			array[267] = Color.FromArgb(165, 171, 175);
			array[268] = Color.FromArgb(175, 181, 187);
			array[269] = Color.FromArgb(112, 118, 126);
			array[270] = Color.FromArgb(205, 208, 217);
			return array;
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0000D434 File Offset: 0x0000C434
		private static Color[] c()
		{
			Color[] array = new Color[271];
			Office2007SchemeInformation.a(array);
			array[167] = Color.FromArgb(254, 209, 94);
			array[161] = Color.FromArgb(166, 164, 164);
			array[15] = Color.FromArgb(253, 170, 0);
			array[219] = Color.FromArgb(153, 167, 187);
			array[12] = Color.FromArgb(191, 219, 255);
			array[13] = Color.FromArgb(141, 178, 227);
			array[192] = Color.FromArgb(181, 249, 255);
			array[14] = Color.FromArgb(194, 194, 194);
			array[11] = Color.FromArgb(182, 206, 238);
			array[17] = Color.FromArgb(101, 147, 207);
			array[18] = Color.FromArgb(192, 249, 255);
			array[19] = Color.FromArgb(135, 161, 194);
			array[16] = Color.FromArgb(140, 178, 228);
			array[20] = Color.FromArgb(223, 236, 247);
			array[21] = Color.FromArgb(209, 223, 240);
			array[22] = Color.FromArgb(199, 216, 237);
			array[23] = Color.FromArgb(231, 242, 255);
			array[24] = Color.FromArgb(194, 216, 241);
			array[25] = Color.FromArgb(192, 216, 239);
			array[32] = Color.FromArgb(197, 210, 223);
			array[33] = Color.FromArgb(158, 191, 219);
			array[26] = Color.FromArgb(228, 239, 253);
			array[27] = Color.FromArgb(232, 240, 252);
			array[28] = Color.FromArgb(220, 234, 251);
			array[29] = Color.FromArgb(220, 232, 248);
			array[30] = Color.FromArgb(200, 224, 255);
			array[31] = Color.FromArgb(211, 234, 255);
			array[34] = Color.FromArgb(173, 199, 222);
			array[35] = Color.FromArgb(126, 173, 211);
			array[36] = Color.FromArgb(165, 191, 213);
			array[37] = Color.FromArgb(148, 185, 213);
			array[205] = Color.FromArgb(189, 207, 226);
			array[206] = Color.FromArgb(177, 230, 235);
			array[209] = Color.FromArgb(242, 246, 251);
			array[210] = Color.FromArgb(227, 235, 245);
			array[207] = Color.FromArgb(215, 227, 241);
			array[208] = Color.FromArgb(214, 237, 253);
			array[39] = Color.FromArgb(221, 233, 249);
			array[40] = Color.FromArgb(199, 218, 243);
			array[41] = Color.FromArgb(186, 209, 240);
			array[42] = Color.FromArgb(214, 238, 254);
			array[38] = Color.FromArgb(170, 195, 217);
			array[50] = Color.FromArgb(248, 241, 255);
			array[51] = Color.FromArgb(219, 230, 245);
			array[53] = Color.FromArgb(200, 219, 238);
			array[54] = Color.FromArgb(201, 221, 246);
			array[55] = Color.FromArgb(192, 212, 237);
			array[56] = Color.FromArgb(208, 225, 247);
			array[52] = Color.FromArgb(150, 180, 218);
			array[57] = Color.FromArgb(212, 230, 248);
			array[58] = Color.FromArgb(236, 243, 251);
			array[59] = Color.FromArgb(185, 208, 237);
			array[62] = Color.FromArgb(59, 90, 130);
			array[63] = Color.FromArgb(177, 198, 225);
			array[64] = Color.FromArgb(194, 217, 247);
			array[65] = Color.FromArgb(176, 203, 239);
			array[175] = Color.FromArgb(219, 244, 254);
			array[176] = Color.FromArgb(227, 235, 246);
			array[177] = Color.FromArgb(218, 233, 253);
			array[178] = Color.FromArgb(213, 229, 250);
			array[179] = Color.FromArgb(217, 231, 249);
			array[180] = Color.FromArgb(202, 222, 247);
			array[181] = Color.FromArgb(238, 239, 253);
			array[182] = Color.FromArgb(227, 231, 236);
			array[183] = Color.FromArgb(222, 229, 237);
			array[184] = Color.FromArgb(216, 225, 236);
			array[185] = Color.FromArgb(227, 231, 236);
			array[66] = Color.FromArgb(192, 198, 206);
			array[67] = Color.FromArgb(204, 214, 226);
			array[68] = Color.FromArgb(212, 222, 236);
			array[69] = Color.FromArgb(204, 216, 232);
			array[60] = Color.FromArgb(176, 207, 247);
			array[61] = Color.FromArgb(224, 230, 236);
			array[43] = Color.FromArgb(186, 204, 226);
			array[44] = Color.FromArgb(154, 179, 213);
			array[193] = Color.FromArgb(128, Color.White);
			array[45] = Color.FromArgb(222, 231, 244);
			array[46] = Color.FromArgb(195, 213, 236);
			array[201] = Color.FromArgb(201, 217, 238);
			array[194] = Color.FromArgb(224, 230, 239);
			array[195] = Color.FromArgb(198, 210, 226);
			array[48] = Color.FromArgb(178, 205, 237);
			array[49] = Color.FromArgb(170, 197, 234);
			array[47] = Color.FromArgb(126, 161, 205);
			array[138] = Color.FromArgb(103, 140, 189);
			array[139] = Color.FromArgb(183, 183, 183);
			array[140] = Color.FromArgb(222, 235, 254);
			array[141] = Color.FromArgb(219, 234, 254);
			array[142] = Color.FromArgb(193, 213, 241);
			array[143] = Color.FromArgb(207, 224, 247);
			array[144] = Color.FromArgb(240, 243, 246);
			array[145] = Color.FromArgb(236, 239, 246);
			array[146] = Color.FromArgb(223, 228, 231);
			array[147] = Color.FromArgb(231, 233, 238);
			array[148] = Color.FromArgb(155, 175, 202);
			array[149] = Color.FromArgb(191, 211, 235);
			array[150] = Color.FromArgb(215, 229, 247);
			array[151] = Color.FromArgb(212, 225, 243);
			array[152] = Color.FromArgb(198, 216, 238);
			array[153] = Color.FromArgb(183, 202, 230);
			array[204] = Color.FromArgb(255, 255, 255);
			array[154] = Color.FromArgb(101, 101, 101);
			array[155] = Color.FromArgb(121, 140, 166);
			array[156] = Color.FromArgb(139, 168, 205);
			array[157] = Color.FromArgb(248, 249, 250);
			array[158] = Color.FromArgb(155, 155, 155);
			array[159] = Color.FromArgb(179, 192, 209);
			array[160] = Color.FromArgb(188, 197, 208);
			array[249] = Color.FromArgb(101, 101, 101);
			array[250] = Color.FromArgb(121, 140, 166);
			array[251] = Color.FromArgb(139, 168, 205);
			array[252] = Color.FromArgb(248, 249, 250);
			array[253] = Color.FromArgb(101, 101, 101);
			array[254] = Color.FromArgb(121, 140, 166);
			array[255] = Color.FromArgb(139, 168, 205);
			array[256] = Color.FromArgb(248, 249, 250);
			array[162] = Color.FromArgb(31, 73, 125);
			array[203] = Color.FromArgb(31, 73, 125);
			array[163] = Color.FromArgb(233, 234, 238);
			array[164] = Color.FromArgb(187, 210, 239);
			array[165] = Color.FromArgb(190, 212, 240);
			array[166] = Color.FromArgb(176, 201, 234);
			array[118] = Color.FromArgb(100, 113, 136);
			array[119] = Color.FromArgb(100, 113, 136);
			array[120] = Color.White;
			array[121] = Color.FromArgb(255, 255, 255);
			array[122] = Color.FromArgb(160, 178, 200);
			array[123] = Color.FromArgb(130, 154, 185);
			array[124] = Color.FromArgb(178, 181, 200);
			array[125] = Color.White;
			array[168] = Color.FromArgb(135, 156, 175);
			array[169] = Color.FromArgb(135, 169, 195);
			array[170] = Color.FromArgb(183, 200, 224);
			array[171] = Color.FromArgb(136, 167, 208);
			array[172] = Color.FromArgb(118, 153, 200);
			array[173] = Color.FromArgb(178, 212, 254);
			array[174] = Color.FromArgb(128, 128, 128);
			array[186] = Color.FromArgb(201, 217, 239);
			array[187] = Color.FromArgb(158, 187, 221);
			array[188] = Color.FromArgb(118, 118, 118);
			array[189] = Color.FromArgb(116, 153, 203);
			array[190] = Color.FromArgb(192, 249, 255);
			array[191] = Color.FromArgb(119, 147, 185);
			array[7] = Color.FromArgb(192, 198, 214);
			array[8] = Color.FromArgb(166, 178, 203);
			array[9] = Color.FromArgb(128, 148, 186);
			array[10] = Color.FromArgb(85, 116, 167);
			array[1] = Color.FromArgb(250, 250, 250);
			array[0] = Color.FromArgb(134, 134, 134);
			array[2] = Color.FromArgb(233, 238, 238);
			array[3] = Color.FromArgb(197, 197, 197);
			array[4] = Color.FromArgb(221, 231, 238);
			array[5] = Color.FromArgb(221, 231, 238);
			array[6] = Color.FromArgb(225, 234, 240);
			array[116] = Color.FromArgb(242, 149, 54);
			array[117] = Color.FromArgb(255, 227, 149);
			array[196] = Color.FromArgb(207, 224, 245);
			array[197] = Color.FromArgb(232, 241, 252);
			array[198] = Color.FromArgb(233, 241, 252);
			array[199] = Color.FromArgb(210, 225, 244);
			array[200] = Color.FromArgb(235, 243, 253);
			array[211] = Color.FromArgb(141, 178, 227);
			array[212] = Color.FromArgb(140, 161, 189);
			array[213] = Color.FromArgb(15, 49, 104);
			array[214] = Color.FromArgb(26, 82, 173);
			array[215] = Color.FromArgb(223, 235, 246);
			array[216] = Color.FromArgb(209, 223, 240);
			array[217] = Color.FromArgb(199, 216, 237);
			array[218] = Color.FromArgb(232, 242, 255);
			array[220] = Color.FromArgb(234, 242, 255);
			array[221] = Color.FromArgb(210, 228, 254);
			array[222] = Color.FromArgb(12, 255, 255, 255);
			array[223] = Color.FromArgb(16, 255, 255, 255);
			array[224] = Color.FromArgb(32, 255, 255, 255);
			array[225] = Color.FromArgb(160, Color.White);
			array[226] = Color.FromArgb(96, Color.White);
			array[227] = Color.FromArgb(192, 212, 237);
			array[228] = Color.FromArgb(160, 194, 242);
			array[229] = Color.FromArgb(202, 223, 239);
			array[230] = Color.FromArgb(32, 255, 255, 255);
			array[231] = Color.FromArgb(0, 0, 0, 0);
			array[232] = Color.FromArgb(148, 184, 227);
			array[233] = Color.FromArgb(122, 168, 223);
			array[234] = Color.FromArgb(12, 200, 240, 255);
			array[235] = Color.FromArgb(16, 200, 240, 255);
			array[236] = Color.FromArgb(32, 255, 255, 255);
			array[237] = Color.FromArgb(160, Color.White);
			array[238] = Color.FromArgb(96, Color.White);
			array[239] = Color.FromArgb(161, 190, 228);
			array[240] = Color.FromArgb(162, 191, 227);
			array[241] = Color.FromArgb(175, 205, 223);
			array[242] = Color.FromArgb(20, 255, 255, 255);
			array[243] = Color.FromArgb(0, 0, 0, 0);
			array[244] = Color.FromArgb(105, 112, 120);
			array[245] = Color.FromArgb(160, 160, 160);
			array[246] = Color.FromArgb(61, 106, 170);
			array[247] = Color.FromArgb(160, 160, 160);
			array[248] = Color.FromArgb(100, 110, 127);
			array[257] = Color.Black;
			array[258] = Color.FromArgb(172, 168, 153);
			array[259] = Color.FromArgb(102, 142, 175);
			array[260] = Color.FromArgb(86, 125, 176);
			array[261] = Color.FromArgb(215, 230, 249);
			array[262] = Color.FromArgb(199, 220, 248);
			array[263] = Color.FromArgb(179, 208, 245);
			array[264] = Color.FromArgb(221, 233, 248);
			array[265] = Color.FromArgb(197, 220, 248);
			array[266] = Color.FromArgb(167, 202, 247);
			array[267] = Color.FromArgb(144, 182, 234);
			array[268] = Color.FromArgb(116, 149, 194);
			array[269] = Color.FromArgb(69, 93, 128);
			array[270] = Color.FromArgb(177, 201, 232);
			return array;
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000F028 File Offset: 0x0000E028
		private static Color[] d()
		{
			Color[] array = new Color[271];
			Office2007SchemeInformation.a(array);
			array[167] = Color.FromArgb(254, 209, 94);
			array[161] = Color.FromArgb(255, 255, 255);
			array[15] = Color.FromArgb(255, 208, 32);
			array[219] = Color.FromArgb(147, 163, 187);
			array[12] = Color.FromArgb(83, 83, 83);
			array[13] = Color.FromArgb(190, 190, 190);
			array[192] = Color.FromArgb(181, 249, 255);
			array[14] = Color.FromArgb(194, 194, 194);
			array[11] = Color.FromArgb(125, 125, 125);
			array[17] = Color.FromArgb(76, 83, 92);
			array[18] = Color.FromArgb(199, 249, 254);
			array[19] = Color.FromArgb(58, 58, 58);
			array[16] = Color.FromArgb(190, 190, 190);
			array[20] = Color.FromArgb(212, 216, 222);
			array[21] = Color.FromArgb(193, 198, 207);
			array[22] = Color.FromArgb(180, 187, 197);
			array[23] = Color.FromArgb(229, 235, 235);
			array[24] = Color.FromArgb(182, 184, 184);
			array[25] = Color.FromArgb(156, 158, 158);
			array[32] = Color.FromArgb(174, 176, 180);
			array[33] = Color.FromArgb(129, 129, 129);
			array[26] = Color.FromArgb(236, 238, 240);
			array[27] = Color.FromArgb(231, 233, 236);
			array[28] = Color.FromArgb(227, 229, 233);
			array[29] = Color.FromArgb(244, 246, 246);
			array[30] = Color.FromArgb(170, 171, 171);
			array[31] = Color.FromArgb(109, 110, 110);
			array[34] = Color.FromArgb(174, 176, 180);
			array[35] = Color.FromArgb(129, 129, 129);
			array[36] = Color.FromArgb(160, 160, 160);
			array[37] = Color.FromArgb(160, 160, 160);
			array[39] = Color.FromArgb(244, 244, 245);
			array[40] = Color.FromArgb(193, 198, 207);
			array[41] = Color.FromArgb(185, 192, 201);
			array[42] = Color.FromArgb(236, 236, 236);
			array[205] = Color.FromArgb(198, 193, 214);
			array[206] = Color.FromArgb(116, 141, 187);
			array[209] = Color.FromArgb(246, 246, 246);
			array[210] = Color.FromArgb(214, 220, 228);
			array[207] = Color.FromArgb(203, 210, 221);
			array[208] = Color.FromArgb(235, 235, 235);
			array[50] = Color.FromArgb(248, 241, 255);
			array[51] = Color.FromArgb(219, 230, 245);
			array[53] = Color.FromArgb(214, 222, 223);
			array[54] = Color.FromArgb(219, 226, 228);
			array[55] = Color.FromArgb(210, 217, 219);
			array[56] = Color.FromArgb(224, 229, 231);
			array[52] = Color.FromArgb(154, 159, 164);
			array[57] = Color.FromArgb(218, 226, 226);
			array[58] = Color.FromArgb(247, 247, 247);
			array[59] = Color.FromArgb(172, 172, 172);
			array[62] = Color.FromArgb(47, 47, 47);
			array[63] = Color.FromArgb(77, 77, 77);
			array[64] = Color.FromArgb(102, 102, 102);
			array[65] = Color.FromArgb(64, 64, 64);
			array[175] = Color.FromArgb(74, 74, 74);
			array[176] = Color.FromArgb(67, 71, 82);
			array[177] = Color.FromArgb(65, 68, 79);
			array[178] = Color.FromArgb(62, 66, 76);
			array[179] = Color.FromArgb(58, 61, 69);
			array[180] = Color.FromArgb(47, 47, 47);
			array[181] = Color.FromArgb(62, 62, 62);
			array[182] = Color.FromArgb(155, 157, 162);
			array[183] = Color.FromArgb(151, 152, 156);
			array[184] = Color.FromArgb(146, 146, 146);
			array[185] = Color.FromArgb(154, 154, 154);
			array[66] = Color.FromArgb(146, 146, 146);
			array[67] = Color.FromArgb(159, 159, 159);
			array[68] = Color.FromArgb(171, 171, 171);
			array[69] = Color.FromArgb(153, 153, 153);
			array[60] = Color.FromArgb(65, 65, 65);
			array[61] = Color.FromArgb(83, 83, 83);
			array[43] = Color.FromArgb(84, 86, 90);
			array[44] = Color.FromArgb(37, 37, 37);
			array[193] = Color.FromArgb(32, Color.White);
			array[45] = Color.FromArgb(80, 255, 255, 255);
			array[46] = Color.FromArgb(40, 255, 255, 255);
			array[201] = Color.FromArgb(8, 255, 255, 255);
			array[194] = Color.FromArgb(48, 255, 255, 255);
			array[195] = Color.FromArgb(4, 255, 255, 255);
			array[48] = Color.FromArgb(141, 144, 147);
			array[49] = Color.FromArgb(133, 135, 137);
			array[47] = Color.FromArgb(93, 96, 100);
			array[138] = Color.FromArgb(124, 124, 124);
			array[139] = Color.FromArgb(183, 183, 183);
			array[140] = Color.FromArgb(219, 223, 228);
			array[141] = Color.FromArgb(223, 226, 232);
			array[142] = Color.FromArgb(180, 185, 194);
			array[143] = Color.FromArgb(205, 210, 216);
			array[144] = Color.FromArgb(240, 243, 246);
			array[145] = Color.FromArgb(234, 237, 241);
			array[146] = Color.FromArgb(224, 228, 232);
			array[147] = Color.FromArgb(232, 235, 239);
			array[148] = Color.FromArgb(67, 66, 65);
			array[149] = Color.FromArgb(81, 81, 82);
			array[150] = Color.FromArgb(99, 98, 98);
			array[151] = Color.FromArgb(103, 102, 103);
			array[152] = Color.FromArgb(90, 89, 90);
			array[153] = Color.FromArgb(84, 84, 85);
			array[204] = Color.FromArgb(107, 108, 113);
			array[154] = Color.FromArgb(129, 128, 128);
			array[155] = Color.FromArgb(135, 143, 153);
			array[156] = Color.FromArgb(159, 170, 184);
			array[157] = Color.FromArgb(0, 0, 0, 0);
			array[158] = Color.FromArgb(117, 119, 121);
			array[159] = Color.FromArgb(114, 116, 118);
			array[160] = Color.FromArgb(98, 99, 101);
			array[249] = Color.FromArgb(54, 53, 53);
			array[250] = Color.FromArgb(59, 66, 74);
			array[251] = Color.FromArgb(79, 87, 99);
			array[252] = Color.FromArgb(155, 161, 168);
			array[253] = Color.FromArgb(129, 128, 128);
			array[254] = Color.FromArgb(135, 143, 153);
			array[255] = Color.FromArgb(159, 170, 184);
			array[256] = Color.FromArgb(20, 20, 20);
			array[162] = Color.FromArgb(70, 70, 70);
			array[203] = Color.FromArgb(255, 255, 255);
			array[163] = Color.FromArgb(233, 234, 238);
			array[164] = Color.FromArgb(67, 70, 82);
			array[165] = Color.FromArgb(59, 62, 68);
			array[166] = Color.FromArgb(47, 47, 47);
			array[118] = Color.FromArgb(120, 120, 120);
			array[119] = Color.FromArgb(120, 120, 120);
			array[120] = Color.White;
			array[121] = Color.FromArgb(255, 255, 255);
			array[122] = Color.FromArgb(176, 176, 176);
			array[123] = Color.FromArgb(140, 140, 140);
			array[124] = Color.FromArgb(178, 178, 178);
			array[125] = Color.White;
			array[168] = Color.FromArgb(124, 124, 124);
			array[169] = Color.FromArgb(148, 148, 148);
			array[170] = Color.FromArgb(231, 233, 234);
			array[171] = Color.FromArgb(173, 177, 184);
			array[172] = Color.FromArgb(158, 163, 172);
			array[173] = Color.FromArgb(213, 215, 216);
			array[174] = Color.FromArgb(128, 128, 128);
			array[186] = Color.FromArgb(228, 228, 240);
			array[187] = Color.FromArgb(145, 153, 164);
			array[188] = Color.FromArgb(118, 118, 118);
			array[189] = Color.FromArgb(54, 54, 54);
			array[190] = Color.FromArgb(190, 190, 190);
			array[191] = Color.FromArgb(137, 135, 133);
			array[7] = Color.FromArgb(204, 204, 204);
			array[8] = Color.FromArgb(183, 183, 183);
			array[9] = Color.FromArgb(149, 149, 149);
			array[10] = Color.FromArgb(124, 124, 124);
			array[1] = Color.FromArgb(250, 250, 250);
			array[0] = Color.FromArgb(134, 134, 134);
			array[2] = Color.FromArgb(239, 239, 239);
			array[3] = Color.FromArgb(197, 197, 197);
			array[4] = Color.FromArgb(235, 235, 235);
			array[5] = Color.FromArgb(225, 225, 225);
			array[6] = Color.FromArgb(201, 201, 201);
			array[116] = Color.FromArgb(242, 149, 54);
			array[117] = Color.FromArgb(255, 227, 149);
			array[196] = Color.FromArgb(64, 64, 64);
			array[197] = Color.FromArgb(255, 255, 255);
			array[198] = Color.FromArgb(224, 229, 235);
			array[199] = Color.FromArgb(203, 203, 223);
			array[200] = Color.FromArgb(250, 255, 255);
			array[211] = Color.FromArgb(126, 136, 148);
			array[212] = Color.FromArgb(118, 123, 130);
			array[213] = Color.FromArgb(52, 52, 52);
			array[214] = Color.FromArgb(87, 87, 87);
			array[215] = Color.FromArgb(220, 223, 227);
			array[216] = Color.FromArgb(200, 205, 211);
			array[217] = Color.FromArgb(188, 194, 200);
			array[218] = Color.FromArgb(229, 232, 236);
			array[220] = Color.FromArgb(116, 128, 142);
			array[221] = Color.FromArgb(74, 88, 106);
			array[222] = Color.FromArgb(12, 210, 232, 255);
			array[223] = Color.FromArgb(16, 210, 232, 255);
			array[224] = Color.FromArgb(32, 255, 255, 255);
			array[225] = Color.FromArgb(160, Color.White);
			array[226] = Color.FromArgb(96, Color.White);
			array[227] = Color.FromArgb(86, 96, 109);
			array[228] = Color.FromArgb(88, 95, 104);
			array[229] = Color.FromArgb(95, 101, 108);
			array[230] = Color.FromArgb(20, 255, 255, 255);
			array[231] = Color.FromArgb(0, 0, 0, 0);
			array[232] = Color.FromArgb(128, 128, 128);
			array[233] = Color.FromArgb(0, 0, 0);
			array[234] = Color.FromArgb(12, 55, 84, 128);
			array[235] = Color.FromArgb(16, 55, 84, 128);
			array[236] = Color.FromArgb(64, 0, 0, 0);
			array[237] = Color.FromArgb(160, 96, 96, 96);
			array[238] = Color.FromArgb(96, 96, 96, 96);
			array[239] = Color.FromArgb(34, 36, 41);
			array[240] = Color.FromArgb(21, 21, 21);
			array[241] = Color.FromArgb(29, 29, 29);
			array[242] = Color.FromArgb(20, 255, 255, 255);
			array[243] = Color.FromArgb(48, 0, 0, 0);
			array[244] = Color.FromArgb(255, 255, 255);
			array[245] = Color.FromArgb(225, 225, 225);
			array[246] = Color.FromArgb(174, 209, 255);
			array[247] = Color.FromArgb(225, 225, 225);
			array[248] = Color.FromArgb(100, 104, 108);
			array[257] = Color.Black;
			array[258] = Color.FromArgb(141, 141, 141);
			array[259] = Color.FromArgb(101, 104, 112);
			array[260] = Color.FromArgb(65, 65, 65);
			array[261] = Color.FromArgb(67, 71, 82);
			array[262] = Color.FromArgb(59, 62, 70);
			array[263] = Color.FromArgb(47, 48, 48);
			array[264] = Color.FromArgb(60, 60, 60);
			array[265] = Color.FromArgb(198, 197, 198);
			array[266] = Color.FromArgb(180, 180, 180);
			array[267] = Color.FromArgb(154, 156, 156);
			array[268] = Color.FromArgb(61, 71, 83);
			array[269] = Color.FromArgb(37, 37, 37);
			array[270] = Color.FromArgb(255, 255, 255);
			return array;
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00010A24 File Offset: 0x0000FA24
		private static void a(Color[] A_0)
		{
			A_0[70] = Color.FromArgb(222, 208, 156);
			A_0[71] = Color.FromArgb(192, 167, 118);
			A_0[72] = Color.FromArgb(223, 215, 188);
			A_0[77] = Color.FromArgb(255, 255, 247);
			A_0[78] = Color.FromArgb(255, 243, 93);
			A_0[73] = Color.FromArgb(255, 252, 217);
			A_0[74] = Color.FromArgb(255, 231, 141);
			A_0[75] = Color.FromArgb(255, 215, 72);
			A_0[76] = Color.FromArgb(255, 231, 147);
			A_0[79] = Color.FromArgb(90, Color.White);
			A_0[84] = Color.FromArgb(139, 118, 84);
			A_0[85] = Color.FromArgb(196, 185, 168);
			A_0[86] = Color.FromArgb(253, 185, 112);
			A_0[87] = Color.FromArgb(239, 137, 64);
			A_0[90] = Color.FromArgb(245, 120, 21);
			A_0[91] = Color.FromArgb(239, 125, 51);
			A_0[92] = Color.FromArgb(224, 164, 98);
			A_0[93] = Color.FromArgb(253, 170, 0);
			A_0[94] = Color.FromArgb(253, 173, 21);
			A_0[88] = Color.FromArgb(255, 254, 168, 84);
			A_0[89] = Color.FromArgb(220, 255, 224, 128);
			A_0[95] = Color.FromArgb(139, 118, 84);
			A_0[96] = Color.FromArgb(196, 185, 168);
			A_0[97] = Color.FromArgb(252, 220, 180);
			A_0[98] = Color.FromArgb(252, 179, 94);
			A_0[100] = Color.FromArgb(249, 145, 43);
			A_0[101] = Color.FromArgb(253, 207, 106);
			A_0[102] = Color.FromArgb(249, 192, 103);
			A_0[103] = Color.FromArgb(252, 206, 89);
			A_0[104] = Color.FromArgb(255, 207, 46);
			A_0[99] = Color.FromArgb(255, 254, 234, 156);
			A_0[105] = Color.FromArgb(142, 129, 101);
			A_0[106] = Color.FromArgb(212, 197, 173);
			A_0[107] = Color.FromArgb(247, 180, 110);
			A_0[108] = Color.FromArgb(235, 152, 84);
			A_0[111] = Color.FromArgb(231, 132, 51);
			A_0[112] = Color.FromArgb(252, 177, 84);
			A_0[113] = Color.FromArgb(246, 168, 53);
			A_0[114] = Color.FromArgb(250, 209, 135);
			A_0[115] = Color.FromArgb(254, 174, 56);
			A_0[109] = Color.FromArgb(253, 182, 21);
			A_0[110] = Color.FromArgb(254, 209, 101);
			A_0[80] = Color.FromArgb(219, 195, 117);
			A_0[82] = Color.FromArgb(178, 143, 93);
			A_0[83] = Color.FromArgb(172, 132, 86);
			A_0[81] = Color.FromArgb(177, 127, 76);
			A_0[126] = Color.FromArgb(255, 237, 39);
			A_0[127] = Color.FromArgb(255, 255, 255);
			A_0[128] = Color.FromArgb(235, 190, 90);
			A_0[129] = Color.FromArgb(222, 168, 21);
			A_0[130] = Color.FromArgb(222, 168, 21);
			A_0[131] = Color.FromArgb(255, 237, 0);
			A_0[132] = Color.FromArgb(251, 135, 0);
			A_0[133] = Color.FromArgb(255, 255, 255);
			A_0[134] = Color.FromArgb(186, 144, 85);
			A_0[135] = Color.FromArgb(166, 96, 0);
			A_0[136] = Color.FromArgb(166, 96, 0);
			A_0[137] = Color.FromArgb(251, 135, 0);
		}

		// Token: 0x04000097 RID: 151
		public const int MenuBorder = 0;

		// Token: 0x04000098 RID: 152
		public const int MenuBackground = 1;

		// Token: 0x04000099 RID: 153
		public const int ImageAreaBackground = 2;

		// Token: 0x0400009A RID: 154
		public const int MenuSeparator = 3;

		// Token: 0x0400009B RID: 155
		public const int MenuSeparatorBackground = 4;

		// Token: 0x0400009C RID: 156
		public const int MenuResizeBarBorder = 5;

		// Token: 0x0400009D RID: 157
		public const int MenuResizeBarBackgroundGradient = 6;

		// Token: 0x0400009E RID: 158
		public const int ResizeGripperColor1 = 7;

		// Token: 0x0400009F RID: 159
		public const int ResizeGripperColor2 = 8;

		// Token: 0x040000A0 RID: 160
		public const int ResizeGripperColor3 = 9;

		// Token: 0x040000A1 RID: 161
		public const int ResizeGripperColor4 = 10;

		// Token: 0x040000A2 RID: 162
		public const int RibbonBackgroundGradient = 11;

		// Token: 0x040000A3 RID: 163
		public const int TabStrip = 12;

		// Token: 0x040000A4 RID: 164
		public const int TabBorder = 13;

		// Token: 0x040000A5 RID: 165
		public const int ContextualTabBorder = 14;

		// Token: 0x040000A6 RID: 166
		public const int TabHotBackground = 15;

		// Token: 0x040000A7 RID: 167
		public const int RibbonBorder = 16;

		// Token: 0x040000A8 RID: 168
		public const int Border = 17;

		// Token: 0x040000A9 RID: 169
		public const int BorderLight = 18;

		// Token: 0x040000AA RID: 170
		public const int BorderDark = 19;

		// Token: 0x040000AB RID: 171
		public const int RibbonLight = 20;

		// Token: 0x040000AC RID: 172
		public const int RibbonLightGradient = 21;

		// Token: 0x040000AD RID: 173
		public const int RibbonDark = 22;

		// Token: 0x040000AE RID: 174
		public const int RibbonDarkGradient = 23;

		// Token: 0x040000AF RID: 175
		public const int RibbonGroupFooter = 24;

		// Token: 0x040000B0 RID: 176
		public const int RibbonGroupFooterGradient = 25;

		// Token: 0x040000B1 RID: 177
		public const int RibbonGroupHotLight = 26;

		// Token: 0x040000B2 RID: 178
		public const int RibbonGroupHotLightGradient = 27;

		// Token: 0x040000B3 RID: 179
		public const int RibbonGroupHotDark = 28;

		// Token: 0x040000B4 RID: 180
		public const int RibbonGroupHotDarkGradient = 29;

		// Token: 0x040000B5 RID: 181
		public const int RibbonGroupHotFooter = 30;

		// Token: 0x040000B6 RID: 182
		public const int RibbonGroupHotFooterGradient = 31;

		// Token: 0x040000B7 RID: 183
		public const int RibbonGroupBorder = 32;

		// Token: 0x040000B8 RID: 184
		public const int RibbonGroupBorderGradient = 33;

		// Token: 0x040000B9 RID: 185
		public const int RibbonGroupHotBorder = 34;

		// Token: 0x040000BA RID: 186
		public const int RibbonGroupHotBorderGradient = 35;

		// Token: 0x040000BB RID: 187
		public const int RibbonGroupShrinkBorder = 36;

		// Token: 0x040000BC RID: 188
		public const int RibbonGroupShrinkBorderGradient = 37;

		// Token: 0x040000BD RID: 189
		public const int ShrinkImageBorder = 38;

		// Token: 0x040000BE RID: 190
		public const int RibbonGroupShrinkLight = 39;

		// Token: 0x040000BF RID: 191
		public const int RibbonGroupShrinkLightGradient = 40;

		// Token: 0x040000C0 RID: 192
		public const int RibbonGroupShrinkDark = 41;

		// Token: 0x040000C1 RID: 193
		public const int RibbonGroupShrinkDarkGradient = 42;

		// Token: 0x040000C2 RID: 194
		public const int HeaderQABorderColor = 43;

		// Token: 0x040000C3 RID: 195
		public const int HeaderQABorderColorGradient = 44;

		// Token: 0x040000C4 RID: 196
		public const int HeaderQABackgroundColor = 45;

		// Token: 0x040000C5 RID: 197
		public const int HeaderQABackgroundColor1 = 46;

		// Token: 0x040000C6 RID: 198
		public const int QABarBorderColor = 47;

		// Token: 0x040000C7 RID: 199
		public const int QABarBackgroundColor = 48;

		// Token: 0x040000C8 RID: 200
		public const int QABarBackgroundColorGradient = 49;

		// Token: 0x040000C9 RID: 201
		public const int SelectedTabBackground = 50;

		// Token: 0x040000CA RID: 202
		public const int SelectedTabBackgroundGradient = 51;

		// Token: 0x040000CB RID: 203
		public const int SeparatorLine = 52;

		// Token: 0x040000CC RID: 204
		public const int ButtonGroupLight = 53;

		// Token: 0x040000CD RID: 205
		public const int ButtonGroupLightGradient = 54;

		// Token: 0x040000CE RID: 206
		public const int ButtonGroupDarkColor = 55;

		// Token: 0x040000CF RID: 207
		public const int ButtonGroupDarkGradient = 56;

		// Token: 0x040000D0 RID: 208
		public const int GalleryBackground = 57;

		// Token: 0x040000D1 RID: 209
		public const int GalleryHotBackground = 58;

		// Token: 0x040000D2 RID: 210
		public const int GalleryBorder = 59;

		// Token: 0x040000D3 RID: 211
		public const int CaptionBottomBorder = 60;

		// Token: 0x040000D4 RID: 212
		public const int CaptionBottomBorderLight = 61;

		// Token: 0x040000D5 RID: 213
		public const int ActiveFormBorder = 62;

		// Token: 0x040000D6 RID: 214
		public const int ActiveFormBorder2 = 63;

		// Token: 0x040000D7 RID: 215
		public const int ActiveFormBorder3 = 64;

		// Token: 0x040000D8 RID: 216
		public const int ActiveFormBorder4 = 65;

		// Token: 0x040000D9 RID: 217
		public const int InactiveFormBorder = 66;

		// Token: 0x040000DA RID: 218
		public const int InactiveFormBorder2 = 67;

		// Token: 0x040000DB RID: 219
		public const int InactiveFormBorder3 = 68;

		// Token: 0x040000DC RID: 220
		public const int InactiveFormBorder4 = 69;

		// Token: 0x040000DD RID: 221
		public const int HotBorderColor1 = 70;

		// Token: 0x040000DE RID: 222
		public const int HotBorderColor2 = 71;

		// Token: 0x040000DF RID: 223
		public const int HotBorderColor3 = 72;

		// Token: 0x040000E0 RID: 224
		public const int HotLightColor = 73;

		// Token: 0x040000E1 RID: 225
		public const int HotLightGradientColor = 74;

		// Token: 0x040000E2 RID: 226
		public const int HotDarkColor = 75;

		// Token: 0x040000E3 RID: 227
		public const int HotDarkGradientColor = 76;

		// Token: 0x040000E4 RID: 228
		public const int HotInnerBorderColor1 = 77;

		// Token: 0x040000E5 RID: 229
		public const int HotInnerBorderColor2 = 78;

		// Token: 0x040000E6 RID: 230
		public const int HotLightSpotColor = 79;

		// Token: 0x040000E7 RID: 231
		public const int HotSplitBorderColor = 80;

		// Token: 0x040000E8 RID: 232
		public const int PressedSplitBorderColor = 81;

		// Token: 0x040000E9 RID: 233
		public const int CheckedSplitBorderColor = 82;

		// Token: 0x040000EA RID: 234
		public const int CheckedHotSplitBorderColor = 83;

		// Token: 0x040000EB RID: 235
		public const int PressedBorderColor1 = 84;

		// Token: 0x040000EC RID: 236
		public const int PressedBorderColor2 = 85;

		// Token: 0x040000ED RID: 237
		public const int PressedLightColor = 86;

		// Token: 0x040000EE RID: 238
		public const int PressedLightGradientColor = 87;

		// Token: 0x040000EF RID: 239
		public const int PressedLightSpotColor = 88;

		// Token: 0x040000F0 RID: 240
		public const int PressedLightSpotColor2 = 89;

		// Token: 0x040000F1 RID: 241
		public const int PressedDarkColor = 90;

		// Token: 0x040000F2 RID: 242
		public const int PressedDarkGradientColor = 91;

		// Token: 0x040000F3 RID: 243
		public const int PressedInnerBorderColor1 = 92;

		// Token: 0x040000F4 RID: 244
		public const int PressedInnerBorderColor2 = 93;

		// Token: 0x040000F5 RID: 245
		public const int PressedInnerBorderColor3 = 94;

		// Token: 0x040000F6 RID: 246
		public const int CheckedBorderColor1 = 95;

		// Token: 0x040000F7 RID: 247
		public const int CheckedBorderColor2 = 96;

		// Token: 0x040000F8 RID: 248
		public const int CheckedLightColor = 97;

		// Token: 0x040000F9 RID: 249
		public const int CheckedLightGradientColor = 98;

		// Token: 0x040000FA RID: 250
		public const int CheckedLightSpotColor = 99;

		// Token: 0x040000FB RID: 251
		public const int CheckedDarkColor = 100;

		// Token: 0x040000FC RID: 252
		public const int CheckedDarkGradientColor = 101;

		// Token: 0x040000FD RID: 253
		public const int CheckedInnerBorderColor1 = 102;

		// Token: 0x040000FE RID: 254
		public const int CheckedInnerBorderColor2 = 103;

		// Token: 0x040000FF RID: 255
		public const int CheckedInnerBorderColor3 = 104;

		// Token: 0x04000100 RID: 256
		public const int CheckedHotBorderColor1 = 105;

		// Token: 0x04000101 RID: 257
		public const int CheckedHotBorderColor2 = 106;

		// Token: 0x04000102 RID: 258
		public const int CheckedHotLightColor = 107;

		// Token: 0x04000103 RID: 259
		public const int CheckedHotLightGradientColor = 108;

		// Token: 0x04000104 RID: 260
		public const int CheckedHotLightSpotColor = 109;

		// Token: 0x04000105 RID: 261
		public const int CheckedHotLightSpotColor2 = 110;

		// Token: 0x04000106 RID: 262
		public const int CheckedHotDarkColor = 111;

		// Token: 0x04000107 RID: 263
		public const int CheckedHotDarkGradientColor = 112;

		// Token: 0x04000108 RID: 264
		public const int CheckedHotInnerBorderColor1 = 113;

		// Token: 0x04000109 RID: 265
		public const int CheckedHotInnerBorderColor2 = 114;

		// Token: 0x0400010A RID: 266
		public const int CheckedHotInnerBorderColor3 = 115;

		// Token: 0x0400010B RID: 267
		public const int CheckedMenuCommandBorder = 116;

		// Token: 0x0400010C RID: 268
		public const int CheckedMenuBackgroundColor = 117;

		// Token: 0x0400010D RID: 269
		public const int ControlBoxBorderColor1 = 118;

		// Token: 0x0400010E RID: 270
		public const int ControlBoxBorderColor2 = 119;

		// Token: 0x0400010F RID: 271
		public const int ControlBoxInnerBorder = 120;

		// Token: 0x04000110 RID: 272
		public const int ControlBoxLightColor1 = 121;

		// Token: 0x04000111 RID: 273
		public const int ControlBoxLightColor2 = 122;

		// Token: 0x04000112 RID: 274
		public const int ControlBoxDarkColor1 = 123;

		// Token: 0x04000113 RID: 275
		public const int ControlBoxDarkColor2 = 124;

		// Token: 0x04000114 RID: 276
		public const int ControlBoxSpotLightColor = 125;

		// Token: 0x04000115 RID: 277
		public const int ControlBoxHotInnerBorder = 126;

		// Token: 0x04000116 RID: 278
		public const int ControlBoxHotLightColor1 = 127;

		// Token: 0x04000117 RID: 279
		public const int ControlBoxHotLightColor2 = 128;

		// Token: 0x04000118 RID: 280
		public const int ControlBoxHotDarkColor1 = 129;

		// Token: 0x04000119 RID: 281
		public const int ControlBoxHotDarkColor2 = 130;

		// Token: 0x0400011A RID: 282
		public const int ControlBoxHotSpotLightColor = 131;

		// Token: 0x0400011B RID: 283
		public const int ControlBoxPressedInnerBorder = 132;

		// Token: 0x0400011C RID: 284
		public const int ControlBoxPressedLightColor1 = 133;

		// Token: 0x0400011D RID: 285
		public const int ControlBoxPressedLightColor2 = 134;

		// Token: 0x0400011E RID: 286
		public const int ControlBoxPressedDarkColor1 = 135;

		// Token: 0x0400011F RID: 287
		public const int ControlBoxPressedDarkColor2 = 136;

		// Token: 0x04000120 RID: 288
		public const int ControlBoxPressedSpotLightColor = 137;

		// Token: 0x04000121 RID: 289
		public const int ArrowForeColor = 138;

		// Token: 0x04000122 RID: 290
		public const int ArrowDisabledForeColor = 139;

		// Token: 0x04000123 RID: 291
		public const int GalleryScrollButtonLight = 140;

		// Token: 0x04000124 RID: 292
		public const int GalleryScrollButtonLightGradient = 141;

		// Token: 0x04000125 RID: 293
		public const int GalleryScrollButtonDark = 142;

		// Token: 0x04000126 RID: 294
		public const int GalleryScrollButtonDarkGradient = 143;

		// Token: 0x04000127 RID: 295
		public const int GalleryScrollButtonDisabledLight = 144;

		// Token: 0x04000128 RID: 296
		public const int GalleryScrollButtonDisabledLightGradient = 145;

		// Token: 0x04000129 RID: 297
		public const int GalleryScrollButtonDisabledDark = 146;

		// Token: 0x0400012A RID: 298
		public const int GalleryScrollButtonDisabledDarkGradient = 147;

		// Token: 0x0400012B RID: 299
		public const int FileMenuBorder = 148;

		// Token: 0x0400012C RID: 300
		public const int FileMenuBackground = 149;

		// Token: 0x0400012D RID: 301
		public const int FileMenuLight = 150;

		// Token: 0x0400012E RID: 302
		public const int FileMenuLightGradient = 151;

		// Token: 0x0400012F RID: 303
		public const int FileMenuDark = 152;

		// Token: 0x04000130 RID: 304
		public const int FileMenuDarkGradient = 153;

		// Token: 0x04000131 RID: 305
		public const int StateButtonShadowColor = 154;

		// Token: 0x04000132 RID: 306
		public const int StateButtonGlyphColor1 = 155;

		// Token: 0x04000133 RID: 307
		public const int StateButtonGlyphColor2 = 156;

		// Token: 0x04000134 RID: 308
		public const int StateButtonLightColor = 157;

		// Token: 0x04000135 RID: 309
		public const int InactiveStateButtonShadowColor = 158;

		// Token: 0x04000136 RID: 310
		public const int InactiveStateButtonGlyphColor1 = 159;

		// Token: 0x04000137 RID: 311
		public const int InactiveStateButtonGlyphColor2 = 160;

		// Token: 0x04000138 RID: 312
		public const int TabHotBorder = 161;

		// Token: 0x04000139 RID: 313
		public const int RibbonForeColorDark = 162;

		// Token: 0x0400013A RID: 314
		public const int ControlBoxMenuRightPanelColor = 163;

		// Token: 0x0400013B RID: 315
		public const int FileMenuBottomLight = 164;

		// Token: 0x0400013C RID: 316
		public const int FileMenuBottomLightGradient = 165;

		// Token: 0x0400013D RID: 317
		public const int FileMenuBottomDark = 166;

		// Token: 0x0400013E RID: 318
		public const int TabHotAccent = 167;

		// Token: 0x0400013F RID: 319
		public const int GroupPressedBorderColor1 = 168;

		// Token: 0x04000140 RID: 320
		public const int GroupPressedBorderColor2 = 169;

		// Token: 0x04000141 RID: 321
		public const int GroupPressedLightColor1 = 170;

		// Token: 0x04000142 RID: 322
		public const int GroupPressedLightColor2 = 171;

		// Token: 0x04000143 RID: 323
		public const int GroupPressedDarkColor1 = 172;

		// Token: 0x04000144 RID: 324
		public const int GroupPressedDarkColor2 = 173;

		// Token: 0x04000145 RID: 325
		public const int GroupPressedShadowColor = 174;

		// Token: 0x04000146 RID: 326
		public const int ActiveFormCaptionColorBottom = 175;

		// Token: 0x04000147 RID: 327
		public const int ActiveFormCaptionColor1 = 176;

		// Token: 0x04000148 RID: 328
		public const int ActiveFormCaptionColor2 = 177;

		// Token: 0x04000149 RID: 329
		public const int ActiveFormCaptionColor3 = 178;

		// Token: 0x0400014A RID: 330
		public const int ActiveFormCaptionColor4 = 179;

		// Token: 0x0400014B RID: 331
		public const int ActiveFormCaptionColor5 = 180;

		// Token: 0x0400014C RID: 332
		public const int ActiveFormCaptionColor6 = 181;

		// Token: 0x0400014D RID: 333
		public const int InactiveFormCaptionColor1 = 182;

		// Token: 0x0400014E RID: 334
		public const int InactiveFormCaptionColor2 = 183;

		// Token: 0x0400014F RID: 335
		public const int InactiveFormCaptionColor3 = 184;

		// Token: 0x04000150 RID: 336
		public const int InactiveFormCaptionColor4 = 185;

		// Token: 0x04000151 RID: 337
		public const int TooltipBackgroundGradientColor = 186;

		// Token: 0x04000152 RID: 338
		public const int TooltipSeparatorColor = 187;

		// Token: 0x04000153 RID: 339
		public const int TooltipBorder = 188;

		// Token: 0x04000154 RID: 340
		public const int TabSeparatorColor = 189;

		// Token: 0x04000155 RID: 341
		public const int RibbonBorderLight = 190;

		// Token: 0x04000156 RID: 342
		public const int FileMenuButtonBorder = 191;

		// Token: 0x04000157 RID: 343
		public const int TabBorderLight = 192;

		// Token: 0x04000158 RID: 344
		public const int HeaderQAShadowColor = 193;

		// Token: 0x04000159 RID: 345
		public const int HeaderQAInactiveBackgroundColor = 194;

		// Token: 0x0400015A RID: 346
		public const int HeaderQAInactiveBackgroundColorGradient = 195;

		// Token: 0x0400015B RID: 347
		public const int FileMenuBottomDarkGradient = 196;

		// Token: 0x0400015C RID: 348
		public const int FileMenuButtonLight = 197;

		// Token: 0x0400015D RID: 349
		public const int FileMenuButtonLightGradient = 198;

		// Token: 0x0400015E RID: 350
		public const int FileMenuButtonDark = 199;

		// Token: 0x0400015F RID: 351
		public const int FileMenuButtonDarkGradient = 200;

		// Token: 0x04000160 RID: 352
		public const int HeaderQABackgroundColor2 = 201;

		// Token: 0x04000161 RID: 353
		public const int RibbonForeColorLight = 203;

		// Token: 0x04000162 RID: 354
		public const int FileMenuBorderLight = 204;

		// Token: 0x04000163 RID: 355
		public const int RibbonGroupShrinkHotBorder = 205;

		// Token: 0x04000164 RID: 356
		public const int RibbonGroupShrinkHotBorderGradient = 206;

		// Token: 0x04000165 RID: 357
		public const int RibbonGroupShrinkHotDark = 207;

		// Token: 0x04000166 RID: 358
		public const int RibbonGroupShrinkHotDarkGradient = 208;

		// Token: 0x04000167 RID: 359
		public const int RibbonGroupShrinkHotLight = 209;

		// Token: 0x04000168 RID: 360
		public const int RibbonGroupShrinkHotLightGradient = 210;

		// Token: 0x04000169 RID: 361
		public const int ScrollButtonBorderLight = 211;

		// Token: 0x0400016A RID: 362
		public const int ScrollButtonBorderDark = 212;

		// Token: 0x0400016B RID: 363
		public const int ScrollArrowForeColor1 = 213;

		// Token: 0x0400016C RID: 364
		public const int ScrollArrowForeColor2 = 214;

		// Token: 0x0400016D RID: 365
		public const int ScrollButtonLightColor = 215;

		// Token: 0x0400016E RID: 366
		public const int ScrollButtonLightColorGradient = 216;

		// Token: 0x0400016F RID: 367
		public const int ScrollButtonDarkColor = 217;

		// Token: 0x04000170 RID: 368
		public const int ScrollButtonDarkColorGradient = 218;

		// Token: 0x04000171 RID: 369
		public const int ContextualTabSeparator = 219;

		// Token: 0x04000172 RID: 370
		public const int CaptionHotButtonLight = 220;

		// Token: 0x04000173 RID: 371
		public const int CaptionHotButtonDark = 221;

		// Token: 0x04000174 RID: 372
		public const int CaptionHotButtonSpotLight1 = 222;

		// Token: 0x04000175 RID: 373
		public const int CaptionHotButtonSpotLight2 = 223;

		// Token: 0x04000176 RID: 374
		public const int CaptionHotButtonTopShadow = 224;

		// Token: 0x04000177 RID: 375
		public const int CaptionHotButtonInnerBorder1 = 225;

		// Token: 0x04000178 RID: 376
		public const int CaptionHotButtonInnerBorder2 = 226;

		// Token: 0x04000179 RID: 377
		public const int CaptionHotButtonBorder1 = 227;

		// Token: 0x0400017A RID: 378
		public const int CaptionHotButtonBorder2 = 228;

		// Token: 0x0400017B RID: 379
		public const int CaptionHotButtonBorder3 = 229;

		// Token: 0x0400017C RID: 380
		public const int CaptionHotButtonGlass = 230;

		// Token: 0x0400017D RID: 381
		public const int CaptionHotButtonGlass2 = 231;

		// Token: 0x0400017E RID: 382
		public const int CaptionPressedButtonLight = 232;

		// Token: 0x0400017F RID: 383
		public const int CaptionPressedButtonDark = 233;

		// Token: 0x04000180 RID: 384
		public const int CaptionPressedButtonSpotLight1 = 234;

		// Token: 0x04000181 RID: 385
		public const int CaptionPressedButtonSpotLight2 = 235;

		// Token: 0x04000182 RID: 386
		public const int CaptionPressedButtonTopShadow = 236;

		// Token: 0x04000183 RID: 387
		public const int CaptionPressedButtonInnerBorder1 = 237;

		// Token: 0x04000184 RID: 388
		public const int CaptionPressedButtonInnerBorder2 = 238;

		// Token: 0x04000185 RID: 389
		public const int CaptionPressedButtonBorder1 = 239;

		// Token: 0x04000186 RID: 390
		public const int CaptionPressedButtonBorder2 = 240;

		// Token: 0x04000187 RID: 391
		public const int CaptionPressedButtonBorder3 = 241;

		// Token: 0x04000188 RID: 392
		public const int CaptionPressedButtonGlass = 242;

		// Token: 0x04000189 RID: 393
		public const int CaptionPressedButtonGlass2 = 243;

		// Token: 0x0400018A RID: 394
		public const int DocumentNameForeColor = 244;

		// Token: 0x0400018B RID: 395
		public const int DocumentNameForeColorInactive = 245;

		// Token: 0x0400018C RID: 396
		public const int ApplicationNameForeColor = 246;

		// Token: 0x0400018D RID: 397
		public const int ApplicationNameForeColorInactive = 247;

		// Token: 0x0400018E RID: 398
		public const int DisabledImageColor = 248;

		// Token: 0x0400018F RID: 399
		public const int StateButtonHotShadowColor = 249;

		// Token: 0x04000190 RID: 400
		public const int StateButtonHotGlyphColor1 = 250;

		// Token: 0x04000191 RID: 401
		public const int StateButtonHotGlyphColor2 = 251;

		// Token: 0x04000192 RID: 402
		public const int StateButtonHotLightColor = 252;

		// Token: 0x04000193 RID: 403
		public const int StateButtonPressedShadowColor = 253;

		// Token: 0x04000194 RID: 404
		public const int StateButtonPressedGlyphColor1 = 254;

		// Token: 0x04000195 RID: 405
		public const int StateButtonPressedGlyphColor2 = 255;

		// Token: 0x04000196 RID: 406
		public const int StateButtonPressedLightColor = 256;

		// Token: 0x04000197 RID: 407
		public const int WindowShadowColor = 257;

		// Token: 0x04000198 RID: 408
		public const int DisabledTextColor = 258;

		// Token: 0x04000199 RID: 409
		public const int GroupGlyphColor = 259;

		// Token: 0x0400019A RID: 410
		public const int StatusBarBorder = 260;

		// Token: 0x0400019B RID: 411
		public const int StatusBarLightPanelLight = 261;

		// Token: 0x0400019C RID: 412
		public const int StatusBarLightPanelLightGradient = 262;

		// Token: 0x0400019D RID: 413
		public const int StatusBarLightPanelDark = 263;

		// Token: 0x0400019E RID: 414
		public const int StatusBarLightPanelDarkGradient = 264;

		// Token: 0x0400019F RID: 415
		public const int StatusBarDarkPanelLight = 265;

		// Token: 0x040001A0 RID: 416
		public const int StatusBarDarkPanelLightGradient = 266;

		// Token: 0x040001A1 RID: 417
		public const int StatusBarDarkPanelDark = 267;

		// Token: 0x040001A2 RID: 418
		public const int StatusBarDarkPanelDarkGradient = 268;

		// Token: 0x040001A3 RID: 419
		public const int StatusBarGripperDarkColor = 269;

		// Token: 0x040001A4 RID: 420
		public const int StatusBarGripperLightColor = 270;

		// Token: 0x040001A5 RID: 421
		private const int _Deleted;

		// Token: 0x040001A6 RID: 422
		private static Color[] a;

		// Token: 0x040001A7 RID: 423
		private static Office2007ScrollBarRenderer a;

		// Token: 0x040001A8 RID: 424
		private static Office2007ControlRenderer a;
	}
}
