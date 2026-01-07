using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002E9 RID: 745
	[Guid("00024468-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[ComImport]
	public interface PivotItemList
	{
		// Token: 0x17001F28 RID: 7976
		// (get) Token: 0x06003DE5 RID: 15845
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F29 RID: 7977
		// (get) Token: 0x06003DE6 RID: 15846
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F2A RID: 7978
		// (get) Token: 0x06003DE7 RID: 15847
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001F2B RID: 7979
		// (get) Token: 0x06003DE8 RID: 15848
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003DE9 RID: 15849
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotItem Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x17001F2C RID: 7980
		[DispId(0)]
		[IndexerName("_Default")]
		PivotItem this[[MarshalAs(UnmanagedType.Struct)] [In] object Field]
		{
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06003DEB RID: 15851
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
