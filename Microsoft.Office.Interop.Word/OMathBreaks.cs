using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002B1 RID: 689
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("E2E0F3A7-204C-40C5-BAA5-290F374FDF5A")]
	[ComImport]
	public interface OMathBreaks
	{
		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x060020D1 RID: 8401
		[DispId(101)]
		Application Application { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x060020D2 RID: 8402
		[DispId(102)]
		int Creator { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x060020D3 RID: 8403
		[DispId(103)]
		object Parent { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x060020D4 RID: 8404
		[DispId(104)]
		int Count { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060020D5 RID: 8405
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OMathBreak Item([In] int Index);

		// Token: 0x060020D6 RID: 8406
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OMathBreak Add([MarshalAs(UnmanagedType.Interface)] [In] Range Range);
	}
}
