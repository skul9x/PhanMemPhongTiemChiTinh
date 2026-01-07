using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000D1 RID: 209
	[Guid("10021A03-E260-11CF-AE68-00AA004A34D5")]
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SystemDatatypes : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06000B77 RID: 2935
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06000B78 RID: 2936
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06000B79 RID: 2937
		// (set) Token: 0x06000B7A RID: 2938
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06000B7B RID: 2939
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000B7C RID: 2940
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SystemDatatype Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000B7D RID: 2941
		[DispId(-4)]
		[TypeLibFunc(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06000B7E RID: 2942
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
