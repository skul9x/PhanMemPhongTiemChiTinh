using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001C1 RID: 449
	[Guid("00024456-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IWatches : IEnumerable
	{
		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x06001F84 RID: 8068
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x06001F85 RID: 8069
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06001F86 RID: 8070
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001F87 RID: 8071
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Watch Add([MarshalAs(UnmanagedType.Struct)] [In] object Source);

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x06001F88 RID: 8072
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F73 RID: 3955
		[DispId(0)]
		[IndexerName("_Default")]
		Watch this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x06001F8A RID: 8074
		[DispId(170)]
		Watch Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001F8B RID: 8075
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06001F8C RID: 8076
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
