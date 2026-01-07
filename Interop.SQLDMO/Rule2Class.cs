using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001D1 RID: 465
	[Guid("10020AC1-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class Rule2Class : _Rule2, Rule2, _Rule
	{
		// Token: 0x0600271E RID: 10014
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern Rule2Class();

		// Token: 0x17001380 RID: 4992
		// (get) Token: 0x0600271F RID: 10015
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001381 RID: 4993
		// (get) Token: 0x06002720 RID: 10016
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001382 RID: 4994
		// (get) Token: 0x06002721 RID: 10017
		// (set) Token: 0x06002722 RID: 10018
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001383 RID: 4995
		// (get) Token: 0x06002723 RID: 10019
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001384 RID: 4996
		// (get) Token: 0x06002724 RID: 10020
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001385 RID: 4997
		// (get) Token: 0x06002725 RID: 10021
		// (set) Token: 0x06002726 RID: 10022
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001386 RID: 4998
		// (get) Token: 0x06002727 RID: 10023
		// (set) Token: 0x06002728 RID: 10024
		[DispId(14)]
		public virtual extern string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001387 RID: 4999
		// (get) Token: 0x06002729 RID: 10025
		[DispId(15)]
		public virtual extern string CreateDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001388 RID: 5000
		// (get) Token: 0x0600272A RID: 10026
		[DispId(16)]
		public virtual extern int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001389 RID: 5001
		// (get) Token: 0x0600272B RID: 10027
		// (set) Token: 0x0600272C RID: 10028
		[DispId(17)]
		public virtual extern string Text { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600272D RID: 10029
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BindToColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x0600272E RID: 10030
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BindToDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x0600272F RID: 10031
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UnbindFromColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x06002730 RID: 10032
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UnbindFromDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x06002731 RID: 10033
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListBoundColumns();

		// Token: 0x06002732 RID: 10034
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList ListBoundDatatypes();

		// Token: 0x06002733 RID: 10035
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002734 RID: 10036
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x1700138A RID: 5002
		// (get) Token: 0x06002735 RID: 10037
		[DispId(18)]
		public virtual extern bool IsDeleted { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700138B RID: 5003
		// (get) Token: 0x06002736 RID: 10038
		public virtual extern Application _Rule_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700138C RID: 5004
		// (get) Token: 0x06002737 RID: 10039
		public virtual extern _IVSQLDMOStdObject _Rule_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700138D RID: 5005
		// (get) Token: 0x06002738 RID: 10040
		// (set) Token: 0x06002739 RID: 10041
		public virtual extern int _Rule_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700138E RID: 5006
		// (get) Token: 0x0600273A RID: 10042
		public virtual extern SQLDMO_OBJECT_TYPE _Rule_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700138F RID: 5007
		// (get) Token: 0x0600273B RID: 10043
		public virtual extern Properties _Rule_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001390 RID: 5008
		// (get) Token: 0x0600273C RID: 10044
		// (set) Token: 0x0600273D RID: 10045
		public virtual extern string _Rule_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001391 RID: 5009
		// (get) Token: 0x0600273E RID: 10046
		// (set) Token: 0x0600273F RID: 10047
		public virtual extern string _Rule_Owner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001392 RID: 5010
		// (get) Token: 0x06002740 RID: 10048
		public virtual extern string _Rule_CreateDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001393 RID: 5011
		// (get) Token: 0x06002741 RID: 10049
		public virtual extern int _Rule_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001394 RID: 5012
		// (get) Token: 0x06002742 RID: 10050
		// (set) Token: 0x06002743 RID: 10051
		public virtual extern string _Rule_Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002744 RID: 10052
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Rule_BindToColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x06002745 RID: 10053
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Rule_BindToDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x06002746 RID: 10054
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Rule_UnbindFromColumn([MarshalAs(UnmanagedType.BStr)] [In] string TableName, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnName);

		// Token: 0x06002747 RID: 10055
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Rule_UnbindFromDatatype([MarshalAs(UnmanagedType.BStr)] [In] string DatatypeName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FutureOnly);

		// Token: 0x06002748 RID: 10056
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Rule_ListBoundColumns();

		// Token: 0x06002749 RID: 10057
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern SQLObjectList _Rule_ListBoundDatatypes();

		// Token: 0x0600274A RID: 10058
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Rule_Remove();

		// Token: 0x0600274B RID: 10059
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Rule_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);
	}
}
