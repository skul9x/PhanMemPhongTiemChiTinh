using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001F4 RID: 500
	[TypeLibType(4112)]
	[Guid("00024489-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IModuleView
	{
		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x060021AD RID: 8621
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x060021AE RID: 8622
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x060021AF RID: 8623
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x060021B0 RID: 8624
		[DispId(751)]
		object Sheet { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
