using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200017D RID: 381
	[TypeLibType(4112)]
	[Guid("00024434-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IFilter
	{
		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x06001951 RID: 6481
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x06001952 RID: 6482
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x06001953 RID: 6483
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06001954 RID: 6484
		[DispId(1618)]
		bool On { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06001955 RID: 6485
		[DispId(796)]
		object Criteria1 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06001956 RID: 6486
		[DispId(2641)]
		XlAutoFilterOperator _Operator { [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06001957 RID: 6487
		[DispId(798)]
		object Criteria2 { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x06001958 RID: 6488
		// (set) Token: 0x06001959 RID: 6489
		[DispId(797)]
		XlAutoFilterOperator Operator { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x0600195A RID: 6490
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
