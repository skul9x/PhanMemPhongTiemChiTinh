using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000D0 RID: 208
	[Guid("10020C06-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4304)]
	[ComImport]
	public interface _Group : _IVSQLDMOStdObject
	{
		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06000B68 RID: 2920
		[DispId(1)]
		Application Application { [DispId(1)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06000B69 RID: 2921
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [TypeLibFunc(64)] [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06000B6A RID: 2922
		// (set) Token: 0x06000B6B RID: 2923
		[DispId(3)]
		int UserData { [TypeLibFunc(64)] [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06000B6C RID: 2924
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [TypeLibFunc(64)] [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06000B6D RID: 2925
		[DispId(7)]
		Properties Properties { [DispId(7)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06000B6E RID: 2926
		// (set) Token: 0x06000B6F RID: 2927
		[DispId(9)]
		string Name { [TypeLibFunc(64)] [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06000B70 RID: 2928
		[DispId(12)]
		bool SystemObject { [TypeLibFunc(64)] [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06000B71 RID: 2929
		[DispId(14)]
		int ID { [TypeLibFunc(64)] [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000B72 RID: 2930
		[TypeLibFunc(64)]
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListUsers();

		// Token: 0x06000B73 RID: 2931
		[TypeLibFunc(64)]
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListDatabasePermissions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrivilegeTypes);

		// Token: 0x06000B74 RID: 2932
		[TypeLibFunc(64)]
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListObjectPermissions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrivilegeTypes);

		// Token: 0x06000B75 RID: 2933
		[TypeLibFunc(64)]
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000B76 RID: 2934
		[DispId(104)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);
	}
}
