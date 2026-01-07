using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000A9 RID: 169
	[Guid("10021000-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class TriggerClass : _Trigger, Trigger, _Trigger2
	{
		// Token: 0x060007CA RID: 1994
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern TriggerClass();

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x060007CB RID: 1995
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x060007CC RID: 1996
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x060007CD RID: 1997
		// (set) Token: 0x060007CE RID: 1998
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x060007CF RID: 1999
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x060007D0 RID: 2000
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x060007D1 RID: 2001
		// (set) Token: 0x060007D2 RID: 2002
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060007D3 RID: 2003
		[DispId(12)]
		public virtual extern bool SystemObject { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x060007D4 RID: 2004
		// (set) Token: 0x060007D5 RID: 2005
		[DispId(14)]
		public virtual extern string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x060007D6 RID: 2006
		[DispId(15)]
		public virtual extern string CreateDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x060007D7 RID: 2007
		[DispId(16)]
		public virtual extern int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x060007D8 RID: 2008
		// (set) Token: 0x060007D9 RID: 2009
		[DispId(17)]
		public virtual extern string Text { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x060007DA RID: 2010
		[DispId(18)]
		public virtual extern SQLDMO_TRIGGER_TYPE Type { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060007DB RID: 2011
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060007DC RID: 2012
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x060007DD RID: 2013
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x060007DE RID: 2014
		// (set) Token: 0x060007DF RID: 2015
		[DispId(19)]
		public virtual extern bool Enabled { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060007E0 RID: 2016
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x060007E1 RID: 2017
		[DispId(20)]
		public virtual extern bool QuotedIdentifierStatus { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x060007E2 RID: 2018
		[DispId(21)]
		public virtual extern bool AnsiNullsStatus { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x060007E3 RID: 2019
		public virtual extern Application _Trigger2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x060007E4 RID: 2020
		public virtual extern _IVSQLDMOStdObject _Trigger2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x060007E5 RID: 2021
		// (set) Token: 0x060007E6 RID: 2022
		public virtual extern int _Trigger2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x060007E7 RID: 2023
		public virtual extern SQLDMO_OBJECT_TYPE _Trigger2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x060007E8 RID: 2024
		public virtual extern Properties _Trigger2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x060007E9 RID: 2025
		// (set) Token: 0x060007EA RID: 2026
		public virtual extern string _Trigger2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x060007EB RID: 2027
		public virtual extern bool _Trigger2_SystemObject { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x060007EC RID: 2028
		// (set) Token: 0x060007ED RID: 2029
		public virtual extern string _Trigger2_Owner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x060007EE RID: 2030
		public virtual extern string _Trigger2_CreateDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x060007EF RID: 2031
		public virtual extern int _Trigger2_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x060007F0 RID: 2032
		// (set) Token: 0x060007F1 RID: 2033
		public virtual extern string _Trigger2_Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x060007F2 RID: 2034
		public virtual extern SQLDMO_TRIGGER_TYPE _Trigger2_Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060007F3 RID: 2035
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Trigger2_Remove();

		// Token: 0x060007F4 RID: 2036
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Trigger2_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x060007F5 RID: 2037
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Trigger2_EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x060007F6 RID: 2038
		// (set) Token: 0x060007F7 RID: 2039
		public virtual extern bool _Trigger2_Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060007F8 RID: 2040
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Trigger2_Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x060007F9 RID: 2041
		public virtual extern bool _Trigger2_QuotedIdentifierStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x060007FA RID: 2042
		// (set) Token: 0x060007FB RID: 2043
		public virtual extern bool _Trigger2_AnsiNullsStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x060007FC RID: 2044
		public virtual extern bool InsteadOfTrigger { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x060007FD RID: 2045
		public virtual extern bool AfterTrigger { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x060007FE RID: 2046
		public virtual extern bool IsDeleted { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x060007FF RID: 2047
		public virtual extern bool Encrypted { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
