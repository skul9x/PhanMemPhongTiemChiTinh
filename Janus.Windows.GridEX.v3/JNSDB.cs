using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000BA RID: 186
	[SuppressUnmanagedCodeSecurity]
	internal class JNSDB
	{
		// Token: 0x0600149D RID: 5277
		[DllImport("user32", EntryPoint = "ScrollDC")]
		public static extern bool a(IntPtr A_0, int A_1, int A_2, ref JNSDB.e A_3, ref JNSDB.e A_4, IntPtr A_5, ref JNSDB.e A_6);

		// Token: 0x0600149E RID: 5278
		[DllImport("user32", EntryPoint = "ValidateRect")]
		internal static extern bool a(IntPtr A_0, ref JNSDB.e A_1);

		// Token: 0x0600149F RID: 5279
		[DllImport("gdi32", EntryPoint = "DeleteDC")]
		internal static extern bool a(IntPtr A_0);

		// Token: 0x060014A0 RID: 5280
		[DllImport("gdi32", EntryPoint = "BitBlt")]
		internal static extern bool a(IntPtr A_0, int A_1, int A_2, int A_3, int A_4, IntPtr A_5, int A_6, int A_7, int A_8);

		// Token: 0x060014A1 RID: 5281
		[DllImport("user32", EntryPoint = "SetParent")]
		internal static extern IntPtr a(IntPtr A_0, IntPtr A_1);

		// Token: 0x060014A2 RID: 5282
		[DllImport("user32", EntryPoint = "GetWindowDC")]
		internal static extern IntPtr a(IntPtr A_0);

		// Token: 0x060014A3 RID: 5283
		[DllImport("user32", EntryPoint = "GetDesktopWindow")]
		internal static extern IntPtr a();

		// Token: 0x060014A4 RID: 5284
		[DllImport("user32", EntryPoint = "ReleaseDC")]
		internal static extern int a(IntPtr A_0, IntPtr A_1);

		// Token: 0x060014A5 RID: 5285
		[DllImport("user32", EntryPoint = "GetWindowRect")]
		internal static extern int a(IntPtr A_0, JNSDB.a A_1);

		// Token: 0x060014A6 RID: 5286
		[DllImport("user32", EntryPoint = "SendMessage")]
		internal static extern int a(IntPtr A_0, int A_1, IntPtr A_2, IntPtr A_3);

		// Token: 0x060014A7 RID: 5287
		[DllImport("gdi32", EntryPoint = "CreateCompatibleBitmap")]
		internal static extern IntPtr a(IntPtr A_0, int A_1, int A_2);

		// Token: 0x060014A8 RID: 5288
		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode, EntryPoint = "OpenThemeData", ExactSpelling = true)]
		internal static extern IntPtr a(IntPtr A_0, string A_1);

		// Token: 0x060014A9 RID: 5289
		[DllImport("uxtheme.dll", EntryPoint = "CloseThemeData")]
		internal static extern IntPtr a(ref IntPtr A_0);

		// Token: 0x060014AA RID: 5290
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeBackground")]
		internal static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSDB.a A_4, JNSDB.a A_5);

		// Token: 0x060014AB RID: 5291
		[DllImport("gdi32.dll", EntryPoint = "SelectObject")]
		internal static extern IntPtr b(IntPtr A_0, IntPtr A_1);

		// Token: 0x060014AC RID: 5292
		[DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
		internal static extern IntPtr b(IntPtr A_0);

		// Token: 0x060014AD RID: 5293
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeColor")]
		internal static extern IntPtr a(IntPtr A_0, int A_1, int A_2, int A_3, ref int A_4);

		// Token: 0x060014AE RID: 5294
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeSysColor")]
		internal static extern int a(IntPtr A_0, int A_1);

		// Token: 0x060014AF RID: 5295 RVA: 0x00080554 File Offset: 0x0007E754
		public static JNSDB.e a(Rectangle A_0)
		{
			JNSDB.e result;
			result.a = A_0.Left;
			result.b = A_0.Top;
			result.d = A_0.Bottom;
			result.c = A_0.Right;
			return result;
		}

		// Token: 0x060014B0 RID: 5296
		[DllImport("Gdi32.dll", EntryPoint = "CreateBrushIndirect")]
		public static extern IntPtr a(ref JNSDB.g A_0);

		// Token: 0x060014B1 RID: 5297
		[DllImport("Gdi32.dll", EntryPoint = "PatBlt")]
		public static extern bool a(IntPtr A_0, int A_1, int A_2, int A_3, int A_4, uint A_5);

		// Token: 0x060014B2 RID: 5298
		[DllImport("user32", EntryPoint = "SetWindowPos")]
		internal static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, int A_4, int A_5, int A_6);

		// Token: 0x060014B3 RID: 5299
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetDC")]
		internal static extern IntPtr c(IntPtr A_0);

		// Token: 0x060014B4 RID: 5300
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "ShowWindow")]
		internal static extern int b(IntPtr A_0, int A_1);

		// Token: 0x060014B5 RID: 5301
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "UpdateLayeredWindow")]
		internal static extern bool a(IntPtr A_0, IntPtr A_1, ref JNSDB.d A_2, ref JNSDB.c A_3, IntPtr A_4, ref JNSDB.d A_5, int A_6, ref JNSDB.b A_7, int A_8);

		// Token: 0x060014B6 RID: 5302
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "BeginPaint")]
		internal static extern IntPtr a(IntPtr A_0, ref JNSDB.f A_1);

		// Token: 0x060014B7 RID: 5303
		[DllImport("user32", CharSet = CharSet.Auto, EntryPoint = "GetWindowRect")]
		internal static extern bool b(IntPtr A_0, ref JNSDB.e A_1);

		// Token: 0x060014B8 RID: 5304
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "EndPaint")]
		internal static extern bool a(IntPtr A_0, ref JNSDB.f A_1);

		// Token: 0x060014B9 RID: 5305
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "ShowCaret")]
		internal static extern bool b(IntPtr A_0);

		// Token: 0x060014BA RID: 5306
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "LoadCursor")]
		internal static extern IntPtr a(IntPtr A_0, uint A_1);

		// Token: 0x060014BB RID: 5307
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "CreateCompatibleDC")]
		internal static extern IntPtr d(IntPtr A_0);

		// Token: 0x060014BC RID: 5308
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "SetCursor")]
		internal static extern IntPtr e(IntPtr A_0);

		// Token: 0x060014BD RID: 5309
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "HideCaret")]
		internal static extern bool c(IntPtr A_0);

		// Token: 0x0400074B RID: 1867
		internal const int _Deleted;

		// Token: 0x0400074C RID: 1868
		internal const int $FD$9CC;

		// Token: 0x0400074D RID: 1869
		internal const int $FD$9CD;

		// Token: 0x0400074E RID: 1870
		internal const int $FD$9CE;

		// Token: 0x0400074F RID: 1871
		internal const int $FD$9CF;

		// Token: 0x04000750 RID: 1872
		internal const int $FD$9D0;

		// Token: 0x04000751 RID: 1873
		internal const int $FD$9D1;

		// Token: 0x04000752 RID: 1874
		internal const int $FD$9D2;

		// Token: 0x04000753 RID: 1875
		internal const int $FD$9D3;

		// Token: 0x04000754 RID: 1876
		internal const int $FD$9D4;

		// Token: 0x04000755 RID: 1877
		internal const int $FD$9D5;

		// Token: 0x04000756 RID: 1878
		internal const int $FD$9D6;

		// Token: 0x04000757 RID: 1879
		internal const int $FD$9D7;

		// Token: 0x04000758 RID: 1880
		internal const int $FD$9D8;

		// Token: 0x04000759 RID: 1881
		internal const uint _Deleted;

		// Token: 0x0400075A RID: 1882
		internal const uint $FD$9DA;

		// Token: 0x0400075B RID: 1883
		internal const uint $FD$9DB;

		// Token: 0x0400075C RID: 1884
		internal const uint $FD$9DC;

		// Token: 0x0400075D RID: 1885
		internal const int $FD$9DD;

		// Token: 0x0400075E RID: 1886
		internal const int $FD$9DE;

		// Token: 0x0400075F RID: 1887
		internal const uint $FD$9DF;

		// Token: 0x04000760 RID: 1888
		internal const byte _Deleted;

		// Token: 0x04000761 RID: 1889
		internal const byte $FD$9E1;

		// Token: 0x04000762 RID: 1890
		internal const int $FD$9E2;

		// Token: 0x04000763 RID: 1891
		internal const uint $FD$9E3;

		// Token: 0x02000134 RID: 308
		internal struct e
		{
			// Token: 0x04000A3C RID: 2620
			public int a;

			// Token: 0x04000A3D RID: 2621
			public int b;

			// Token: 0x04000A3E RID: 2622
			public int c;

			// Token: 0x04000A3F RID: 2623
			public int d;
		}

		// Token: 0x020001A9 RID: 425
		[StructLayout(LayoutKind.Sequential)]
		internal class a
		{
			// Token: 0x06001C1E RID: 7198 RVA: 0x000A8FCD File Offset: 0x000A71CD
			internal static JNSDB.a a(Rectangle A_0)
			{
				return new JNSDB.a(A_0.Left, A_0.Top, A_0.Right, A_0.Bottom);
			}

			// Token: 0x06001C1F RID: 7199 RVA: 0x000A8FF0 File Offset: 0x000A71F0
			internal a(int left, int top, int right, int bottom)
			{
				this.a = left;
				this.b = top;
				this.c = right;
				this.d = bottom;
			}

			// Token: 0x04000BEE RID: 3054
			public int a;

			// Token: 0x04000BEF RID: 3055
			public int b;

			// Token: 0x04000BF0 RID: 3056
			public int c;

			// Token: 0x04000BF1 RID: 3057
			public int d;
		}

		// Token: 0x020001AA RID: 426
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		internal struct b
		{
			// Token: 0x04000BF2 RID: 3058
			public byte a;

			// Token: 0x04000BF3 RID: 3059
			public byte b;

			// Token: 0x04000BF4 RID: 3060
			public byte c;

			// Token: 0x04000BF5 RID: 3061
			public byte d;
		}

		// Token: 0x020001AB RID: 427
		internal struct c
		{
			// Token: 0x04000BF6 RID: 3062
			public int a;

			// Token: 0x04000BF7 RID: 3063
			public int b;
		}

		// Token: 0x020001AC RID: 428
		internal struct d
		{
			// Token: 0x04000BF8 RID: 3064
			public int a;

			// Token: 0x04000BF9 RID: 3065
			public int b;
		}

		// Token: 0x020001AD RID: 429
		internal struct f
		{
			// Token: 0x04000BFA RID: 3066
			public IntPtr a;

			// Token: 0x04000BFB RID: 3067
			public int a;

			// Token: 0x04000BFC RID: 3068
			public Rectangle a;

			// Token: 0x04000BFD RID: 3069
			public int b;

			// Token: 0x04000BFE RID: 3070
			public int c;

			// Token: 0x04000BFF RID: 3071
			public int d;

			// Token: 0x04000C00 RID: 3072
			public int e;

			// Token: 0x04000C01 RID: 3073
			public int f;

			// Token: 0x04000C02 RID: 3074
			public int g;

			// Token: 0x04000C03 RID: 3075
			public int h;

			// Token: 0x04000C04 RID: 3076
			public int i;

			// Token: 0x04000C05 RID: 3077
			public int j;

			// Token: 0x04000C06 RID: 3078
			public int k;
		}

		// Token: 0x020001AE RID: 430
		public struct g
		{
			// Token: 0x04000C07 RID: 3079
			public uint a;

			// Token: 0x04000C08 RID: 3080
			public uint b;

			// Token: 0x04000C09 RID: 3081
			public IntPtr a;
		}
	}
}
