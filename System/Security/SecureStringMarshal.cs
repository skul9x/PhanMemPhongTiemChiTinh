using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace System.Security
{
	// Token: 0x02000437 RID: 1079
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class SecureStringMarshal
	{
		// Token: 0x06002863 RID: 10339 RVA: 0x000B9B90 File Offset: 0x000B7D90
		[SecuritySafeCritical]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IntPtr SecureStringToCoTaskMemAnsi(SecureString s)
		{
			return Marshal.SecureStringToCoTaskMemAnsi(s);
		}

		// Token: 0x06002864 RID: 10340 RVA: 0x000B9B98 File Offset: 0x000B7D98
		[SecuritySafeCritical]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IntPtr SecureStringToGlobalAllocAnsi(SecureString s)
		{
			return Marshal.SecureStringToGlobalAllocAnsi(s);
		}

		// Token: 0x06002865 RID: 10341 RVA: 0x000B9BA0 File Offset: 0x000B7DA0
		[SecuritySafeCritical]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IntPtr SecureStringToCoTaskMemUnicode(SecureString s)
		{
			return Marshal.SecureStringToCoTaskMemUnicode(s);
		}

		// Token: 0x06002866 RID: 10342 RVA: 0x000B9BA8 File Offset: 0x000B7DA8
		[SecuritySafeCritical]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static IntPtr SecureStringToGlobalAllocUnicode(SecureString s)
		{
			return Marshal.SecureStringToGlobalAllocUnicode(s);
		}
	}
}
