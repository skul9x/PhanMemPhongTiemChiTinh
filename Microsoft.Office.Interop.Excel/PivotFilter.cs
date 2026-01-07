using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000304 RID: 772
	[TypeLibType(4096)]
	[Guid("00024483-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[ComImport]
	public interface PivotFilter
	{
		// Token: 0x17001FED RID: 8173
		// (get) Token: 0x06003EFB RID: 16123
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001FEE RID: 8174
		// (get) Token: 0x06003EFC RID: 16124
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FEF RID: 8175
		// (get) Token: 0x06003EFD RID: 16125
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001FF0 RID: 8176
		// (get) Token: 0x06003EFE RID: 16126
		// (set) Token: 0x06003EFF RID: 16127
		[DispId(192)]
		int Order { [DispId(192)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(192)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001FF1 RID: 8177
		// (get) Token: 0x06003F00 RID: 16128
		[DispId(2686)]
		XlPivotFilterType FilterType { [DispId(2686)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FF2 RID: 8178
		// (get) Token: 0x06003F01 RID: 16129
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001FF3 RID: 8179
		// (get) Token: 0x06003F02 RID: 16130
		[DispId(218)]
		string Description { [DispId(218)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003F03 RID: 16131
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001FF4 RID: 8180
		// (get) Token: 0x06003F04 RID: 16132
		[DispId(2312)]
		bool Active { [DispId(2312)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FF5 RID: 8181
		// (get) Token: 0x06003F05 RID: 16133
		[DispId(731)]
		PivotField PivotField { [DispId(731)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001FF6 RID: 8182
		// (get) Token: 0x06003F06 RID: 16134
		[DispId(2091)]
		PivotField DataField { [DispId(2091)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001FF7 RID: 8183
		// (get) Token: 0x06003F07 RID: 16135
		[DispId(2687)]
		CubeField DataCubeField { [DispId(2687)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001FF8 RID: 8184
		// (get) Token: 0x06003F08 RID: 16136
		[DispId(2688)]
		object Value1 { [DispId(2688)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001FF9 RID: 8185
		// (get) Token: 0x06003F09 RID: 16137
		[DispId(1388)]
		object Value2 { [DispId(1388)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17001FFA RID: 8186
		// (get) Token: 0x06003F0A RID: 16138
		[DispId(2689)]
		PivotField MemberPropertyField { [DispId(2689)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001FFB RID: 8187
		// (get) Token: 0x06003F0B RID: 16139
		[DispId(2690)]
		bool IsMemberPropertyFilter { [DispId(2690)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
