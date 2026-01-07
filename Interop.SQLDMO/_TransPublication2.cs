using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000185 RID: 389
	[Guid("10030116-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _TransPublication2 : _TransPublication
	{
		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x06001BDF RID: 7135
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06001BE0 RID: 7136
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06001BE1 RID: 7137
		// (set) Token: 0x06001BE2 RID: 7138
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x06001BE3 RID: 7139
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x06001BE4 RID: 7140
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x06001BE5 RID: 7141
		// (set) Token: 0x06001BE6 RID: 7142
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x06001BE7 RID: 7143
		[DispId(10)]
		int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x06001BE8 RID: 7144
		// (set) Token: 0x06001BE9 RID: 7145
		[DispId(11)]
		string Description { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x06001BEA RID: 7146
		// (set) Token: 0x06001BEB RID: 7147
		[DispId(12)]
		bool Enabled { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x06001BEC RID: 7148
		// (set) Token: 0x06001BED RID: 7149
		[DispId(13)]
		int RetentionPeriod { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x06001BEE RID: 7150
		// (set) Token: 0x06001BEF RID: 7151
		[DispId(14)]
		SQLDMO_INITIALSYNC_TYPE SnapshotMethod { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x06001BF0 RID: 7152
		// (set) Token: 0x06001BF1 RID: 7153
		[DispId(15)]
		bool SnapshotAvailable { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x06001BF2 RID: 7154
		[DispId(16)]
		Schedule SnapshotSchedule { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x06001BF3 RID: 7155
		[DispId(17)]
		string SnapshotJobID { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x06001BF4 RID: 7156
		// (set) Token: 0x06001BF5 RID: 7157
		[DispId(18)]
		SQLDMO_PUBATTRIB_TYPE PublicationAttributes { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x06001BF6 RID: 7158
		[DispId(20)]
		bool HasSubscription { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x06001BF7 RID: 7159
		// (set) Token: 0x06001BF8 RID: 7160
		[DispId(30)]
		bool AllowSynchronousTransactions { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x06001BF9 RID: 7161
		// (set) Token: 0x06001BFA RID: 7162
		[DispId(31)]
		bool AutogenerateSyncProcedures { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06001BFB RID: 7163
		// (set) Token: 0x06001BFC RID: 7164
		[DispId(32)]
		SQLDMO_REPFREQ_TYPE ReplicationFrequency { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x06001BFD RID: 7165
		[DispId(50)]
		TransArticles TransArticles { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06001BFE RID: 7166
		[DispId(51)]
		TransSubscriptions TransSubscriptions { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001BFF RID: 7167
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001C00 RID: 7168
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001C01 RID: 7169
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001C02 RID: 7170
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001C03 RID: 7171
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ActivateSubscriptions();

		// Token: 0x06001C04 RID: 7172
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001C05 RID: 7173
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumSubscriptions();

		// Token: 0x06001C06 RID: 7174
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshChildren();

		// Token: 0x06001C07 RID: 7175
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReInitializeAllSubscriptions();

		// Token: 0x06001C08 RID: 7176
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumPublicationAccesses([In] [Optional] bool bReturnGranted);

		// Token: 0x06001C09 RID: 7177
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GrantPublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x06001C0A RID: 7178
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RevokePublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06001C0B RID: 7179
		// (set) Token: 0x06001C0C RID: 7180
		[DispId(33)]
		bool AllowQueuedTransactions { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x06001C0D RID: 7181
		// (set) Token: 0x06001C0E RID: 7182
		[DispId(34)]
		string AltSnapshotFolder { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06001C0F RID: 7183
		// (set) Token: 0x06001C10 RID: 7184
		[DispId(35)]
		string PreSnapshotScript { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06001C11 RID: 7185
		// (set) Token: 0x06001C12 RID: 7186
		[DispId(36)]
		string PostSnapshotScript { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06001C13 RID: 7187
		// (set) Token: 0x06001C14 RID: 7188
		[DispId(37)]
		string FTPAddress { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06001C15 RID: 7189
		// (set) Token: 0x06001C16 RID: 7190
		[DispId(38)]
		int FTPPort { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06001C17 RID: 7191
		// (set) Token: 0x06001C18 RID: 7192
		[DispId(39)]
		string FTPSubdirectory { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x06001C19 RID: 7193
		// (set) Token: 0x06001C1A RID: 7194
		[DispId(40)]
		string FTPLogin { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DF8 RID: 3576
		// (set) Token: 0x06001C1B RID: 7195
		[DispId(41)]
		string FTPPassword { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06001C1C RID: 7196
		// (set) Token: 0x06001C1D RID: 7197
		[DispId(42)]
		bool AllowDTS { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06001C1E RID: 7198
		// (set) Token: 0x06001C1F RID: 7199
		[DispId(43)]
		bool CentralizedConflicts { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x06001C20 RID: 7200
		// (set) Token: 0x06001C21 RID: 7201
		[DispId(44)]
		int ConflictRetention { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06001C22 RID: 7202
		// (set) Token: 0x06001C23 RID: 7203
		[DispId(45)]
		SQLDMO_CONFLICTPOLICY_TYPE ConflictPolicy { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06001C24 RID: 7204
		// (set) Token: 0x06001C25 RID: 7205
		[DispId(46)]
		SQLDMO_REPLQUEUE_TYPE QueueType { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06001C26 RID: 7206
		[DispId(47)]
		SQLDMO_REPLCOMPLEVEL_TYPE CompatibilityLevel { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06001C27 RID: 7207
		// (set) Token: 0x06001C28 RID: 7208
		[DispId(48)]
		bool InActiveDirectory { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001C29 RID: 7209
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string BrowseSnapshotFolder([MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szSubscriberName, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szSubscriberDB);

		// Token: 0x06001C2A RID: 7210
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ValidatePublication([In] [Optional] SQLDMO_VALIDATIONOPTION_TYPE ValidationOption, [In] [Optional] SQLDMO_VALIDATIONMETHOD_TYPE ValidationMethod, [In] [Optional] bool fShutDownAgent);

		// Token: 0x06001C2B RID: 7211
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ValidateSubscriptions([MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberNames, [MarshalAs(UnmanagedType.BStr)] [In] string szSubscriberDBs, [In] [Optional] SQLDMO_VALIDATIONOPTION_TYPE ValidationOption, [In] [Optional] SQLDMO_VALIDATIONMETHOD_TYPE ValidationMethod, [In] [Optional] bool fShutDownAgent);

		// Token: 0x06001C2C RID: 7212
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplicateUserDefinedScript([MarshalAs(UnmanagedType.BStr)] [In] string szScriptFilePath);

		// Token: 0x06001C2D RID: 7213
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopySnapshot([MarshalAs(UnmanagedType.BStr)] [In] string szDestinationFolder, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szSubscriberName, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string szSubscriberDB);
	}
}
