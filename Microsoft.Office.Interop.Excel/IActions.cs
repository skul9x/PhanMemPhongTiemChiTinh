using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001FA RID: 506
	[Guid("00024490-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IActions : IEnumerable
	{
		// Token: 0x17001142 RID: 4418
		// (get) Token: 0x06002225 RID: 8741
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001143 RID: 4419
		// (get) Token: 0x06002226 RID: 8742
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001144 RID: 4420
		// (get) Token: 0x06002227 RID: 8743
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001145 RID: 4421
		[DispId(0)]
		[IndexerName("_Default")]
		Action this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06002229 RID: 8745
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17001146 RID: 4422
		// (get) Token: 0x0600222A RID: 8746
		[DispId(170)]
		Action Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x0600222B RID: 8747
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
