using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000210 RID: 528
	[Guid("000244A6-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ITableStyleElements : IEnumerable
	{
		// Token: 0x170011EA RID: 4586
		// (get) Token: 0x06002322 RID: 8994
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011EB RID: 4587
		// (get) Token: 0x06002323 RID: 8995
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011EC RID: 4588
		// (get) Token: 0x06002324 RID: 8996
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011ED RID: 4589
		// (get) Token: 0x06002325 RID: 8997
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002326 RID: 8998
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableStyleElement Item([In] XlTableStyleElementType Index);

		// Token: 0x170011EE RID: 4590
		[DispId(0)]
		[IndexerName("_Default")]
		TableStyleElement this[[In] XlTableStyleElementType Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06002328 RID: 9000
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
