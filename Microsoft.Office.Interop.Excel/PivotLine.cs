using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000301 RID: 769
	[TypeLibType(4096)]
	[Guid("00024480-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface PivotLine
	{
		// Token: 0x17001FDD RID: 8157
		// (get) Token: 0x06003EEA RID: 16106
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001FDE RID: 8158
		// (get) Token: 0x06003EEB RID: 16107
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FDF RID: 8159
		// (get) Token: 0x06003EEC RID: 16108
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001FE0 RID: 8160
		// (get) Token: 0x06003EED RID: 16109
		[DispId(2683)]
		XlPivotLineType LineType { [DispId(2683)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FE1 RID: 8161
		// (get) Token: 0x06003EEE RID: 16110
		[DispId(133)]
		int Position { [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FE2 RID: 8162
		// (get) Token: 0x06003EEF RID: 16111
		[DispId(2684)]
		PivotLineCells PivotLineCells { [DispId(2684)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
