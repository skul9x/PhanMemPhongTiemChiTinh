using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security;

namespace Microsoft.VisualBasic.CompilerServices
{
	// Token: 0x020000A5 RID: 165
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(false)]
	[SuppressUnmanagedCodeSecurity]
	internal sealed class SafeNativeMethods
	{
		// Token: 0x06000586 RID: 1414
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool IsWindowEnabled(IntPtr hwnd);

		// Token: 0x06000587 RID: 1415
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool IsWindowVisible(IntPtr hwnd);

		// Token: 0x06000588 RID: 1416
		[DllImport("user32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		internal static extern int GetWindowThreadProcessId(IntPtr hwnd, ref int lpdwProcessId);

		// Token: 0x06000589 RID: 1417
		[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		internal static extern void GetLocalTime(NativeTypes.SystemTime systime);

		// Token: 0x0600058A RID: 1418 RVA: 0x0002DEBC File Offset: 0x0002CEBC
		private SafeNativeMethods()
		{
		}
	}
}
