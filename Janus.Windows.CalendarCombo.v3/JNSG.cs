using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x0200002B RID: 43
	[SuppressUnmanagedCodeSecurity]
	internal class JNSG
	{
		// Token: 0x0600037E RID: 894
		[DllImport("user32", EntryPoint = "SetWindowPos")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, int A_4, int A_5, int A_6);

		// Token: 0x0600037F RID: 895
		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode, EntryPoint = "OpenThemeData", ExactSpelling = true)]
		public static extern IntPtr a(IntPtr A_0, string A_1);

		// Token: 0x06000380 RID: 896
		[DllImport("uxtheme.dll", EntryPoint = "CloseThemeData")]
		public static extern IntPtr a(ref IntPtr A_0);

		// Token: 0x06000381 RID: 897
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeBackground")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSG.a A_4, JNSG.a A_5);

		// Token: 0x06000382 RID: 898
		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode, EntryPoint = "DrawThemeText")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, string A_4, int A_5, int A_6, int A_7, JNSG.a A_8);

		// Token: 0x06000383 RID: 899
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeEdge")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSG.a A_4, int A_5, int A_6, JNSG.a A_7);

		// Token: 0x06000384 RID: 900
		[DllImport("gdi32.dll", EntryPoint = "SelectObject")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1);

		// Token: 0x06000385 RID: 901
		[DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
		public static extern IntPtr a(IntPtr A_0);

		// Token: 0x06000386 RID: 902
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeBackgroundContentRect")]
		public static extern IntPtr b(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSG.a A_4, JNSG.a A_5);

		// Token: 0x06000387 RID: 903
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeIcon")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSG.a A_4, IntPtr A_5, int A_6);

		// Token: 0x06000388 RID: 904
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeColor")]
		public static extern IntPtr a(IntPtr A_0, int A_1, int A_2, int A_3, ref int A_4);

		// Token: 0x06000389 RID: 905
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeSysColor")]
		public static extern int a(IntPtr A_0, int A_1);

		// Token: 0x0600038A RID: 906
		[DllImport("uxtheme.dll", EntryPoint = "IsThemeActive")]
		public static extern bool a();

		// Token: 0x0600038B RID: 907
		[DllImport("uxtheme.dll", EntryPoint = "IsAppThemed")]
		public static extern bool b();

		// Token: 0x0600038C RID: 908
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeAppProperties")]
		public static extern int a();

		// Token: 0x0600038D RID: 909
		[DllImport("user32", EntryPoint = "SetParent")]
		public static extern IntPtr b(IntPtr A_0, IntPtr A_1);

		// Token: 0x0200002D RID: 45
		[StructLayout(LayoutKind.Sequential)]
		internal class a
		{
			// Token: 0x06000393 RID: 915 RVA: 0x0001347A File Offset: 0x0001167A
			internal static JNSG.a a(Rectangle A_0)
			{
				return new JNSG.a(A_0.Left, A_0.Top, A_0.Right, A_0.Bottom);
			}

			// Token: 0x06000394 RID: 916 RVA: 0x0001349D File Offset: 0x0001169D
			internal a(int left, int top, int right, int bottom)
			{
				this.a = left;
				this.b = top;
				this.c = right;
				this.d = bottom;
			}

			// Token: 0x0400018C RID: 396
			public int a;

			// Token: 0x0400018D RID: 397
			public int b;

			// Token: 0x0400018E RID: 398
			public int c;

			// Token: 0x0400018F RID: 399
			public int d;
		}

		// Token: 0x0200002E RID: 46
		[StructLayout(LayoutKind.Sequential)]
		internal class b
		{
			// Token: 0x06000395 RID: 917 RVA: 0x000134C2 File Offset: 0x000116C2
			public b(int x, int y)
			{
				this.a = x;
				this.b = y;
			}

			// Token: 0x04000190 RID: 400
			public int a;

			// Token: 0x04000191 RID: 401
			public int b;
		}
	}
}
