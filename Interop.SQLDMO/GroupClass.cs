using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000CE RID: 206
	[ClassInterface(0)]
	[TypeLibType(18)]
	[Guid("10020C00-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class GroupClass : _Group, Group
	{
		// Token: 0x06000B58 RID: 2904
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern GroupClass();

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06000B59 RID: 2905
		[DispId(1)]
		public virtual extern Application Application { [TypeLibFunc(64)] [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06000B5A RID: 2906
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [TypeLibFunc(64)] [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06000B5B RID: 2907
		// (set) Token: 0x06000B5C RID: 2908
		[DispId(3)]
		public virtual extern int UserData { [TypeLibFunc(64)] [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06000B5D RID: 2909
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [TypeLibFunc(64)] [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06000B5E RID: 2910
		[DispId(7)]
		public virtual extern Properties Properties { [TypeLibFunc(64)] [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06000B5F RID: 2911
		// (set) Token: 0x06000B60 RID: 2912
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06000B61 RID: 2913
		[DispId(12)]
		public virtual extern bool SystemObject { [DispId(12)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06000B62 RID: 2914
		[DispId(14)]
		public virtual extern int ID { [DispId(14)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000B63 RID: 2915
		[DispId(100)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListUsers();

		// Token: 0x06000B64 RID: 2916
		[DispId(101)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListDatabasePermissions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrivilegeTypes);

		// Token: 0x06000B65 RID: 2917
		[DispId(102)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListObjectPermissions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrivilegeTypes);

		// Token: 0x06000B66 RID: 2918
		[DispId(103)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06000B67 RID: 2919
		[DispId(104)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);
	}
}
