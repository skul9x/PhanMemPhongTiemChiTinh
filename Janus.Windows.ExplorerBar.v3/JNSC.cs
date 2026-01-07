using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000041 RID: 65
	[SuppressUnmanagedCodeSecurity]
	internal class JNSC
	{
		// Token: 0x060004D0 RID: 1232 RVA: 0x0001C564 File Offset: 0x0001A764
		internal JNSC()
		{
		}

		// Token: 0x060004D1 RID: 1233
		[DllImport("uxtheme.dll", EntryPoint = "IsAppThemed")]
		public static extern bool a();

		// Token: 0x060004D2 RID: 1234
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeAppProperties")]
		public static extern int a();

		// Token: 0x060004D3 RID: 1235
		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode, EntryPoint = "OpenThemeData", ExactSpelling = true)]
		public static extern IntPtr a(IntPtr A_0, string A_1);

		// Token: 0x060004D4 RID: 1236
		[DllImport("uxtheme.dll", EntryPoint = "CloseThemeData")]
		public static extern IntPtr a(ref IntPtr A_0);

		// Token: 0x060004D5 RID: 1237
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeBackground")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSC.b A_4, JNSC.b A_5);

		// Token: 0x060004D6 RID: 1238
		[DllImport("uxtheme.dll", CharSet = CharSet.Unicode, EntryPoint = "DrawThemeText")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, string A_4, int A_5, int A_6, int A_7, JNSC.b A_8);

		// Token: 0x060004D7 RID: 1239
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeEdge")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSC.b A_4, int A_5, int A_6, JNSC.b A_7);

		// Token: 0x060004D8 RID: 1240
		[DllImport("gdi32.dll", EntryPoint = "SelectObject")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1);

		// Token: 0x060004D9 RID: 1241
		[DllImport("gdi32.dll", EntryPoint = "DeleteObject")]
		public static extern IntPtr a(IntPtr A_0);

		// Token: 0x060004DA RID: 1242
		[DllImport("user32.dll", EntryPoint = "GetIconInfo")]
		public static extern bool a(IntPtr A_0, out JNSC.a A_1);

		// Token: 0x060004DB RID: 1243
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeBackgroundContentRect")]
		public static extern IntPtr b(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSC.b A_4, JNSC.b A_5);

		// Token: 0x060004DC RID: 1244
		[DllImport("uxtheme.dll", EntryPoint = "DrawThemeIcon")]
		public static extern IntPtr a(IntPtr A_0, IntPtr A_1, int A_2, int A_3, JNSC.b A_4, IntPtr A_5, int A_6);

		// Token: 0x060004DD RID: 1245
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeColor")]
		public static extern IntPtr a(IntPtr A_0, int A_1, int A_2, int A_3, ref int A_4);

		// Token: 0x060004DE RID: 1246
		[DllImport("uxtheme.dll", EntryPoint = "GetThemeSysColor")]
		public static extern int a(IntPtr A_0, int A_1);

		// Token: 0x060004DF RID: 1247
		[DllImport("uxtheme.dll", EntryPoint = "IsThemeActive")]
		public static extern bool b();

		// Token: 0x02000042 RID: 66
		public struct a
		{
			// Token: 0x0400026D RID: 621
			public bool a;

			// Token: 0x0400026E RID: 622
			public int a;

			// Token: 0x0400026F RID: 623
			public int b;

			// Token: 0x04000270 RID: 624
			public IntPtr a;

			// Token: 0x04000271 RID: 625
			public IntPtr b;
		}

		// Token: 0x02000043 RID: 67
		[StructLayout(LayoutKind.Sequential)]
		public class b
		{
			// Token: 0x060004E0 RID: 1248 RVA: 0x0001C56C File Offset: 0x0001A76C
			internal static JNSC.b a(Rectangle A_0)
			{
				return new JNSC.b(A_0.Left, A_0.Top, A_0.Right, A_0.Bottom);
			}

			// Token: 0x060004E1 RID: 1249 RVA: 0x0001C58F File Offset: 0x0001A78F
			internal static JNSC.b a(RectangleF A_0)
			{
				return new JNSC.b((int)A_0.Left, (int)A_0.Top, (int)A_0.Right, (int)A_0.Bottom);
			}

			// Token: 0x060004E2 RID: 1250 RVA: 0x0001C5B6 File Offset: 0x0001A7B6
			internal b(int left, int top, int right, int bottom)
			{
				this.a = left;
				this.b = top;
				this.c = right;
				this.d = bottom;
			}

			// Token: 0x04000272 RID: 626
			public int a;

			// Token: 0x04000273 RID: 627
			public int b;

			// Token: 0x04000274 RID: 628
			public int c;

			// Token: 0x04000275 RID: 629
			public int d;
		}
	}
}
