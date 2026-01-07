using System;
using System.Runtime.InteropServices;

namespace Crownwood.Magic.Win32
{
	// Token: 0x020000A6 RID: 166
	public class Gdi32
	{
		// Token: 0x0600082E RID: 2094
		[DllImport("gdi32.dll", CharSet = CharSet.Auto)]
		public static extern int CombineRgn(IntPtr dest, IntPtr src1, IntPtr src2, int flags);

		// Token: 0x0600082F RID: 2095
		[DllImport("gdi32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr CreateRectRgnIndirect(ref RECT rect);

		// Token: 0x06000830 RID: 2096
		[DllImport("gdi32.dll", CharSet = CharSet.Auto)]
		public static extern int GetClipBox(IntPtr hDC, ref RECT rectBox);

		// Token: 0x06000831 RID: 2097
		[DllImport("gdi32.dll", CharSet = CharSet.Auto)]
		public static extern int SelectClipRgn(IntPtr hDC, IntPtr hRgn);

		// Token: 0x06000832 RID: 2098
		[DllImport("gdi32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr CreateBrushIndirect(ref LOGBRUSH brush);

		// Token: 0x06000833 RID: 2099
		[DllImport("gdi32.dll", CharSet = CharSet.Auto)]
		public static extern bool PatBlt(IntPtr hDC, int x, int y, int width, int height, uint flags);

		// Token: 0x06000834 RID: 2100
		[DllImport("gdi32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr DeleteObject(IntPtr hObject);

		// Token: 0x06000835 RID: 2101
		[DllImport("gdi32.dll", CharSet = CharSet.Auto)]
		public static extern bool DeleteDC(IntPtr hDC);

		// Token: 0x06000836 RID: 2102
		[DllImport("gdi32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

		// Token: 0x06000837 RID: 2103
		[DllImport("gdi32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr CreateCompatibleDC(IntPtr hDC);
	}
}
