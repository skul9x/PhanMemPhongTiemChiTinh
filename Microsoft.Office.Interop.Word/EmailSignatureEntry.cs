using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200022B RID: 555
	[TypeLibType(4288)]
	[Guid("000209E6-0000-0000-C000-000000000046")]
	[ComImport]
	public interface EmailSignatureEntry
	{
		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x06001C5D RID: 7261
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x06001C5E RID: 7262
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x06001C5F RID: 7263
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x06001C60 RID: 7264
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x06001C61 RID: 7265
		// (set) Token: 0x06001C62 RID: 7266
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001C63 RID: 7267
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
