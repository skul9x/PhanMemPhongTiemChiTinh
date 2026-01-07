using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000AB RID: 171
	[TypeLibType(4288)]
	[Guid("10021006-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _Trigger : _IVSQLDMOStdObject
	{
		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06000800 RID: 2048
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06000801 RID: 2049
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06000802 RID: 2050
		// (set) Token: 0x06000803 RID: 2051
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06000804 RID: 2052
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06000805 RID: 2053
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000806 RID: 2054
		// (set) Token: 0x06000807 RID: 2055
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000808 RID: 2056
		[DispId(12)]
		bool SystemObject { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000809 RID: 2057
		// (set) Token: 0x0600080A RID: 2058
		[DispId(14)]
		string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x0600080B RID: 2059
		[DispId(15)]
		string CreateDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x0600080C RID: 2060
		[DispId(16)]
		int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x0600080D RID: 2061
		// (set) Token: 0x0600080E RID: 2062
		[DispId(17)]
		string Text { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x0600080F RID: 2063
		[DispId(18)]
		SQLDMO_TRIGGER_TYPE Type { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000810 RID: 2064
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000811 RID: 2065
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06000812 RID: 2066
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000813 RID: 2067
		// (set) Token: 0x06000814 RID: 2068
		[DispId(19)]
		bool Enabled { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000815 RID: 2069
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000816 RID: 2070
		[DispId(20)]
		bool QuotedIdentifierStatus { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000817 RID: 2071
		[DispId(21)]
		bool AnsiNullsStatus { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
