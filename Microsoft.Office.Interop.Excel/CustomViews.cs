using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000287 RID: 647
	[InterfaceType(2)]
	[Guid("00024422-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface CustomViews
	{
		// Token: 0x17001A7C RID: 6780
		// (get) Token: 0x0600362F RID: 13871
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001A7D RID: 6781
		// (get) Token: 0x06003630 RID: 13872
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001A7E RID: 6782
		// (get) Token: 0x06003631 RID: 13873
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001A7F RID: 6783
		// (get) Token: 0x06003632 RID: 13874
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003633 RID: 13875
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomView Item([MarshalAs(UnmanagedType.Struct)] [In] object ViewName);

		// Token: 0x06003634 RID: 13876
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CustomView Add([MarshalAs(UnmanagedType.BStr)] [In] string ViewName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintSettings, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowColSettings);

		// Token: 0x17001A80 RID: 6784
		[DispId(0)]
		[IndexerName("_Default")]
		CustomView this[[MarshalAs(UnmanagedType.Struct)] [In] object ViewName]
		{
			[TypeLibFunc(1024)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06003636 RID: 13878
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
