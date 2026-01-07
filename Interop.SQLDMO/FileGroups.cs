using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000E5 RID: 229
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[Guid("10022C03-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface FileGroups : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06000D58 RID: 3416
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06000D59 RID: 3417
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06000D5A RID: 3418
		// (set) Token: 0x06000D5B RID: 3419
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06000D5C RID: 3420
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000D5D RID: 3421
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_FileGroup Item([MarshalAs(UnmanagedType.Struct)] [In] object ItemIndex);

		// Token: 0x06000D5E RID: 3422
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06000D5F RID: 3423
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000D60 RID: 3424
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		_FileGroup ItemByID([In] int ID);

		// Token: 0x06000D61 RID: 3425
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] _FileGroup Object);

		// Token: 0x06000D62 RID: 3426
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06000D63 RID: 3427
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReleaseMemberObjects);
	}
}
