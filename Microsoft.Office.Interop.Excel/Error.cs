using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002DE RID: 734
	[Guid("0002445D-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface Error
	{
		// Token: 0x17001ED4 RID: 7892
		// (get) Token: 0x06003D72 RID: 15730
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001ED5 RID: 7893
		// (get) Token: 0x06003D73 RID: 15731
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001ED6 RID: 7894
		// (get) Token: 0x06003D74 RID: 15732
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001ED7 RID: 7895
		// (get) Token: 0x06003D75 RID: 15733
		[DispId(6)]
		bool Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001ED8 RID: 7896
		// (get) Token: 0x06003D76 RID: 15734
		// (set) Token: 0x06003D77 RID: 15735
		[DispId(2210)]
		bool Ignore { [DispId(2210)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2210)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
