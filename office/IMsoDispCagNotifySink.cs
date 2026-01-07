using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200006C RID: 108
	[Guid("000C0359-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface IMsoDispCagNotifySink
	{
		// Token: 0x06000403 RID: 1027
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertClip([MarshalAs(UnmanagedType.IUnknown)] [In] object pClipMoniker, [MarshalAs(UnmanagedType.IUnknown)] [In] object pItemMoniker);

		// Token: 0x06000404 RID: 1028
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WindowIsClosing();
	}
}
