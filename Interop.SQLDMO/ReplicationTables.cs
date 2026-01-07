using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000173 RID: 371
	[Guid("10031403-E260-11CF-AE68-00AA004A34D5")]
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ReplicationTables : _IVSQLDMOStdObject, IEnumerable
	{
		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x06001978 RID: 6520
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x06001979 RID: 6521
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x0600197A RID: 6522
		// (set) Token: 0x0600197B RID: 6523
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x0600197C RID: 6524
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600197D RID: 6525
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ReplicationTable Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x0600197E RID: 6526
		[TypeLibFunc(1)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x0600197F RID: 6527
		[DispId(5)]
		int Count { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001980 RID: 6528
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReleaseMemberObjects);
	}
}
