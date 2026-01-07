using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000303 RID: 771
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024482-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PivotAxis
	{
		// Token: 0x17001FE9 RID: 8169
		// (get) Token: 0x06003EF7 RID: 16119
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001FEA RID: 8170
		// (get) Token: 0x06003EF8 RID: 16120
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FEB RID: 8171
		// (get) Token: 0x06003EF9 RID: 16121
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001FEC RID: 8172
		// (get) Token: 0x06003EFA RID: 16122
		[DispId(2685)]
		PivotLines PivotLines { [DispId(2685)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
