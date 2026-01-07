using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000297 RID: 663
	[InterfaceType(2)]
	[Guid("00024432-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface AutoFilter
	{
		// Token: 0x17001B2D RID: 6957
		// (get) Token: 0x06003764 RID: 14180
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B2E RID: 6958
		// (get) Token: 0x06003765 RID: 14181
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B2F RID: 6959
		// (get) Token: 0x06003766 RID: 14182
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001B30 RID: 6960
		// (get) Token: 0x06003767 RID: 14183
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B31 RID: 6961
		// (get) Token: 0x06003768 RID: 14184
		[DispId(1617)]
		Filters Filters { [DispId(1617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B32 RID: 6962
		// (get) Token: 0x06003769 RID: 14185
		[DispId(800)]
		bool FilterMode { [DispId(800)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B33 RID: 6963
		// (get) Token: 0x0600376A RID: 14186
		[DispId(880)]
		Sort Sort { [DispId(880)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600376B RID: 14187
		[DispId(2640)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ApplyFilter();

		// Token: 0x0600376C RID: 14188
		[DispId(794)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ShowAllData();
	}
}
