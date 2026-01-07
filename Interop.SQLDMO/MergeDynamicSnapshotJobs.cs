using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000199 RID: 409
	[TypeLibType(4288)]
	[Guid("10036103-E260-11CF-AE68-00AA004A34D5")]
	[DefaultMember("Item")]
	[ComImport]
	public interface MergeDynamicSnapshotJobs : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x06001EFA RID: 7930
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x06001EFB RID: 7931
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x06001EFC RID: 7932
		// (set) Token: 0x06001EFD RID: 7933
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x06001EFE RID: 7934
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001EFF RID: 7935
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MergeDynamicSnapshotJob Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001F00 RID: 7936
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x06001F01 RID: 7937
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001F02 RID: 7938
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		MergeDynamicSnapshotJob ItemByID([In] int ID);

		// Token: 0x06001F03 RID: 7939
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.Interface)] [In] MergeDynamicSnapshotJob Object);

		// Token: 0x06001F04 RID: 7940
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06001F05 RID: 7941
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReleaseMemberObjects);
	}
}
