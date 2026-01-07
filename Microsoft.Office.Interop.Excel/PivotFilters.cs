using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000305 RID: 773
	[InterfaceType(2)]
	[Guid("00024484-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface PivotFilters
	{
		// Token: 0x17001FFC RID: 8188
		// (get) Token: 0x06003F0C RID: 16140
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001FFD RID: 8189
		// (get) Token: 0x06003F0D RID: 16141
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001FFE RID: 8190
		// (get) Token: 0x06003F0E RID: 16142
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001FFF RID: 8191
		[DispId(0)]
		[IndexerName("_Default")]
		PivotFilter this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06003F10 RID: 16144
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17002000 RID: 8192
		// (get) Token: 0x06003F11 RID: 16145
		[DispId(170)]
		PivotFilter Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002001 RID: 8193
		// (get) Token: 0x06003F12 RID: 16146
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003F13 RID: 16147
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotFilter Add([In] XlPivotFilterType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DataField, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Value1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Value2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Order, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MemberPropertyField);
	}
}
