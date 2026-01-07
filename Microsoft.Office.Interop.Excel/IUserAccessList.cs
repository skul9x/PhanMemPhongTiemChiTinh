using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001D7 RID: 471
	[TypeLibType(4112)]
	[Guid("0002446C-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IUserAccessList : IEnumerable
	{
		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x06002073 RID: 8307
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x06002074 RID: 8308
		[DispId(170)]
		UserAccess Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002075 RID: 8309
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		UserAccess Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] bool AllowEdit);

		// Token: 0x06002076 RID: 8310
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DeleteAll();

		// Token: 0x17001017 RID: 4119
		[DispId(0)]
		[IndexerName("_Default")]
		UserAccess this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06002078 RID: 8312
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
