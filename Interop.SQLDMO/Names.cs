using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000095 RID: 149
	[Guid("10021D03-E260-11CF-AE68-00AA004A34D5")]
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Names : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x0600058E RID: 1422
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x0600058F RID: 1423
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000590 RID: 1424
		// (set) Token: 0x06000591 RID: 1425
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000592 RID: 1426
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000593 RID: 1427
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000594 RID: 1428
		[DispId(-4)]
		[TypeLibFunc(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000595 RID: 1429
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000596 RID: 1430
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.BStr)] [In] string NewName);

		// Token: 0x06000597 RID: 1431
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000598 RID: 1432
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x06000599 RID: 1433
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Insert([MarshalAs(UnmanagedType.BStr)] [In] string NewName, [MarshalAs(UnmanagedType.Struct)] [In] object InsertBeforeItem);

		// Token: 0x0600059A RID: 1434
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Replace([MarshalAs(UnmanagedType.BStr)] [In] string NewName, [MarshalAs(UnmanagedType.Struct)] [In] object ReplaceItem);

		// Token: 0x0600059B RID: 1435
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int FindName([MarshalAs(UnmanagedType.BStr)] [In] string Name);
	}
}
