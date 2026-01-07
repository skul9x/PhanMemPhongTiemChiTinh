using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000DD RID: 221
	[Guid("0002095A-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Sections : IEnumerable
	{
		// Token: 0x06000588 RID: 1416
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000589 RID: 1417
		[DispId(2)]
		int Count { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x0600058A RID: 1418
		[DispId(3)]
		Section First { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x0600058B RID: 1419
		[DispId(4)]
		Section Last { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x0600058C RID: 1420
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x0600058D RID: 1421
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x0600058E RID: 1422
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x0600058F RID: 1423
		// (set) Token: 0x06000590 RID: 1424
		[DispId(1101)]
		PageSetup PageSetup { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170002F2 RID: 754
		[DispId(0)]
		Section this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000592 RID: 1426
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Section Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Start);
	}
}
