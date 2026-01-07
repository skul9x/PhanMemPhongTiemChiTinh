using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000176 RID: 374
	[Guid("0002442C-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IODBCError
	{
		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x060018F9 RID: 6393
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x060018FA RID: 6394
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x060018FB RID: 6395
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x060018FC RID: 6396
		[DispId(1603)]
		string SqlState { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x060018FD RID: 6397
		[DispId(1490)]
		string ErrorString { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
