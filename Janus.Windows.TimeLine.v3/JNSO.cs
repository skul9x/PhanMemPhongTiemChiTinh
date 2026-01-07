using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200003D RID: 61
	[SuppressUnmanagedCodeSecurity]
	internal class JNSO
	{
		// Token: 0x06000742 RID: 1858
		[DllImport("gdi32", EntryPoint = "DeleteDC")]
		public static extern bool a(IntPtr A_0);

		// Token: 0x06000743 RID: 1859
		[DllImport("gdi32", EntryPoint = "BitBlt")]
		public static extern bool a(IntPtr A_0, int A_1, int A_2, int A_3, int A_4, IntPtr A_5, int A_6, int A_7, int A_8);

		// Token: 0x06000744 RID: 1860
		[DllImport("user32", EntryPoint = "SetParent")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1);

		// Token: 0x06000745 RID: 1861
		[DllImport("user32", EntryPoint = "GetWindowDC")]
		public static extern IntPtr a(IntPtr A_0);

		// Token: 0x06000746 RID: 1862
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "BeginPaint")]
		public static extern IntPtr a(IntPtr A_0, ref JNSO.a A_1);

		// Token: 0x06000747 RID: 1863
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "EndPaint")]
		public static extern bool a(IntPtr A_0, ref JNSO.a A_1);

		// Token: 0x06000748 RID: 1864
		[DllImport("user32", EntryPoint = "GetDesktopWindow")]
		public static extern IntPtr a();

		// Token: 0x06000749 RID: 1865
		[DllImport("user32", EntryPoint = "ReleaseDC")]
		public static extern int a(IntPtr A_0, IntPtr A_1);

		// Token: 0x0600074A RID: 1866
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "GetDC")]
		public static extern IntPtr b(IntPtr A_0);

		// Token: 0x0600074B RID: 1867
		[DllImport("gdi32.dll", CharSet = CharSet.Auto, EntryPoint = "CreateCompatibleDC")]
		public static extern IntPtr c(IntPtr A_0);

		// Token: 0x0600074C RID: 1868
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "ShowWindow")]
		public static extern int a(IntPtr A_0, short A_1);

		// Token: 0x0600074D RID: 1869
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "ShowCaret")]
		public static extern bool b(IntPtr A_0);

		// Token: 0x0600074E RID: 1870
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "LoadCursor")]
		internal static extern IntPtr a(IntPtr A_0, uint A_1);

		// Token: 0x0600074F RID: 1871
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "SetCursor")]
		public static extern IntPtr d(IntPtr A_0);

		// Token: 0x06000750 RID: 1872
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "HideCaret")]
		public static extern bool c(IntPtr A_0);

		// Token: 0x06000751 RID: 1873
		[DllImport("User32.dll", CharSet = CharSet.Auto, EntryPoint = "UpdateLayeredWindow")]
		public static extern bool a(IntPtr A_0, IntPtr A_1, ref JNSO.g A_2, ref JNSO.f A_3, IntPtr A_4, ref JNSO.g A_5, int A_6, ref JNSO.b A_7, int A_8);

		// Token: 0x06000752 RID: 1874
		[DllImport("user32", EntryPoint = "SetWindowPos")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, int A_4, int A_5, int A_6);

		// Token: 0x06000753 RID: 1875
		[DllImport("user32", EntryPoint = "DrawFocusRect")]
		public static extern int a(IntPtr A_0, JNSO.d A_1);

		// Token: 0x06000754 RID: 1876
		[DllImport("user32", EntryPoint = "GetWindowRect")]
		public static extern int a(IntPtr A_0, ref JNSO.c A_1);

		// Token: 0x06000755 RID: 1877
		[DllImport("user32", EntryPoint = "SendMessage")]
		public static extern int a(IntPtr A_0, int A_1, IntPtr A_2, IntPtr A_3);

		// Token: 0x06000756 RID: 1878
		[DllImport("uxtheme.dll", EntryPoint = "IsAppThemed")]
		public static extern bool a();

		// Token: 0x06000757 RID: 1879
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeAppProperties")]
		public static extern int a();

		// Token: 0x06000758 RID: 1880
		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode, EntryPoint = "OpenThemeData", ExactSpelling = true)]
		public static extern IntPtr a(IntPtr A_0, string A_1);

		// Token: 0x06000759 RID: 1881
		[DllImport("uxtheme.dll", EntryPoint = "CloseThemeData")]
		public static extern IntPtr a(ref IntPtr A_0);

		// Token: 0x0600075A RID: 1882
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeBackground")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSO.d A_4, JNSO.d A_5);

		// Token: 0x0600075B RID: 1883
		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode, EntryPoint = "DrawThemeText")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, string A_4, int A_5, int A_6, int A_7, JNSO.d A_8);

		// Token: 0x0600075C RID: 1884
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeEdge")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSO.d A_4, int A_5, int A_6, JNSO.d A_7);

		// Token: 0x0600075D RID: 1885
		[DllImport("gdi32.dll", EntryPoint = "SelectObject")]
		public static extern IntPtr b(IntPtr A_0, IntPtr A_1);

		// Token: 0x0600075E RID: 1886
		[DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
		public static extern IntPtr e(IntPtr A_0);

		// Token: 0x0600075F RID: 1887
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeBackgroundContentRect")]
		public static extern IntPtr b(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSO.d A_4, JNSO.d A_5);

		// Token: 0x06000760 RID: 1888
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeIcon")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSO.d A_4, IntPtr A_5, int A_6);

		// Token: 0x06000761 RID: 1889
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeColor")]
		public static extern IntPtr a(IntPtr A_0, int A_1, int A_2, int A_3, ref int A_4);

		// Token: 0x06000762 RID: 1890
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeSysColor")]
		public static extern int a(IntPtr A_0, int A_1);

		// Token: 0x06000763 RID: 1891
		[DllImport("uxtheme.dll", EntryPoint = "IsThemeActive")]
		public static extern bool b();

		// Token: 0x040002FE RID: 766
		internal const uint _Deleted;

		// Token: 0x040002FF RID: 767
		internal const uint $FD$11A;

		// Token: 0x04000300 RID: 768
		internal const uint $FD$11B;

		// Token: 0x04000301 RID: 769
		internal const uint $FD$11C;

		// Token: 0x04000302 RID: 770
		internal const uint $FD$11D;

		// Token: 0x04000303 RID: 771
		internal const uint $FD$11E;

		// Token: 0x04000304 RID: 772
		internal const int _Deleted;

		// Token: 0x04000305 RID: 773
		internal const int $FD$120;

		// Token: 0x04000306 RID: 774
		internal const int $FD$121;

		// Token: 0x04000307 RID: 775
		internal const int $FD$122;

		// Token: 0x04000308 RID: 776
		internal const int $FD$123;

		// Token: 0x04000309 RID: 777
		internal const int $FD$124;

		// Token: 0x0400030A RID: 778
		internal const int $FD$125;

		// Token: 0x0400030B RID: 779
		internal const int $FD$126;

		// Token: 0x0400030C RID: 780
		internal const int $FD$127;

		// Token: 0x0400030D RID: 781
		internal const int $FD$128;

		// Token: 0x0400030E RID: 782
		internal const int $FD$129;

		// Token: 0x0400030F RID: 783
		internal const int $FD$12A;

		// Token: 0x04000310 RID: 784
		internal const int $FD$12B;

		// Token: 0x04000311 RID: 785
		internal const int $FD$12C;

		// Token: 0x04000312 RID: 786
		internal const uint $FD$12D;

		// Token: 0x04000313 RID: 787
		internal const uint $FD$12E;

		// Token: 0x04000314 RID: 788
		internal const uint $FD$12F;

		// Token: 0x04000315 RID: 789
		internal const uint $FD$130;

		// Token: 0x04000316 RID: 790
		internal const short _Deleted;

		// Token: 0x04000317 RID: 791
		internal const short $FD$132;

		// Token: 0x04000318 RID: 792
		internal const uint $FD$133;

		// Token: 0x04000319 RID: 793
		internal const int $FD$134;

		// Token: 0x0400031A RID: 794
		internal const byte _Deleted;

		// Token: 0x0400031B RID: 795
		internal const byte $FD$136;

		// Token: 0x0400031C RID: 796
		internal const int $FD$137;

		// Token: 0x02000077 RID: 119
		public struct a
		{
			// Token: 0x0400041E RID: 1054
			public IntPtr a;

			// Token: 0x0400041F RID: 1055
			public int a;

			// Token: 0x04000420 RID: 1056
			public Rectangle a;

			// Token: 0x04000421 RID: 1057
			public int b;

			// Token: 0x04000422 RID: 1058
			public int c;

			// Token: 0x04000423 RID: 1059
			public int d;

			// Token: 0x04000424 RID: 1060
			public int e;

			// Token: 0x04000425 RID: 1061
			public int f;

			// Token: 0x04000426 RID: 1062
			public int g;

			// Token: 0x04000427 RID: 1063
			public int h;

			// Token: 0x04000428 RID: 1064
			public int i;

			// Token: 0x04000429 RID: 1065
			public int j;

			// Token: 0x0400042A RID: 1066
			public int k;
		}

		// Token: 0x02000078 RID: 120
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		public struct b
		{
			// Token: 0x0400042B RID: 1067
			public byte a;

			// Token: 0x0400042C RID: 1068
			public byte b;

			// Token: 0x0400042D RID: 1069
			public byte c;

			// Token: 0x0400042E RID: 1070
			public byte d;
		}

		// Token: 0x02000079 RID: 121
		public struct c
		{
			// Token: 0x0400042F RID: 1071
			public int a;

			// Token: 0x04000430 RID: 1072
			public int b;

			// Token: 0x04000431 RID: 1073
			public int c;

			// Token: 0x04000432 RID: 1074
			public int d;
		}

		// Token: 0x0200007A RID: 122
		[StructLayout(LayoutKind.Sequential)]
		internal class d
		{
			// Token: 0x060009A0 RID: 2464 RVA: 0x000373CA File Offset: 0x000355CA
			internal static JNSO.d a(Rectangle A_0)
			{
				return new JNSO.d(A_0.Left, A_0.Top, A_0.Right, A_0.Bottom);
			}

			// Token: 0x060009A1 RID: 2465 RVA: 0x000373ED File Offset: 0x000355ED
			internal d(int left, int top, int right, int bottom)
			{
				this.a = left;
				this.b = top;
				this.c = right;
				this.d = bottom;
			}

			// Token: 0x060009A2 RID: 2466 RVA: 0x00037412 File Offset: 0x00035612
			internal d()
			{
			}

			// Token: 0x04000433 RID: 1075
			public int a;

			// Token: 0x04000434 RID: 1076
			public int b;

			// Token: 0x04000435 RID: 1077
			public int c;

			// Token: 0x04000436 RID: 1078
			public int d;
		}

		// Token: 0x0200007B RID: 123
		[StructLayout(LayoutKind.Sequential)]
		internal class e
		{
			// Token: 0x060009A3 RID: 2467 RVA: 0x0003741A File Offset: 0x0003561A
			public e(int x, int y)
			{
				this.a = x;
				this.b = y;
			}

			// Token: 0x04000437 RID: 1079
			public int a;

			// Token: 0x04000438 RID: 1080
			public int b;
		}

		// Token: 0x0200007C RID: 124
		public struct f
		{
			// Token: 0x04000439 RID: 1081
			public int a;

			// Token: 0x0400043A RID: 1082
			public int b;
		}

		// Token: 0x0200007D RID: 125
		public struct g
		{
			// Token: 0x0400043B RID: 1083
			public int a;

			// Token: 0x0400043C RID: 1084
			public int b;
		}
	}
}
