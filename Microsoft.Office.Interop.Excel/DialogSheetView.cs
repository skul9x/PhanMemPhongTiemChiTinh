using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200030B RID: 779
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002448A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface DialogSheetView
	{
		// Token: 0x17002022 RID: 8226
		// (get) Token: 0x06003F42 RID: 16194
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002023 RID: 8227
		// (get) Token: 0x06003F43 RID: 16195
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002024 RID: 8228
		// (get) Token: 0x06003F44 RID: 16196
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002025 RID: 8229
		// (get) Token: 0x06003F45 RID: 16197
		[DispId(751)]
		object Sheet { [DispId(751)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
