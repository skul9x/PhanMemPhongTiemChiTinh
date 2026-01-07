using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200016D RID: 365
	[ClassInterface(0)]
	[Guid("10031300-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ComImport]
	public class DistributionDatabaseClass : _DistributionDatabase, DistributionDatabase, _DistributionDatabase2
	{
		// Token: 0x060018B3 RID: 6323
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DistributionDatabaseClass();

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x060018B4 RID: 6324
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x060018B5 RID: 6325
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x060018B6 RID: 6326
		// (set) Token: 0x060018B7 RID: 6327
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x060018B8 RID: 6328
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x060018B9 RID: 6329
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x060018BA RID: 6330
		// (set) Token: 0x060018BB RID: 6331
		[DispId(10)]
		public virtual extern string Name { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x060018BC RID: 6332
		// (set) Token: 0x060018BD RID: 6333
		[DispId(14)]
		public virtual extern int MinDistributionRetention { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x060018BE RID: 6334
		// (set) Token: 0x060018BF RID: 6335
		[DispId(15)]
		public virtual extern int MaxDistributionRetention { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x060018C0 RID: 6336
		// (set) Token: 0x060018C1 RID: 6337
		[DispId(16)]
		public virtual extern int HistoryRetention { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x060018C2 RID: 6338
		[DispId(17)]
		public virtual extern string HistoryCleanupTaskName { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x060018C3 RID: 6339
		[DispId(18)]
		public virtual extern string DistributionCleanupTaskName { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x060018C4 RID: 6340
		[DispId(20)]
		public virtual extern SQLDMO_TASKSTATUS_TYPE AgentsStatus { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x060018C5 RID: 6341
		// (set) Token: 0x060018C6 RID: 6342
		[DispId(21)]
		public virtual extern string DataFolder { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x060018C7 RID: 6343
		// (set) Token: 0x060018C8 RID: 6344
		[DispId(22)]
		public virtual extern string DataFile { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x060018C9 RID: 6345
		// (set) Token: 0x060018CA RID: 6346
		[DispId(23)]
		public virtual extern int DataFileSize { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x060018CB RID: 6347
		// (set) Token: 0x060018CC RID: 6348
		[DispId(24)]
		public virtual extern string LogFolder { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x060018CD RID: 6349
		// (set) Token: 0x060018CE RID: 6350
		[DispId(25)]
		public virtual extern string LogFile { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x060018CF RID: 6351
		// (set) Token: 0x060018D0 RID: 6352
		[DispId(26)]
		public virtual extern int LogFileSize { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C4B RID: 3147
		// (set) Token: 0x060018D1 RID: 6353
		[DispId(27)]
		public virtual extern SQLDMO_SECURITY_TYPE SecurityMode { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C4C RID: 3148
		// (set) Token: 0x060018D2 RID: 6354
		[DispId(28)]
		public virtual extern string StandardLogin { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C4D RID: 3149
		// (set) Token: 0x060018D3 RID: 6355
		[DispId(29)]
		public virtual extern string StandardPassword { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060018D4 RID: 6356
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060018D5 RID: 6357
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();

		// Token: 0x060018D6 RID: 6358
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x060018D7 RID: 6359
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x060018D8 RID: 6360
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x060018D9 RID: 6361
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x060018DA RID: 6362
		public virtual extern Application _DistributionDatabase2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x060018DB RID: 6363
		public virtual extern _IVSQLDMOStdObject _DistributionDatabase2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x060018DC RID: 6364
		// (set) Token: 0x060018DD RID: 6365
		public virtual extern int _DistributionDatabase2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x060018DE RID: 6366
		public virtual extern SQLDMO_OBJECT_TYPE _DistributionDatabase2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x060018DF RID: 6367
		public virtual extern Properties _DistributionDatabase2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x060018E0 RID: 6368
		// (set) Token: 0x060018E1 RID: 6369
		public virtual extern string _DistributionDatabase2_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x060018E2 RID: 6370
		// (set) Token: 0x060018E3 RID: 6371
		public virtual extern int _DistributionDatabase2_MinDistributionRetention { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x060018E4 RID: 6372
		// (set) Token: 0x060018E5 RID: 6373
		public virtual extern int _DistributionDatabase2_MaxDistributionRetention { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x060018E6 RID: 6374
		// (set) Token: 0x060018E7 RID: 6375
		public virtual extern int _DistributionDatabase2_HistoryRetention { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x060018E8 RID: 6376
		public virtual extern string _DistributionDatabase2_HistoryCleanupTaskName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x060018E9 RID: 6377
		public virtual extern string _DistributionDatabase2_DistributionCleanupTaskName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x060018EA RID: 6378
		public virtual extern SQLDMO_TASKSTATUS_TYPE _DistributionDatabase2_AgentsStatus { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x060018EB RID: 6379
		// (set) Token: 0x060018EC RID: 6380
		public virtual extern string _DistributionDatabase2_DataFolder { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x060018ED RID: 6381
		// (set) Token: 0x060018EE RID: 6382
		public virtual extern string _DistributionDatabase2_DataFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x060018EF RID: 6383
		// (set) Token: 0x060018F0 RID: 6384
		public virtual extern int _DistributionDatabase2_DataFileSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x060018F1 RID: 6385
		// (set) Token: 0x060018F2 RID: 6386
		public virtual extern string _DistributionDatabase2_LogFolder { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x060018F3 RID: 6387
		// (set) Token: 0x060018F4 RID: 6388
		public virtual extern string _DistributionDatabase2_LogFile { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x060018F5 RID: 6389
		// (set) Token: 0x060018F6 RID: 6390
		public virtual extern int _DistributionDatabase2_LogFileSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C60 RID: 3168
		// (set) Token: 0x060018F7 RID: 6391
		public virtual extern SQLDMO_SECURITY_TYPE _DistributionDatabase2_SecurityMode { [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C61 RID: 3169
		// (set) Token: 0x060018F8 RID: 6392
		public virtual extern string _DistributionDatabase2_StandardLogin { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C62 RID: 3170
		// (set) Token: 0x060018F9 RID: 6393
		public virtual extern string _DistributionDatabase2_StandardPassword { [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060018FA RID: 6394
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionDatabase2_Remove();

		// Token: 0x060018FB RID: 6395
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionDatabase2_Refresh();

		// Token: 0x060018FC RID: 6396
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionDatabase2_BeginAlter();

		// Token: 0x060018FD RID: 6397
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionDatabase2_DoAlter();

		// Token: 0x060018FE RID: 6398
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _DistributionDatabase2_CancelAlter();

		// Token: 0x060018FF RID: 6399
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _DistributionDatabase2_Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001900 RID: 6400
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumQueueReaderAgentSessions([In] int lPublicationID, [In] SQLDMO_SESSION_TYPE SessionType, [In] int SessionDuration, [In] int lEstimatedNumRecords);

		// Token: 0x06001901 RID: 6401
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumQueueReaderAgentSessionDetails([In] int lPublicationID, [MarshalAs(UnmanagedType.BStr)] [In] string SessionID, [In] int lEstimatedNumRecords);

		// Token: 0x06001902 RID: 6402
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumAgentErrorRecords([In] int ErrorID);
	}
}
