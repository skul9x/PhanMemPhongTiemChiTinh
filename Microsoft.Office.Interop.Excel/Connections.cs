using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000307 RID: 775
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("00024486-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Connections
	{
		// Token: 0x1700200C RID: 8204
		// (get) Token: 0x06003F23 RID: 16163
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700200D RID: 8205
		// (get) Token: 0x06003F24 RID: 16164
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700200E RID: 8206
		// (get) Token: 0x06003F25 RID: 16165
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700200F RID: 8207
		// (get) Token: 0x06003F26 RID: 16166
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06003F27 RID: 16167
		[DispId(2700)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		WorkbookConnection AddFromFile([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x06003F28 RID: 16168
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		WorkbookConnection Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string Description, [MarshalAs(UnmanagedType.Struct)] [In] object ConnectionString, [MarshalAs(UnmanagedType.Struct)] [In] object CommandText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object lCmdtype);

		// Token: 0x06003F29 RID: 16169
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		WorkbookConnection Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x17002010 RID: 8208
		[DispId(0)]
		[IndexerName("_Default")]
		WorkbookConnection this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06003F2B RID: 16171
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
