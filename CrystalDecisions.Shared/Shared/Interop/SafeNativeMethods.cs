using System;
using System.Runtime.InteropServices;
using System.Security;

namespace CrystalDecisions.Shared.Interop
{
	// Token: 0x020000CC RID: 204
	[SuppressUnmanagedCodeSecurity]
	internal class SafeNativeMethods
	{
		// Token: 0x060001F7 RID: 503
		[DllImport("comdlg32.dll", CharSet = CharSet.Auto, ExactSpelling = true, SetLastError = true)]
		public static extern int CommDlgExtendedError();

		// Token: 0x060001F8 RID: 504
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern int RegisterWindowMessage(string Message);

		// Token: 0x060001F9 RID: 505
		[DllImport("user32.dll", CharSet = CharSet.Auto, EntryPoint = "CopyImage", ExactSpelling = true)]
		private static extern IntPtr IntCopyImage(IntPtr hSource, int type, int width, int height, int flags);

		// Token: 0x060001FA RID: 506
		[DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndPredecessor, int x, int y, int width, int height, int flags);

		// Token: 0x060001FB RID: 507
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		public static extern int GetWindowTextLength(IntPtr hWnd);

		// Token: 0x060001FC RID: 508 RVA: 0x00008628 File Offset: 0x00007628
		public static IntPtr CopyImage(IntPtr hSource, int type, int width, int height, int flags)
		{
			return NativeMethodsWindows.HandleCollector.Add(SafeNativeMethods.IntCopyImage(hSource, type, width, height, flags), NativeMethodsWindows.CommonHandles.GDI);
		}

		// Token: 0x060001FD RID: 509
		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, IntPtr pvParam, uint fWinIni);
	}
}
