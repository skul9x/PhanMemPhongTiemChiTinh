using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001EC RID: 492
	[Guid("00024481-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IPivotLines : IEnumerable
	{
		// Token: 0x170010BE RID: 4286
		// (get) Token: 0x0600215F RID: 8543
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x06002160 RID: 8544
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x06002161 RID: 8545
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010C1 RID: 4289
		[DispId(0)]
		[IndexerName("_Default")]
		PivotLine this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06002163 RID: 8547
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170010C2 RID: 4290
		// (get) Token: 0x06002164 RID: 8548
		[DispId(170)]
		PivotLine Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x06002165 RID: 8549
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
