using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200030A RID: 778
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("00024489-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ModuleView
	{
		// Token: 0x1700201E RID: 8222
		// (get) Token: 0x06003F3E RID: 16190
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700201F RID: 8223
		// (get) Token: 0x06003F3F RID: 16191
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002020 RID: 8224
		// (get) Token: 0x06003F40 RID: 16192
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002021 RID: 8225
		// (get) Token: 0x06003F41 RID: 16193
		[DispId(751)]
		object Sheet { [DispId(751)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
