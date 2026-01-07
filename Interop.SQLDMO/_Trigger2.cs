using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000AC RID: 172
	[TypeLibType(4288)]
	[Guid("10021016-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _Trigger2 : _IVSQLDMOStdObject
	{
		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000818 RID: 2072
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000819 RID: 2073
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x0600081A RID: 2074
		// (set) Token: 0x0600081B RID: 2075
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x0600081C RID: 2076
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x0600081D RID: 2077
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x0600081E RID: 2078
		// (set) Token: 0x0600081F RID: 2079
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000820 RID: 2080
		[DispId(12)]
		bool SystemObject { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000821 RID: 2081
		// (set) Token: 0x06000822 RID: 2082
		[DispId(14)]
		string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000823 RID: 2083
		[DispId(15)]
		string CreateDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000824 RID: 2084
		[DispId(16)]
		int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000825 RID: 2085
		// (set) Token: 0x06000826 RID: 2086
		[DispId(17)]
		string Text { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000827 RID: 2087
		[DispId(18)]
		SQLDMO_TRIGGER_TYPE Type { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000828 RID: 2088
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000829 RID: 2089
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x0600082A RID: 2090
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x0600082B RID: 2091
		// (set) Token: 0x0600082C RID: 2092
		[DispId(19)]
		bool Enabled { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600082D RID: 2093
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x0600082E RID: 2094
		[DispId(20)]
		bool QuotedIdentifierStatus { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x0600082F RID: 2095
		// (set) Token: 0x06000830 RID: 2096
		[DispId(21)]
		bool AnsiNullsStatus { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000831 RID: 2097
		[DispId(22)]
		bool InsteadOfTrigger { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000832 RID: 2098
		[DispId(23)]
		bool AfterTrigger { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000833 RID: 2099
		[DispId(25)]
		bool IsDeleted { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000834 RID: 2100
		[DispId(26)]
		bool Encrypted { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
