using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001D9 RID: 473
	[ClassInterface(0)]
	[TypeLibType(2)]
	[Guid("100210C1-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public class Trigger2Class : _Trigger2, Trigger2, _Trigger
	{
		// Token: 0x06002813 RID: 10259
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern Trigger2Class();

		// Token: 0x170013EE RID: 5102
		// (get) Token: 0x06002814 RID: 10260
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013EF RID: 5103
		// (get) Token: 0x06002815 RID: 10261
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013F0 RID: 5104
		// (get) Token: 0x06002816 RID: 10262
		// (set) Token: 0x06002817 RID: 10263
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013F1 RID: 5105
		// (get) Token: 0x06002818 RID: 10264
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013F2 RID: 5106
		// (get) Token: 0x06002819 RID: 10265
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013F3 RID: 5107
		// (get) Token: 0x0600281A RID: 10266
		// (set) Token: 0x0600281B RID: 10267
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013F4 RID: 5108
		// (get) Token: 0x0600281C RID: 10268
		[DispId(12)]
		public virtual extern bool SystemObject { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013F5 RID: 5109
		// (get) Token: 0x0600281D RID: 10269
		// (set) Token: 0x0600281E RID: 10270
		[DispId(14)]
		public virtual extern string Owner { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013F6 RID: 5110
		// (get) Token: 0x0600281F RID: 10271
		[DispId(15)]
		public virtual extern string CreateDate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170013F7 RID: 5111
		// (get) Token: 0x06002820 RID: 10272
		[DispId(16)]
		public virtual extern int ID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013F8 RID: 5112
		// (get) Token: 0x06002821 RID: 10273
		// (set) Token: 0x06002822 RID: 10274
		[DispId(17)]
		public virtual extern string Text { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013F9 RID: 5113
		// (get) Token: 0x06002823 RID: 10275
		[DispId(18)]
		public virtual extern SQLDMO_TRIGGER_TYPE Type { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002824 RID: 10276
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002825 RID: 10277
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06002826 RID: 10278
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x170013FA RID: 5114
		// (get) Token: 0x06002827 RID: 10279
		// (set) Token: 0x06002828 RID: 10280
		[DispId(19)]
		public virtual extern bool Enabled { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002829 RID: 10281
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x170013FB RID: 5115
		// (get) Token: 0x0600282A RID: 10282
		[DispId(20)]
		public virtual extern bool QuotedIdentifierStatus { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013FC RID: 5116
		// (get) Token: 0x0600282B RID: 10283
		// (set) Token: 0x0600282C RID: 10284
		[DispId(21)]
		public virtual extern bool AnsiNullsStatus { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013FD RID: 5117
		// (get) Token: 0x0600282D RID: 10285
		[DispId(22)]
		public virtual extern bool InsteadOfTrigger { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013FE RID: 5118
		// (get) Token: 0x0600282E RID: 10286
		[DispId(23)]
		public virtual extern bool AfterTrigger { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013FF RID: 5119
		// (get) Token: 0x0600282F RID: 10287
		[DispId(25)]
		public virtual extern bool IsDeleted { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001400 RID: 5120
		// (get) Token: 0x06002830 RID: 10288
		[DispId(26)]
		public virtual extern bool Encrypted { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001401 RID: 5121
		// (get) Token: 0x06002831 RID: 10289
		public virtual extern Application _Trigger_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001402 RID: 5122
		// (get) Token: 0x06002832 RID: 10290
		public virtual extern _IVSQLDMOStdObject _Trigger_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001403 RID: 5123
		// (get) Token: 0x06002833 RID: 10291
		// (set) Token: 0x06002834 RID: 10292
		public virtual extern int _Trigger_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001404 RID: 5124
		// (get) Token: 0x06002835 RID: 10293
		public virtual extern SQLDMO_OBJECT_TYPE _Trigger_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001405 RID: 5125
		// (get) Token: 0x06002836 RID: 10294
		public virtual extern Properties _Trigger_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001406 RID: 5126
		// (get) Token: 0x06002837 RID: 10295
		// (set) Token: 0x06002838 RID: 10296
		public virtual extern string _Trigger_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001407 RID: 5127
		// (get) Token: 0x06002839 RID: 10297
		public virtual extern bool _Trigger_SystemObject { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001408 RID: 5128
		// (get) Token: 0x0600283A RID: 10298
		// (set) Token: 0x0600283B RID: 10299
		public virtual extern string _Trigger_Owner { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001409 RID: 5129
		// (get) Token: 0x0600283C RID: 10300
		public virtual extern string _Trigger_CreateDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700140A RID: 5130
		// (get) Token: 0x0600283D RID: 10301
		public virtual extern int _Trigger_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700140B RID: 5131
		// (get) Token: 0x0600283E RID: 10302
		// (set) Token: 0x0600283F RID: 10303
		public virtual extern string _Trigger_Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700140C RID: 5132
		// (get) Token: 0x06002840 RID: 10304
		public virtual extern SQLDMO_TRIGGER_TYPE _Trigger_Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002841 RID: 10305
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Trigger_Remove();

		// Token: 0x06002842 RID: 10306
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Trigger_Script([In] SQLDMO_SCRIPT_TYPE ScriptType = SQLDMO_SCRIPT_TYPE.SQLDMOScript_Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [In] SQLDMO_SCRIPT2_TYPE Script2Type = SQLDMO_SCRIPT2_TYPE.SQLDMOScript2_Default);

		// Token: 0x06002843 RID: 10307
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _Trigger_EnumDependencies([In] SQLDMO_DEPENDENCY_TYPE DependencyType = SQLDMO_DEPENDENCY_TYPE.SQLDMODep_Parents);

		// Token: 0x1700140D RID: 5133
		// (get) Token: 0x06002844 RID: 10308
		// (set) Token: 0x06002845 RID: 10309
		public virtual extern bool _Trigger_Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002846 RID: 10310
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Trigger_Alter([MarshalAs(UnmanagedType.BStr)] [In] string NewText);

		// Token: 0x1700140E RID: 5134
		// (get) Token: 0x06002847 RID: 10311
		public virtual extern bool _Trigger_QuotedIdentifierStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700140F RID: 5135
		// (get) Token: 0x06002848 RID: 10312
		public virtual extern bool _Trigger_AnsiNullsStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
