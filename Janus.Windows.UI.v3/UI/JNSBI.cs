using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;

namespace Janus.Windows.UI
{
	// Token: 0x0200003D RID: 61
	[SuppressUnmanagedCodeSecurity]
	internal class JNSBI
	{
		// Token: 0x06000CF0 RID: 3312 RVA: 0x0004B524 File Offset: 0x00049724
		internal static JNSBI.d a()
		{
			return new JNSBI.d
			{
				d = 0,
				f = 0,
				c = 0,
				a = global::a.a(""),
				a = 0,
				a = 0,
				d = 0,
				e = 0,
				h = 0,
				g = 0,
				c = 0,
				b = 0,
				e = 0,
				b = 0
			};
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x0004B5A4 File Offset: 0x000497A4
		public static JNSBI.h a(Rectangle A_0)
		{
			JNSBI.h result;
			result.a = A_0.Left;
			result.b = A_0.Top;
			result.d = A_0.Bottom;
			result.c = A_0.Right;
			return result;
		}

		// Token: 0x06000CF2 RID: 3314
		[DllImport("Gdi32.dll", EntryPoint = "SelectObject")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1);

		// Token: 0x06000CF3 RID: 3315
		[DllImport("Gdi32.dll", EntryPoint = "DeleteObject")]
		public static extern IntPtr a(IntPtr A_0);

		// Token: 0x06000CF4 RID: 3316
		[DllImport("Gdi32.dll", EntryPoint = "SelectClipRgn")]
		public static extern int a(IntPtr A_0, IntPtr A_1);

		// Token: 0x06000CF5 RID: 3317
		[DllImport("Gdi32.dll", EntryPoint = "PatBlt")]
		public static extern bool a(IntPtr A_0, int A_1, int A_2, int A_3, int A_4, uint A_5);

		// Token: 0x06000CF6 RID: 3318
		[DllImport("Gdi32.dll", EntryPoint = "GetClipBox")]
		public static extern int a(IntPtr A_0, ref JNSBI.h A_1);

		// Token: 0x06000CF7 RID: 3319
		[DllImport("Gdi32.dll", EntryPoint = "CreateBrushIndirect")]
		public static extern IntPtr a(ref JNSBI.e A_0);

		// Token: 0x06000CF8 RID: 3320
		[DllImport("Gdi32.dll", EntryPoint = "CombineRgn")]
		public static extern int a(IntPtr A_0, IntPtr A_1, IntPtr A_2, int A_3);

		// Token: 0x06000CF9 RID: 3321
		[DllImport("Gdi32.dll", EntryPoint = "CreateRectRgnIndirect")]
		public static extern IntPtr a(ref JNSBI.h A_0);

		// Token: 0x06000CFA RID: 3322
		[DllImport("User32.dll", EntryPoint = "BringWindowToTop")]
		public static extern bool a(IntPtr A_0);

		// Token: 0x06000CFB RID: 3323
		[DllImport("User32.dll", EntryPoint = "SetWindowPos")]
		public static extern int a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, int A_4, int A_5, uint A_6);

		// Token: 0x06000CFC RID: 3324
		[DllImport("User32.dll", EntryPoint = "SendMessage")]
		public static extern uint a(IntPtr A_0, int A_1, uint A_2, uint A_3);

		// Token: 0x06000CFD RID: 3325
		[DllImport("User32.dll", EntryPoint = "PostMessage")]
		public static extern uint b(IntPtr A_0, int A_1, uint A_2, uint A_3);

		// Token: 0x06000CFE RID: 3326
		[DllImport("User32.dll", EntryPoint = "SendMessage")]
		public static extern IntPtr a(IntPtr A_0, int A_1, IntPtr A_2, IntPtr A_3);

		// Token: 0x06000CFF RID: 3327
		[DllImport("User32", EntryPoint = "SetWindowPos")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, int A_4, int A_5, int A_6);

		// Token: 0x06000D00 RID: 3328
		[DllImport("User32.dll", EntryPoint = "GetDC")]
		public static extern IntPtr b(IntPtr A_0);

		// Token: 0x06000D01 RID: 3329
		[DllImport("gdi32.dll", EntryPoint = "GetDeviceCaps")]
		public static extern IntPtr a(IntPtr A_0, int A_1);

		// Token: 0x06000D02 RID: 3330
		[DllImport("User32", EntryPoint = "ReleaseDC")]
		public static extern int b(IntPtr A_0, IntPtr A_1);

		// Token: 0x06000D03 RID: 3331
		[DllImport("User32.dll", EntryPoint = "ShowWindow")]
		public static extern int a(IntPtr A_0, int A_1);

		// Token: 0x06000D04 RID: 3332
		[DllImport("Gdi32", EntryPoint = "DeleteDC")]
		public static extern bool b(IntPtr A_0);

		// Token: 0x06000D05 RID: 3333
		[DllImport("Gdi32", EntryPoint = "BitBlt")]
		public static extern bool a(IntPtr A_0, int A_1, int A_2, int A_3, int A_4, IntPtr A_5, int A_6, int A_7, int A_8);

		// Token: 0x06000D06 RID: 3334
		[DllImport("User32", EntryPoint = "GetWindowRect")]
		public static extern bool a(IntPtr A_0, ref JNSBI.h A_1);

		// Token: 0x06000D07 RID: 3335
		[DllImport("User32", EntryPoint = "SetParent")]
		public static extern IntPtr b(IntPtr A_0, IntPtr A_1);

		// Token: 0x06000D08 RID: 3336
		[DllImport("User32.dll", EntryPoint = "ShowCaret")]
		public static extern bool c(IntPtr A_0);

		// Token: 0x06000D09 RID: 3337
		[DllImport("User32.dll", EntryPoint = "LoadCursor")]
		internal static extern IntPtr a(IntPtr A_0, uint A_1);

		// Token: 0x06000D0A RID: 3338
		[DllImport("Gdi32.dll", EntryPoint = "CreateCompatibleDC")]
		public static extern IntPtr c(IntPtr A_0);

		// Token: 0x06000D0B RID: 3339
		[DllImport("User32.dll", EntryPoint = "SetCursor")]
		public static extern IntPtr d(IntPtr A_0);

		// Token: 0x06000D0C RID: 3340
		[DllImport("User32.dll", EntryPoint = "HideCaret")]
		public static extern bool d(IntPtr A_0);

		// Token: 0x06000D0D RID: 3341
		[DllImport("User32.dll", EntryPoint = "GetCaretPos")]
		public static extern bool a(ref JNSBI.j A_0);

		// Token: 0x06000D0E RID: 3342
		[DllImport("User32.dll", EntryPoint = "PeekMessage")]
		public static extern bool a(ref JNSBI.b A_0, int A_1, uint A_2, uint A_3, uint A_4);

		// Token: 0x06000D0F RID: 3343
		[DllImport("User32.dll", EntryPoint = "TranslateMessage")]
		public static extern bool a(ref JNSBI.b A_0);

		// Token: 0x06000D10 RID: 3344
		[DllImport("User32.dll", EntryPoint = "IsDialogMessage")]
		public static extern bool a(IntPtr A_0, ref JNSBI.b A_1);

		// Token: 0x06000D11 RID: 3345
		[DllImport("User32.dll", EntryPoint = "DispatchMessage")]
		public static extern bool b(ref JNSBI.b A_0);

		// Token: 0x06000D12 RID: 3346
		[DllImport("User32.dll", EntryPoint = "GetMessage")]
		public static extern bool a(ref JNSBI.b A_0, IntPtr A_1, uint A_2, uint A_3);

		// Token: 0x06000D13 RID: 3347
		[DllImport("User32.dll", EntryPoint = "WaitMessage")]
		public static extern bool a();

		// Token: 0x06000D14 RID: 3348
		[DllImport("User32.dll", EntryPoint = "BeginPaint")]
		public static extern IntPtr a(IntPtr A_0, ref JNSBI.g A_1);

		// Token: 0x06000D15 RID: 3349
		[DllImport("User32.dll", EntryPoint = "EndPaint")]
		public static extern bool a(IntPtr A_0, ref JNSBI.g A_1);

		// Token: 0x06000D16 RID: 3350
		[DllImport("User32.dll", EntryPoint = "UpdateLayeredWindow")]
		public static extern bool a(IntPtr A_0, IntPtr A_1, ref JNSBI.j A_2, ref JNSBI.a A_3, IntPtr A_4, ref JNSBI.j A_5, int A_6, ref JNSBI.f A_7, int A_8);

		// Token: 0x06000D17 RID: 3351
		[DllImport("User32.dll", EntryPoint = "UpdateWindow")]
		public static extern bool e(IntPtr A_0);

		// Token: 0x06000D18 RID: 3352
		[DllImport("User32.dll", EntryPoint = "GetDesktopWindow")]
		public static extern IntPtr a();

		// Token: 0x06000D19 RID: 3353
		[DllImport("User32.dll", EntryPoint = "RedrawWindow")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, IntPtr A_2, int A_3);

		// Token: 0x06000D1A RID: 3354
		[DllImport("User32.dll", EntryPoint = "SystemParametersInfo")]
		public static extern bool a(uint A_0, uint A_1, ref IntPtr A_2, uint A_3);

		// Token: 0x06000D1B RID: 3355
		[DllImport("User32.dll", EntryPoint = "AnimateWindow")]
		public static extern bool a(IntPtr A_0, uint A_1, uint A_2);

		// Token: 0x06000D1C RID: 3356
		[DllImport("User32.dll", EntryPoint = "IsChild")]
		public static extern bool a(IntPtr A_0, IntPtr A_1);

		// Token: 0x06000D1D RID: 3357
		[DllImport("User32.dll", EntryPoint = "IsWindow")]
		public static extern bool f(IntPtr A_0);

		// Token: 0x06000D1E RID: 3358
		[DllImport("User32.dll", EntryPoint = "GetActiveWindow")]
		public static extern IntPtr b();

		// Token: 0x06000D1F RID: 3359
		[DllImport("User32.dll", EntryPoint = "SetActiveWindow")]
		public static extern IntPtr e(IntPtr A_0);

		// Token: 0x06000D20 RID: 3360
		[DllImport("User32.dll", EntryPoint = "SetForegroundWindow")]
		public static extern IntPtr f(IntPtr A_0);

		// Token: 0x06000D21 RID: 3361
		[DllImport("User32.dll", EntryPoint = "ReleaseCapture")]
		public static extern bool b();

		// Token: 0x06000D22 RID: 3362
		[DllImport("User32.dll", EntryPoint = "WindowFromPoint")]
		public static extern IntPtr a(JNSBI.j A_0);

		// Token: 0x06000D23 RID: 3363
		[DllImport("User32.dll", EntryPoint = "GetKeyboardState")]
		public static extern bool a(byte[] A_0);

		// Token: 0x06000D24 RID: 3364
		[DllImport("uxtheme.dll", EntryPoint = "IsAppThemed")]
		public static extern bool c();

		// Token: 0x06000D25 RID: 3365
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeAppProperties")]
		public static extern int a();

		// Token: 0x06000D26 RID: 3366
		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode, EntryPoint = "OpenThemeData", ExactSpelling = true)]
		public static extern IntPtr a(IntPtr A_0, string A_1);

		// Token: 0x06000D27 RID: 3367
		[DllImport("uxtheme.dll", EntryPoint = "CloseThemeData")]
		public static extern IntPtr a(ref IntPtr A_0);

		// Token: 0x06000D28 RID: 3368
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeParentBackground")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, ref JNSBI.h A_2);

		// Token: 0x06000D29 RID: 3369
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeBackground")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSBI.i A_4, JNSBI.i A_5);

		// Token: 0x06000D2A RID: 3370
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeText")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, string A_4, int A_5, int A_6, int A_7, JNSBI.i A_8);

		// Token: 0x06000D2B RID: 3371
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeEdge")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSBI.i A_4, int A_5, int A_6, JNSBI.i A_7);

		// Token: 0x06000D2C RID: 3372
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeBackgroundContentRect")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSBI.h A_4, JNSBI.h A_5);

		// Token: 0x06000D2D RID: 3373
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeColor")]
		public static extern IntPtr a(IntPtr A_0, int A_1, int A_2, int A_3, ref int A_4);

		// Token: 0x06000D2E RID: 3374
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeSysColor")]
		public static extern int b(IntPtr A_0, int A_1);

		// Token: 0x06000D2F RID: 3375
		[DllImport("uxtheme.dll", EntryPoint = "IsThemeActive")]
		public static extern bool d();

		// Token: 0x06000D30 RID: 3376
		[DllImport("user32.dll", EntryPoint = "GetIconInfo")]
		public static extern bool a(IntPtr A_0, out JNSBI.c A_1);

		// Token: 0x06000D31 RID: 3377
		[DllImport("User32.dll", EntryPoint = "SetWindowLong")]
		public static extern IntPtr a(IntPtr A_0, int A_1, JNSBI.k A_2);

		// Token: 0x06000D32 RID: 3378
		[DllImport("User32.dll", EntryPoint = "SetWindowLong")]
		public static extern IntPtr a(IntPtr A_0, int A_1, IntPtr A_2);

		// Token: 0x06000D33 RID: 3379
		[DllImport("User32.dll", EntryPoint = "SetWindowLong")]
		public static extern IntPtr a(IntPtr A_0, int A_1, int A_2);

		// Token: 0x06000D34 RID: 3380
		[DllImport("User32.dll", EntryPoint = "CallWindowProc")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, IntPtr A_3, IntPtr A_4);

		// Token: 0x06000D35 RID: 3381
		[DllImport("user32.dll", EntryPoint = "GetWindowLong")]
		public static extern int c(IntPtr A_0, int A_1);

		// Token: 0x06000D36 RID: 3382
		[DllImport("user32.dll", EntryPoint = "GetWindowDC")]
		public static extern IntPtr g(IntPtr A_0);

		// Token: 0x06000D37 RID: 3383
		[DllImport("user32.dll", EntryPoint = "RedrawWindow")]
		public static extern IntPtr a(IntPtr A_0, ref JNSBI.h A_1, IntPtr A_2, int A_3);

		// Token: 0x06000D38 RID: 3384
		[DllImport("user32.dll", EntryPoint = "GET_WHEEL_DELTA_WPARAM")]
		public static extern IntPtr h(IntPtr A_0);

		// Token: 0x06000D39 RID: 3385
		[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SetPropW", ExactSpelling = true)]
		internal static extern IntPtr a(IntPtr A_0, string A_1, IntPtr A_2);

		// Token: 0x06000D3A RID: 3386
		[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "GetPropW", ExactSpelling = true)]
		internal static extern IntPtr b(IntPtr A_0, string A_1);

		// Token: 0x06000D3B RID: 3387
		[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "RemovePropW", ExactSpelling = true)]
		internal static extern IntPtr c(IntPtr A_0, string A_1);

		// Token: 0x040003D4 RID: 980
		internal const int _Deleted;

		// Token: 0x040003D5 RID: 981
		internal const int $FD$65B;

		// Token: 0x040003D6 RID: 982
		internal const int $FD$65C;

		// Token: 0x040003D7 RID: 983
		internal const int $FD$65D;

		// Token: 0x040003D8 RID: 984
		internal const int $FD$65E;

		// Token: 0x040003D9 RID: 985
		internal const int $FD$65F;

		// Token: 0x040003DA RID: 986
		internal const int $FD$660;

		// Token: 0x040003DB RID: 987
		internal const int $FD$661;

		// Token: 0x040003DC RID: 988
		internal const int $FD$662;

		// Token: 0x040003DD RID: 989
		internal const int $FD$663;

		// Token: 0x040003DE RID: 990
		internal const int $FD$664;

		// Token: 0x040003DF RID: 991
		internal const int $FD$665;

		// Token: 0x040003E0 RID: 992
		internal const byte _Deleted;

		// Token: 0x040003E1 RID: 993
		internal const byte $FD$667;

		// Token: 0x040003E2 RID: 994
		internal const int $FD$668;

		// Token: 0x040003E3 RID: 995
		internal const int $FD$669;

		// Token: 0x040003E4 RID: 996
		internal const int $FD$66A;

		// Token: 0x040003E5 RID: 997
		internal const int $FD$66B;

		// Token: 0x040003E6 RID: 998
		internal const int $FD$66C;

		// Token: 0x040003E7 RID: 999
		internal const uint _Deleted;

		// Token: 0x040003E8 RID: 1000
		internal const uint $FD$66E;

		// Token: 0x040003E9 RID: 1001
		internal const uint $FD$66F;

		// Token: 0x040003EA RID: 1002
		internal const uint $FD$670;

		// Token: 0x040003EB RID: 1003
		internal const uint $FD$671;

		// Token: 0x040003EC RID: 1004
		internal const uint $FD$672;

		// Token: 0x040003ED RID: 1005
		internal const uint $FD$673;

		// Token: 0x040003EE RID: 1006
		internal const int $FD$674;

		// Token: 0x040003EF RID: 1007
		internal const int $FD$675;

		// Token: 0x040003F0 RID: 1008
		internal const int $FD$676;

		// Token: 0x040003F1 RID: 1009
		internal const int $FD$677;

		// Token: 0x040003F2 RID: 1010
		internal const int $FD$678;

		// Token: 0x040003F3 RID: 1011
		internal const int $FD$679;

		// Token: 0x040003F4 RID: 1012
		internal const int $FD$67A;

		// Token: 0x040003F5 RID: 1013
		internal const int $FD$67B;

		// Token: 0x040003F6 RID: 1014
		internal const int $FD$67C;

		// Token: 0x040003F7 RID: 1015
		internal const int $FD$67D;

		// Token: 0x040003F8 RID: 1016
		internal const int $FD$67E;

		// Token: 0x040003F9 RID: 1017
		internal const int $FD$67F;

		// Token: 0x040003FA RID: 1018
		internal const int $FD$680;

		// Token: 0x040003FB RID: 1019
		internal const int $FD$681;

		// Token: 0x040003FC RID: 1020
		internal const int $FD$682;

		// Token: 0x040003FD RID: 1021
		internal const int $FD$683;

		// Token: 0x040003FE RID: 1022
		internal const int $FD$684;

		// Token: 0x040003FF RID: 1023
		internal const int $FD$685;

		// Token: 0x04000400 RID: 1024
		internal const int $FD$686;

		// Token: 0x04000401 RID: 1025
		internal const int $FD$687;

		// Token: 0x04000402 RID: 1026
		internal const int $FD$688;

		// Token: 0x04000403 RID: 1027
		internal const int $FD$689;

		// Token: 0x04000404 RID: 1028
		internal const int $FD$68A;

		// Token: 0x04000405 RID: 1029
		internal const int $FD$68B;

		// Token: 0x04000406 RID: 1030
		internal const int $FD$68C;

		// Token: 0x04000407 RID: 1031
		internal const int $FD$68D;

		// Token: 0x04000408 RID: 1032
		internal const int $FD$68E;

		// Token: 0x04000409 RID: 1033
		internal const int $FD$68F;

		// Token: 0x0400040A RID: 1034
		internal const int $FD$690;

		// Token: 0x0400040B RID: 1035
		internal const int $FD$691;

		// Token: 0x0400040C RID: 1036
		internal const int $FD$692;

		// Token: 0x0400040D RID: 1037
		internal const int $FD$693;

		// Token: 0x0400040E RID: 1038
		internal const int $FD$694;

		// Token: 0x0400040F RID: 1039
		internal const int $FD$695;

		// Token: 0x04000410 RID: 1040
		internal const int $FD$696;

		// Token: 0x04000411 RID: 1041
		internal const int $FD$697;

		// Token: 0x04000412 RID: 1042
		internal const int $FD$698;

		// Token: 0x04000413 RID: 1043
		internal const int $FD$699;

		// Token: 0x04000414 RID: 1044
		internal const int $FD$69A;

		// Token: 0x04000415 RID: 1045
		internal const int $FD$69B;

		// Token: 0x04000416 RID: 1046
		internal const int $FD$69C;

		// Token: 0x04000417 RID: 1047
		internal const int $FD$69D;

		// Token: 0x04000418 RID: 1048
		internal const int $FD$69E;

		// Token: 0x04000419 RID: 1049
		internal const int $FD$69F;

		// Token: 0x0400041A RID: 1050
		internal const int $FD$6A0;

		// Token: 0x0400041B RID: 1051
		internal const int $FD$6A1;

		// Token: 0x0400041C RID: 1052
		internal const int $FD$6A2;

		// Token: 0x0400041D RID: 1053
		internal const int $FD$6A3;

		// Token: 0x0400041E RID: 1054
		internal const int $FD$6A4;

		// Token: 0x0400041F RID: 1055
		internal const int $FD$6A5;

		// Token: 0x04000420 RID: 1056
		internal const int $FD$6A6;

		// Token: 0x04000421 RID: 1057
		internal const int $FD$6A7;

		// Token: 0x04000422 RID: 1058
		internal const int $FD$6A8;

		// Token: 0x04000423 RID: 1059
		internal const int $FD$6A9;

		// Token: 0x04000424 RID: 1060
		internal const int $FD$6AA;

		// Token: 0x04000425 RID: 1061
		internal const int $FD$6AB;

		// Token: 0x04000426 RID: 1062
		internal const int $FD$6AC;

		// Token: 0x04000427 RID: 1063
		internal const int $FD$6AD;

		// Token: 0x04000428 RID: 1064
		internal const int $FD$6AE;

		// Token: 0x04000429 RID: 1065
		internal const int $FD$6AF;

		// Token: 0x0400042A RID: 1066
		internal const int $FD$6B0;

		// Token: 0x0400042B RID: 1067
		internal const int $FD$6B1;

		// Token: 0x0400042C RID: 1068
		internal const int $FD$6B2;

		// Token: 0x0400042D RID: 1069
		internal const int $FD$6B3;

		// Token: 0x0400042E RID: 1070
		internal const int $FD$6B4;

		// Token: 0x0400042F RID: 1071
		internal const int $FD$6B5;

		// Token: 0x04000430 RID: 1072
		internal const int $FD$6B6;

		// Token: 0x04000431 RID: 1073
		internal const int $FD$6B7;

		// Token: 0x04000432 RID: 1074
		internal const int $FD$6B8;

		// Token: 0x04000433 RID: 1075
		internal const int $FD$6B9;

		// Token: 0x04000434 RID: 1076
		internal const int $FD$6BA;

		// Token: 0x04000435 RID: 1077
		internal const int $FD$6BB;

		// Token: 0x04000436 RID: 1078
		internal const int $FD$6BC;

		// Token: 0x04000437 RID: 1079
		internal const int $FD$6BD;

		// Token: 0x04000438 RID: 1080
		internal const int $FD$6BE;

		// Token: 0x04000439 RID: 1081
		internal const int $FD$6BF;

		// Token: 0x0400043A RID: 1082
		internal const int $FD$6C0;

		// Token: 0x0400043B RID: 1083
		internal const int $FD$6C1;

		// Token: 0x0400043C RID: 1084
		internal const int $FD$6C2;

		// Token: 0x0400043D RID: 1085
		internal const int $FD$6C3;

		// Token: 0x0400043E RID: 1086
		internal const int $FD$6C4;

		// Token: 0x0400043F RID: 1087
		internal const int $FD$6C5;

		// Token: 0x04000440 RID: 1088
		internal const int $FD$6C6;

		// Token: 0x04000441 RID: 1089
		internal const int $FD$6C7;

		// Token: 0x04000442 RID: 1090
		internal const int $FD$6C8;

		// Token: 0x04000443 RID: 1091
		internal const int $FD$6C9;

		// Token: 0x04000444 RID: 1092
		internal const int $FD$6CA;

		// Token: 0x04000445 RID: 1093
		internal const int $FD$6CB;

		// Token: 0x04000446 RID: 1094
		internal const int $FD$6CC;

		// Token: 0x04000447 RID: 1095
		internal const int $FD$6CD;

		// Token: 0x04000448 RID: 1096
		internal const int $FD$6CE;

		// Token: 0x04000449 RID: 1097
		internal const int $FD$6CF;

		// Token: 0x0400044A RID: 1098
		internal const int $FD$6D0;

		// Token: 0x0400044B RID: 1099
		internal const int $FD$6D1;

		// Token: 0x0400044C RID: 1100
		internal const int $FD$6D2;

		// Token: 0x0400044D RID: 1101
		internal const int $FD$6D3;

		// Token: 0x0400044E RID: 1102
		internal const int $FD$6D4;

		// Token: 0x0400044F RID: 1103
		internal const int $FD$6D5;

		// Token: 0x04000450 RID: 1104
		internal const int $FD$6D6;

		// Token: 0x04000451 RID: 1105
		internal const int $FD$6D7;

		// Token: 0x04000452 RID: 1106
		internal const int $FD$6D8;

		// Token: 0x04000453 RID: 1107
		internal const int $FD$6D9;

		// Token: 0x04000454 RID: 1108
		internal const int $FD$6DA;

		// Token: 0x04000455 RID: 1109
		internal const int $FD$6DB;

		// Token: 0x04000456 RID: 1110
		internal const int $FD$6DC;

		// Token: 0x04000457 RID: 1111
		internal const int $FD$6DD;

		// Token: 0x04000458 RID: 1112
		internal const int $FD$6DE;

		// Token: 0x04000459 RID: 1113
		internal const int $FD$6DF;

		// Token: 0x0400045A RID: 1114
		internal const int $FD$6E0;

		// Token: 0x0400045B RID: 1115
		internal const int $FD$6E1;

		// Token: 0x0400045C RID: 1116
		internal const int $FD$6E2;

		// Token: 0x0400045D RID: 1117
		internal const int $FD$6E3;

		// Token: 0x0400045E RID: 1118
		internal const int $FD$6E4;

		// Token: 0x0400045F RID: 1119
		internal const int $FD$6E5;

		// Token: 0x04000460 RID: 1120
		internal const int $FD$6E6;

		// Token: 0x04000461 RID: 1121
		internal const int $FD$6E7;

		// Token: 0x04000462 RID: 1122
		internal const int $FD$6E8;

		// Token: 0x04000463 RID: 1123
		internal const int $FD$6E9;

		// Token: 0x04000464 RID: 1124
		internal const int $FD$6EA;

		// Token: 0x04000465 RID: 1125
		internal const int $FD$6EB;

		// Token: 0x04000466 RID: 1126
		internal const int $FD$6EC;

		// Token: 0x04000467 RID: 1127
		internal const int $FD$6ED;

		// Token: 0x04000468 RID: 1128
		internal const int $FD$6EE;

		// Token: 0x04000469 RID: 1129
		internal const int $FD$6EF;

		// Token: 0x0400046A RID: 1130
		internal const int $FD$6F0;

		// Token: 0x0400046B RID: 1131
		internal const int $FD$6F1;

		// Token: 0x0400046C RID: 1132
		internal const int $FD$6F2;

		// Token: 0x0400046D RID: 1133
		internal const int $FD$6F3;

		// Token: 0x0400046E RID: 1134
		internal const int $FD$6F4;

		// Token: 0x0400046F RID: 1135
		internal const int $FD$6F5;

		// Token: 0x04000470 RID: 1136
		internal const int $FD$6F6;

		// Token: 0x04000471 RID: 1137
		internal const int $FD$6F7;

		// Token: 0x04000472 RID: 1138
		internal const int $FD$6F8;

		// Token: 0x04000473 RID: 1139
		internal const int $FD$6F9;

		// Token: 0x04000474 RID: 1140
		internal const int $FD$6FA;

		// Token: 0x04000475 RID: 1141
		internal const int $FD$6FB;

		// Token: 0x04000476 RID: 1142
		internal const int $FD$6FC;

		// Token: 0x04000477 RID: 1143
		internal const int $FD$6FD;

		// Token: 0x04000478 RID: 1144
		internal const int $FD$6FE;

		// Token: 0x04000479 RID: 1145
		internal const int $FD$6FF;

		// Token: 0x0400047A RID: 1146
		internal const int $FD$700;

		// Token: 0x0400047B RID: 1147
		internal const int $FD$701;

		// Token: 0x0400047C RID: 1148
		internal const int $FD$702;

		// Token: 0x0400047D RID: 1149
		internal const int $FD$703;

		// Token: 0x0400047E RID: 1150
		internal const int $FD$704;

		// Token: 0x0400047F RID: 1151
		internal const int $FD$705;

		// Token: 0x04000480 RID: 1152
		internal const int $FD$706;

		// Token: 0x04000481 RID: 1153
		internal const int $FD$707;

		// Token: 0x04000482 RID: 1154
		internal const int $FD$708;

		// Token: 0x04000483 RID: 1155
		internal const int $FD$709;

		// Token: 0x04000484 RID: 1156
		internal const int $FD$70A;

		// Token: 0x04000485 RID: 1157
		internal const int $FD$70B;

		// Token: 0x04000486 RID: 1158
		internal const int $FD$70C;

		// Token: 0x04000487 RID: 1159
		internal const int $FD$70D;

		// Token: 0x04000488 RID: 1160
		internal const int $FD$70E;

		// Token: 0x04000489 RID: 1161
		internal const int $FD$70F;

		// Token: 0x0400048A RID: 1162
		internal const int $FD$710;

		// Token: 0x0400048B RID: 1163
		internal const int $FD$711;

		// Token: 0x0400048C RID: 1164
		internal const int $FD$712;

		// Token: 0x0400048D RID: 1165
		internal const int $FD$713;

		// Token: 0x0400048E RID: 1166
		internal const int $FD$714;

		// Token: 0x0400048F RID: 1167
		internal const int $FD$715;

		// Token: 0x04000490 RID: 1168
		internal const int $FD$716;

		// Token: 0x04000491 RID: 1169
		internal const int $FD$717;

		// Token: 0x04000492 RID: 1170
		internal const int $FD$718;

		// Token: 0x04000493 RID: 1171
		internal const int $FD$719;

		// Token: 0x04000494 RID: 1172
		internal const int $FD$71A;

		// Token: 0x04000495 RID: 1173
		internal const int $FD$71B;

		// Token: 0x04000496 RID: 1174
		internal const int $FD$71C;

		// Token: 0x04000497 RID: 1175
		internal const int $FD$71D;

		// Token: 0x04000498 RID: 1176
		internal const int $FD$71E;

		// Token: 0x04000499 RID: 1177
		internal const uint $FD$71F;

		// Token: 0x0400049A RID: 1178
		internal const uint $FD$720;

		// Token: 0x0400049B RID: 1179
		internal const uint $FD$721;

		// Token: 0x0400049C RID: 1180
		internal const uint $FD$722;

		// Token: 0x0400049D RID: 1181
		internal const uint $FD$723;

		// Token: 0x0400049E RID: 1182
		internal const uint $FD$724;

		// Token: 0x0400049F RID: 1183
		internal const uint $FD$725;

		// Token: 0x040004A0 RID: 1184
		internal const int $FD$726;

		// Token: 0x040004A1 RID: 1185
		internal const int $FD$727;

		// Token: 0x040004A2 RID: 1186
		internal const int $FD$728;

		// Token: 0x040004A3 RID: 1187
		internal const int $FD$729;

		// Token: 0x040004A4 RID: 1188
		internal const int $FD$72A;

		// Token: 0x040004A5 RID: 1189
		internal const uint $FD$72B;

		// Token: 0x040004A6 RID: 1190
		internal const uint $FD$72C;

		// Token: 0x040004A7 RID: 1191
		internal const uint $FD$72D;

		// Token: 0x040004A8 RID: 1192
		internal const uint $FD$72E;

		// Token: 0x040004A9 RID: 1193
		internal const uint $FD$72F;

		// Token: 0x040004AA RID: 1194
		internal const uint $FD$730;

		// Token: 0x040004AB RID: 1195
		internal const uint $FD$731;

		// Token: 0x040004AC RID: 1196
		internal const uint $FD$732;

		// Token: 0x0200009C RID: 156
		internal struct h
		{
			// Token: 0x040006CC RID: 1740
			public int a;

			// Token: 0x040006CD RID: 1741
			public int b;

			// Token: 0x040006CE RID: 1742
			public int c;

			// Token: 0x040006CF RID: 1743
			public int d;
		}

		// Token: 0x020000C0 RID: 192
		internal struct b
		{
			// Token: 0x040008EC RID: 2284
			public IntPtr a;

			// Token: 0x040008ED RID: 2285
			public int a;

			// Token: 0x040008EE RID: 2286
			public IntPtr b;

			// Token: 0x040008EF RID: 2287
			public IntPtr c;

			// Token: 0x040008F0 RID: 2288
			public int b;

			// Token: 0x040008F1 RID: 2289
			public int c;

			// Token: 0x040008F2 RID: 2290
			public int d;
		}

		// Token: 0x020000C1 RID: 193
		internal struct j
		{
			// Token: 0x040008F3 RID: 2291
			public int a;

			// Token: 0x040008F4 RID: 2292
			public int b;
		}

		// Token: 0x02000102 RID: 258
		// (Invoke) Token: 0x06001A64 RID: 6756
		internal delegate IntPtr k(IntPtr hwnd, int Msg, IntPtr wParam, IntPtr lParam);

		// Token: 0x02000128 RID: 296
		internal struct a
		{
			// Token: 0x04000BDA RID: 3034
			public int a;

			// Token: 0x04000BDB RID: 3035
			public int b;
		}

		// Token: 0x02000129 RID: 297
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct f
		{
			// Token: 0x04000BDC RID: 3036
			public byte a;

			// Token: 0x04000BDD RID: 3037
			public byte b;

			// Token: 0x04000BDE RID: 3038
			public byte c;

			// Token: 0x04000BDF RID: 3039
			public byte d;
		}

		// Token: 0x0200012A RID: 298
		internal struct g
		{
			// Token: 0x04000BE0 RID: 3040
			public IntPtr a;

			// Token: 0x04000BE1 RID: 3041
			public int a;

			// Token: 0x04000BE2 RID: 3042
			public Rectangle a;

			// Token: 0x04000BE3 RID: 3043
			public int b;

			// Token: 0x04000BE4 RID: 3044
			public int c;

			// Token: 0x04000BE5 RID: 3045
			public int d;

			// Token: 0x04000BE6 RID: 3046
			public int e;

			// Token: 0x04000BE7 RID: 3047
			public int f;

			// Token: 0x04000BE8 RID: 3048
			public int g;

			// Token: 0x04000BE9 RID: 3049
			public int h;

			// Token: 0x04000BEA RID: 3050
			public int i;

			// Token: 0x04000BEB RID: 3051
			public int j;

			// Token: 0x04000BEC RID: 3052
			public int k;
		}

		// Token: 0x0200014A RID: 330
		[StructLayout(LayoutKind.Sequential)]
		internal class i
		{
			// Token: 0x06001D13 RID: 7443 RVA: 0x000B7DFE File Offset: 0x000B5FFE
			internal static JNSBI.i a(Rectangle A_0)
			{
				return new JNSBI.i(A_0.Left, A_0.Top, A_0.Right, A_0.Bottom);
			}

			// Token: 0x06001D14 RID: 7444 RVA: 0x000B7E21 File Offset: 0x000B6021
			internal i(int left, int top, int right, int bottom)
			{
				this.a = left;
				this.b = top;
				this.c = right;
				this.d = bottom;
			}

			// Token: 0x04000C56 RID: 3158
			public int a;

			// Token: 0x04000C57 RID: 3159
			public int b;

			// Token: 0x04000C58 RID: 3160
			public int c;

			// Token: 0x04000C59 RID: 3161
			public int d;
		}

		// Token: 0x02000152 RID: 338
		public struct c
		{
			// Token: 0x04000C73 RID: 3187
			public bool a;

			// Token: 0x04000C74 RID: 3188
			public int a;

			// Token: 0x04000C75 RID: 3189
			public int b;

			// Token: 0x04000C76 RID: 3190
			public IntPtr a;

			// Token: 0x04000C77 RID: 3191
			public IntPtr b;
		}

		// Token: 0x02000153 RID: 339
		public struct e
		{
			// Token: 0x04000C78 RID: 3192
			public uint a;

			// Token: 0x04000C79 RID: 3193
			public uint b;

			// Token: 0x04000C7A RID: 3194
			public IntPtr a;
		}

		// Token: 0x02000159 RID: 345
		[StructLayout(LayoutKind.Sequential)]
		internal class d
		{
			// Token: 0x04000C87 RID: 3207
			public int a;

			// Token: 0x04000C88 RID: 3208
			public int b;

			// Token: 0x04000C89 RID: 3209
			public int c;

			// Token: 0x04000C8A RID: 3210
			public int d;

			// Token: 0x04000C8B RID: 3211
			public int e;

			// Token: 0x04000C8C RID: 3212
			public byte a;

			// Token: 0x04000C8D RID: 3213
			public byte b;

			// Token: 0x04000C8E RID: 3214
			public byte c;

			// Token: 0x04000C8F RID: 3215
			public byte d;

			// Token: 0x04000C90 RID: 3216
			public byte e;

			// Token: 0x04000C91 RID: 3217
			public byte f;

			// Token: 0x04000C92 RID: 3218
			public byte g;

			// Token: 0x04000C93 RID: 3219
			public byte h;

			// Token: 0x04000C94 RID: 3220
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
			public string a;
		}
	}
}
