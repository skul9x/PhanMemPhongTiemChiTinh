using System;
using System.Runtime.InteropServices;

namespace ComponentAce.Compression.Archiver
{
	// Token: 0x02000020 RID: 32
	public class Compression
	{
		// Token: 0x0600016F RID: 367
		[DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern int SetVolumeLabel([MarshalAs(UnmanagedType.LPTStr)] string A_0, [MarshalAs(UnmanagedType.LPTStr)] string A_1);
	}
}
