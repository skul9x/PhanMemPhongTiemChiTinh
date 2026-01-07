using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000051 RID: 81
	[SuppressUnmanagedCodeSecurity]
	internal class JNSC
	{
		// Token: 0x06000961 RID: 2401
		[DllImport("gdi32.dll", EntryPoint = "GetDeviceCaps")]
		public static extern IntPtr a(IntPtr A_0, int A_1);

		// Token: 0x06000962 RID: 2402
		[DllImport("user32", EntryPoint = "SetWindowPos")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, int A_4, int A_5, int A_6);

		// Token: 0x06000963 RID: 2403
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetDC")]
		public static extern IntPtr a(IntPtr A_0);

		// Token: 0x06000964 RID: 2404
		[DllImport("user32", EntryPoint = "ReleaseDC")]
		public static extern int a(IntPtr A_0, IntPtr A_1);

		// Token: 0x06000965 RID: 2405
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "ShowWindow")]
		public static extern int a(IntPtr A_0, short A_1);

		// Token: 0x06000966 RID: 2406
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "UpdateLayeredWindow")]
		public static extern bool a(IntPtr A_0, IntPtr A_1, ref JNSC.d A_2, ref JNSC.c A_3, IntPtr A_4, ref JNSC.d A_5, int A_6, ref JNSC.a A_7, int A_8);

		// Token: 0x06000967 RID: 2407
		[DllImport("gdi32", EntryPoint = "DeleteDC")]
		public static extern bool a(IntPtr A_0);

		// Token: 0x06000968 RID: 2408
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "BeginPaint")]
		public static extern IntPtr a(IntPtr A_0, ref JNSC.f A_1);

		// Token: 0x06000969 RID: 2409
		[DllImport("user32", CharSet = CharSet.Auto, EntryPoint = "GetWindowRect")]
		public static extern bool a(IntPtr A_0, ref JNSC.e A_1);

		// Token: 0x0600096A RID: 2410
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "EndPaint")]
		public static extern bool a(IntPtr A_0, ref JNSC.f A_1);

		// Token: 0x0600096B RID: 2411
		[DllImport("user32", EntryPoint = "SetParent")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1);

		// Token: 0x0600096C RID: 2412
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "ShowCaret")]
		public static extern bool b(IntPtr A_0);

		// Token: 0x0600096D RID: 2413
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "LoadCursor")]
		internal static extern IntPtr a(IntPtr A_0, uint A_1);

		// Token: 0x0600096E RID: 2414
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "CreateCompatibleDC")]
		public static extern IntPtr b(IntPtr A_0);

		// Token: 0x0600096F RID: 2415
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "SetCursor")]
		public static extern IntPtr c(IntPtr A_0);

		// Token: 0x06000970 RID: 2416
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "HideCaret")]
		public static extern bool c(IntPtr A_0);

		// Token: 0x06000971 RID: 2417
		[DllImport("uxtheme.dll", EntryPoint = "IsAppThemed")]
		public static extern bool a();

		// Token: 0x06000972 RID: 2418
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeAppProperties")]
		public static extern int a();

		// Token: 0x06000973 RID: 2419
		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode, EntryPoint = "OpenThemeData", ExactSpelling = true)]
		public static extern IntPtr a(IntPtr A_0, string A_1);

		// Token: 0x06000974 RID: 2420
		[DllImport("uxtheme.dll", EntryPoint = "CloseThemeData")]
		public static extern IntPtr a(ref IntPtr A_0);

		// Token: 0x06000975 RID: 2421
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeBackground")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSC.b A_4, JNSC.b A_5);

		// Token: 0x06000976 RID: 2422
		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode, EntryPoint = "DrawThemeText")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, string A_4, int A_5, int A_6, int A_7, JNSC.b A_8);

		// Token: 0x06000977 RID: 2423
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeEdge")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSC.b A_4, int A_5, int A_6, JNSC.b A_7);

		// Token: 0x06000978 RID: 2424
		[DllImport("gdi32.dll", EntryPoint = "SelectObject")]
		public static extern IntPtr b(IntPtr A_0, IntPtr A_1);

		// Token: 0x06000979 RID: 2425
		[DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
		public static extern IntPtr d(IntPtr A_0);

		// Token: 0x0600097A RID: 2426
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeBackgroundContentRect")]
		public static extern IntPtr b(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSC.b A_4, JNSC.b A_5);

		// Token: 0x0600097B RID: 2427
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeIcon")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSC.b A_4, IntPtr A_5, int A_6);

		// Token: 0x0600097C RID: 2428
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeColor")]
		public static extern IntPtr a(IntPtr A_0, int A_1, int A_2, int A_3, ref int A_4);

		// Token: 0x0600097D RID: 2429
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeSysColor")]
		public static extern int a(IntPtr A_0, int A_1);

		// Token: 0x0600097E RID: 2430
		[DllImport("uxtheme.dll", EntryPoint = "IsThemeActive")]
		public static extern bool b();

		// Token: 0x040003FA RID: 1018
		internal const uint _Deleted;

		// Token: 0x040003FB RID: 1019
		internal const uint $FD$7B;

		// Token: 0x040003FC RID: 1020
		internal const uint $FD$7C;

		// Token: 0x040003FD RID: 1021
		internal const uint $FD$7D;

		// Token: 0x040003FE RID: 1022
		internal const uint $FD$7E;

		// Token: 0x040003FF RID: 1023
		internal const uint $FD$7F;

		// Token: 0x04000400 RID: 1024
		internal const int _Deleted;

		// Token: 0x04000401 RID: 1025
		internal const int $FD$81;

		// Token: 0x04000402 RID: 1026
		internal const int $FD$82;

		// Token: 0x04000403 RID: 1027
		internal const int $FD$83;

		// Token: 0x04000404 RID: 1028
		internal const int $FD$84;

		// Token: 0x04000405 RID: 1029
		internal const int $FD$85;

		// Token: 0x04000406 RID: 1030
		internal const int $FD$86;

		// Token: 0x04000407 RID: 1031
		internal const int $FD$87;

		// Token: 0x04000408 RID: 1032
		internal const int $FD$88;

		// Token: 0x04000409 RID: 1033
		internal const int $FD$89;

		// Token: 0x0400040A RID: 1034
		internal const int $FD$8A;

		// Token: 0x0400040B RID: 1035
		internal const int $FD$8B;

		// Token: 0x0400040C RID: 1036
		internal const int $FD$8C;

		// Token: 0x0400040D RID: 1037
		internal const int $FD$8D;

		// Token: 0x0400040E RID: 1038
		internal const uint $FD$8E;

		// Token: 0x0400040F RID: 1039
		internal const uint $FD$8F;

		// Token: 0x04000410 RID: 1040
		internal const uint $FD$90;

		// Token: 0x04000411 RID: 1041
		internal const uint $FD$91;

		// Token: 0x04000412 RID: 1042
		internal const short _Deleted;

		// Token: 0x04000413 RID: 1043
		internal const short $FD$93;

		// Token: 0x04000414 RID: 1044
		internal const uint $FD$94;

		// Token: 0x04000415 RID: 1045
		internal const int $FD$95;

		// Token: 0x04000416 RID: 1046
		internal const byte _Deleted;

		// Token: 0x04000417 RID: 1047
		internal const byte $FD$97;

		// Token: 0x04000418 RID: 1048
		internal const int $FD$98;

		// Token: 0x02000052 RID: 82
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct a
		{
			// Token: 0x04000419 RID: 1049
			public byte a;

			// Token: 0x0400041A RID: 1050
			public byte b;

			// Token: 0x0400041B RID: 1051
			public byte c;

			// Token: 0x0400041C RID: 1052
			public byte d;
		}

		// Token: 0x02000053 RID: 83
		[StructLayout(LayoutKind.Sequential)]
		internal class b
		{
			// Token: 0x06000980 RID: 2432 RVA: 0x00048B78 File Offset: 0x00046D78
			internal static JNSC.b a(Rectangle A_0)
			{
				return new JNSC.b(A_0.Left, A_0.Top, A_0.Right, A_0.Bottom);
			}

			// Token: 0x06000981 RID: 2433 RVA: 0x00048B9B File Offset: 0x00046D9B
			internal b(int left, int top, int right, int bottom)
			{
				this.a = left;
				this.b = top;
				this.c = right;
				this.d = bottom;
			}

			// Token: 0x06000982 RID: 2434 RVA: 0x00048BC0 File Offset: 0x00046DC0
			internal b()
			{
			}

			// Token: 0x0400041D RID: 1053
			public int a;

			// Token: 0x0400041E RID: 1054
			public int b;

			// Token: 0x0400041F RID: 1055
			public int c;

			// Token: 0x04000420 RID: 1056
			public int d;
		}

		// Token: 0x02000054 RID: 84
		public struct c
		{
			// Token: 0x04000421 RID: 1057
			public int a;

			// Token: 0x04000422 RID: 1058
			public int b;
		}

		// Token: 0x02000055 RID: 85
		public struct d
		{
			// Token: 0x04000423 RID: 1059
			public int a;

			// Token: 0x04000424 RID: 1060
			public int b;
		}

		// Token: 0x02000056 RID: 86
		public struct e
		{
			// Token: 0x04000425 RID: 1061
			public int a;

			// Token: 0x04000426 RID: 1062
			public int b;

			// Token: 0x04000427 RID: 1063
			public int c;

			// Token: 0x04000428 RID: 1064
			public int d;
		}

		// Token: 0x02000057 RID: 87
		public struct f
		{
			// Token: 0x04000429 RID: 1065
			public IntPtr a;

			// Token: 0x0400042A RID: 1066
			public int a;

			// Token: 0x0400042B RID: 1067
			public Rectangle a;

			// Token: 0x0400042C RID: 1068
			public int b;

			// Token: 0x0400042D RID: 1069
			public int c;

			// Token: 0x0400042E RID: 1070
			public int d;

			// Token: 0x0400042F RID: 1071
			public int e;

			// Token: 0x04000430 RID: 1072
			public int f;

			// Token: 0x04000431 RID: 1073
			public int g;

			// Token: 0x04000432 RID: 1074
			public int h;

			// Token: 0x04000433 RID: 1075
			public int i;

			// Token: 0x04000434 RID: 1076
			public int j;

			// Token: 0x04000435 RID: 1077
			public int k;
		}
	}
}
