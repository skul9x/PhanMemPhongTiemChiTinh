using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000189 RID: 393
	[Guid("10030406-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _MergePublication : _IVSQLDMOStdObject
	{
		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06001CC2 RID: 7362
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06001CC3 RID: 7363
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x06001CC4 RID: 7364
		// (set) Token: 0x06001CC5 RID: 7365
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06001CC6 RID: 7366
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x06001CC7 RID: 7367
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x06001CC8 RID: 7368
		// (set) Token: 0x06001CC9 RID: 7369
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x06001CCA RID: 7370
		[DispId(10)]
		int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x06001CCB RID: 7371
		// (set) Token: 0x06001CCC RID: 7372
		[DispId(11)]
		string Description { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x06001CCD RID: 7373
		// (set) Token: 0x06001CCE RID: 7374
		[DispId(12)]
		bool Enabled { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06001CCF RID: 7375
		// (set) Token: 0x06001CD0 RID: 7376
		[DispId(13)]
		int RetentionPeriod { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06001CD1 RID: 7377
		// (set) Token: 0x06001CD2 RID: 7378
		[DispId(14)]
		SQLDMO_INITIALSYNC_TYPE SnapshotMethod { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06001CD3 RID: 7379
		// (set) Token: 0x06001CD4 RID: 7380
		[DispId(15)]
		bool SnapshotAvailable { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06001CD5 RID: 7381
		[DispId(16)]
		Schedule SnapshotSchedule { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x06001CD6 RID: 7382
		[DispId(17)]
		string SnapshotJobID { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x06001CD7 RID: 7383
		// (set) Token: 0x06001CD8 RID: 7384
		[DispId(18)]
		SQLDMO_PUBATTRIB_TYPE PublicationAttributes { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x06001CD9 RID: 7385
		[DispId(20)]
		bool HasSubscription { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x06001CDA RID: 7386
		// (set) Token: 0x06001CDB RID: 7387
		[DispId(30)]
		bool CentralizedConflicts { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x06001CDC RID: 7388
		[DispId(31)]
		float Priority { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x06001CDD RID: 7389
		// (set) Token: 0x06001CDE RID: 7390
		[DispId(32)]
		bool DynamicFilters { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x06001CDF RID: 7391
		[DispId(50)]
		MergeArticles MergeArticles { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x06001CE0 RID: 7392
		[DispId(51)]
		MergeSubscriptions MergeSubscriptions { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001CE1 RID: 7393
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001CE2 RID: 7394
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001CE3 RID: 7395
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001CE4 RID: 7396
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001CE5 RID: 7397
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001CE6 RID: 7398
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumSubscriptions();

		// Token: 0x06001CE7 RID: 7399
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshChildren();

		// Token: 0x06001CE8 RID: 7400
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumPublicationReferences();

		// Token: 0x06001CE9 RID: 7401
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReInitializeAllSubscriptions();

		// Token: 0x06001CEA RID: 7402
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumPublicationAccesses([In] [Optional] bool bReturnGranted);

		// Token: 0x06001CEB RID: 7403
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GrantPublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x06001CEC RID: 7404
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RevokePublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x06001CED RID: 7405
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GenerateFilters();

		// Token: 0x06001CEE RID: 7406
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumGeneratedSubsetFilters([MarshalAs(UnmanagedType.BStr)] [In] string ArticleName, [MarshalAs(UnmanagedType.BStr)] [In] string SubsetFilterClause);

		// Token: 0x06001CEF RID: 7407
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumAllSubsetFilters();
	}
}
