using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000309 RID: 777
	[InterfaceType(2)]
	[Guid("00024488-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface ChartView
	{
		// Token: 0x1700201A RID: 8218
		// (get) Token: 0x06003F3A RID: 16186
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700201B RID: 8219
		// (get) Token: 0x06003F3B RID: 16187
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700201C RID: 8220
		// (get) Token: 0x06003F3C RID: 16188
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700201D RID: 8221
		// (get) Token: 0x06003F3D RID: 16189
		[DispId(751)]
		object Sheet { [DispId(751)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
