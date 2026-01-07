using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000D1 RID: 209
	[Guid("00020963-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface RecentFiles : IEnumerable
	{
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x0600038E RID: 910
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600038F RID: 911
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000390 RID: 912
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000391 RID: 913
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000392 RID: 914
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000393 RID: 915
		// (set) Token: 0x06000394 RID: 916
		[DispId(2)]
		int Maximum { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001EE RID: 494
		[DispId(0)]
		RecentFile this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000396 RID: 918
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		RecentFile Add([MarshalAs(UnmanagedType.Struct)] [In] ref object Document, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly);
	}
}
