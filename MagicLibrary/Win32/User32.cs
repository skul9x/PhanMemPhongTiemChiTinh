using System;
using System.Runtime.InteropServices;

namespace Crownwood.Magic.Win32
{
	// Token: 0x020000AF RID: 175
	public class User32
	{
		// Token: 0x06000839 RID: 2105
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

		// Token: 0x0600083A RID: 2106
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int newLong);

		// Token: 0x0600083B RID: 2107
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, ref int bRetValue, uint fWinINI);

		// Token: 0x0600083C RID: 2108
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool AnimateWindow(IntPtr hWnd, uint dwTime, uint dwFlags);

		// Token: 0x0600083D RID: 2109
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool InvalidateRect(IntPtr hWnd, ref RECT rect, bool erase);

		// Token: 0x0600083E RID: 2110
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr LoadCursor(IntPtr hInstance, uint cursor);

		// Token: 0x0600083F RID: 2111
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr SetCursor(IntPtr hCursor);

		// Token: 0x06000840 RID: 2112
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr GetFocus();

		// Token: 0x06000841 RID: 2113
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr SetFocus(IntPtr hWnd);

		// Token: 0x06000842 RID: 2114
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool ReleaseCapture();

		// Token: 0x06000843 RID: 2115
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool WaitMessage();

		// Token: 0x06000844 RID: 2116
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool TranslateMessage(ref MSG msg);

		// Token: 0x06000845 RID: 2117
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool DispatchMessage(ref MSG msg);

		// Token: 0x06000846 RID: 2118
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool PostMessage(IntPtr hWnd, int Msg, uint wParam, uint lParam);

		// Token: 0x06000847 RID: 2119
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern uint SendMessage(IntPtr hWnd, int Msg, uint wParam, uint lParam);

		// Token: 0x06000848 RID: 2120
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool GetMessage(ref MSG msg, int hWnd, uint wFilterMin, uint wFilterMax);

		// Token: 0x06000849 RID: 2121
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool PeekMessage(ref MSG msg, int hWnd, uint wFilterMin, uint wFilterMax, uint wFlag);

		// Token: 0x0600084A RID: 2122
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr BeginPaint(IntPtr hWnd, ref PAINTSTRUCT ps);

		// Token: 0x0600084B RID: 2123
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool EndPaint(IntPtr hWnd, ref PAINTSTRUCT ps);

		// Token: 0x0600084C RID: 2124
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr GetDC(IntPtr hWnd);

		// Token: 0x0600084D RID: 2125
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

		// Token: 0x0600084E RID: 2126
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern int ShowWindow(IntPtr hWnd, short cmdShow);

		// Token: 0x0600084F RID: 2127
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool MoveWindow(IntPtr hWnd, int x, int y, int width, int height, bool repaint);

		// Token: 0x06000850 RID: 2128
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern int SetWindowPos(IntPtr hWnd, IntPtr hWndAfter, int X, int Y, int Width, int Height, uint flags);

		// Token: 0x06000851 RID: 2129
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst, ref SIZE psize, IntPtr hdcSrc, ref POINT pprSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);

		// Token: 0x06000852 RID: 2130
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool GetWindowRect(IntPtr hWnd, ref RECT rect);

		// Token: 0x06000853 RID: 2131
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool ClientToScreen(IntPtr hWnd, ref POINT pt);

		// Token: 0x06000854 RID: 2132
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool ScreenToClient(IntPtr hWnd, ref POINT pt);

		// Token: 0x06000855 RID: 2133
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool TrackMouseEvent(ref TRACKMOUSEEVENTS tme);

		// Token: 0x06000856 RID: 2134
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool redraw);

		// Token: 0x06000857 RID: 2135
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern ushort GetKeyState(int virtKey);

		// Token: 0x06000858 RID: 2136
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern IntPtr GetParent(IntPtr hWnd);

		// Token: 0x06000859 RID: 2137
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool DrawFocusRect(IntPtr hWnd, ref RECT rect);

		// Token: 0x0600085A RID: 2138
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool HideCaret(IntPtr hWnd);

		// Token: 0x0600085B RID: 2139
		[DllImport("User32.dll", CharSet = CharSet.Auto)]
		public static extern bool ShowCaret(IntPtr hWnd);
	}
}
