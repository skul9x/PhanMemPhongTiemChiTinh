using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002ED RID: 749
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002446C-0000-0000-C000-000000000046")]
	[ComImport]
	public interface UserAccessList
	{
		// Token: 0x17001F3A RID: 7994
		// (get) Token: 0x06003E04 RID: 15876
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F3B RID: 7995
		// (get) Token: 0x06003E05 RID: 15877
		[DispId(170)]
		UserAccess Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003E06 RID: 15878
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		UserAccess Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] bool AllowEdit);

		// Token: 0x06003E07 RID: 15879
		[DispId(2239)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DeleteAll();

		// Token: 0x17001F3C RID: 7996
		[DispId(0)]
		[IndexerName("_Default")]
		UserAccess this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06003E09 RID: 15881
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
