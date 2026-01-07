using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000107 RID: 263
	[Guid("00024405-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IVPageBreaks : IEnumerable
	{
		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000692 RID: 1682
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000693 RID: 1683
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000694 RID: 1684
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000695 RID: 1685
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000696 RID: 1686
		[DispId(170)]
		VPageBreak Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002AF RID: 687
		[DispId(0)]
		[IndexerName("_Default")]
		VPageBreak this[[In] int Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000698 RID: 1688
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x06000699 RID: 1689
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		VPageBreak Add([MarshalAs(UnmanagedType.IDispatch)] [In] object Before);
	}
}
