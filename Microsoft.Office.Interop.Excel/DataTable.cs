using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002BF RID: 703
	[Guid("00020843-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface DataTable
	{
		// Token: 0x17001D5A RID: 7514
		// (get) Token: 0x06003B0D RID: 15117
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D5B RID: 7515
		// (get) Token: 0x06003B0E RID: 15118
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D5C RID: 7516
		// (get) Token: 0x06003B0F RID: 15119
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001D5D RID: 7517
		// (get) Token: 0x06003B10 RID: 15120
		// (set) Token: 0x06003B11 RID: 15121
		[DispId(171)]
		bool ShowLegendKey { [DispId(171)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(171)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D5E RID: 7518
		// (get) Token: 0x06003B12 RID: 15122
		// (set) Token: 0x06003B13 RID: 15123
		[DispId(1671)]
		bool HasBorderHorizontal { [DispId(1671)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1671)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D5F RID: 7519
		// (get) Token: 0x06003B14 RID: 15124
		// (set) Token: 0x06003B15 RID: 15125
		[DispId(1672)]
		bool HasBorderVertical { [DispId(1672)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1672)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D60 RID: 7520
		// (get) Token: 0x06003B16 RID: 15126
		// (set) Token: 0x06003B17 RID: 15127
		[DispId(1673)]
		bool HasBorderOutline { [DispId(1673)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1673)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D61 RID: 7521
		// (get) Token: 0x06003B18 RID: 15128
		[DispId(128)]
		Border Border { [DispId(128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D62 RID: 7522
		// (get) Token: 0x06003B19 RID: 15129
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003B1A RID: 15130
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x06003B1B RID: 15131
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001D63 RID: 7523
		// (get) Token: 0x06003B1C RID: 15132
		// (set) Token: 0x06003B1D RID: 15133
		[DispId(1525)]
		object AutoScaleFont { [DispId(1525)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(64)] [DispId(1525)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001D64 RID: 7524
		// (get) Token: 0x06003B1E RID: 15134
		[DispId(116)]
		ChartFormat Format { [DispId(116)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
