using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200017A RID: 378
	[TypeLibType(4288)]
	[Guid("10030106-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _TransPublication : _IVSQLDMOStdObject
	{
		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x06001A2B RID: 6699
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x06001A2C RID: 6700
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x06001A2D RID: 6701
		// (set) Token: 0x06001A2E RID: 6702
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x06001A2F RID: 6703
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x06001A30 RID: 6704
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x06001A31 RID: 6705
		// (set) Token: 0x06001A32 RID: 6706
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x06001A33 RID: 6707
		[DispId(10)]
		int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x06001A34 RID: 6708
		// (set) Token: 0x06001A35 RID: 6709
		[DispId(11)]
		string Description { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x06001A36 RID: 6710
		// (set) Token: 0x06001A37 RID: 6711
		[DispId(12)]
		bool Enabled { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x06001A38 RID: 6712
		// (set) Token: 0x06001A39 RID: 6713
		[DispId(13)]
		int RetentionPeriod { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x06001A3A RID: 6714
		// (set) Token: 0x06001A3B RID: 6715
		[DispId(14)]
		SQLDMO_INITIALSYNC_TYPE SnapshotMethod { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x06001A3C RID: 6716
		// (set) Token: 0x06001A3D RID: 6717
		[DispId(15)]
		bool SnapshotAvailable { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x06001A3E RID: 6718
		[DispId(16)]
		Schedule SnapshotSchedule { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x06001A3F RID: 6719
		[DispId(17)]
		string SnapshotJobID { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x06001A40 RID: 6720
		// (set) Token: 0x06001A41 RID: 6721
		[DispId(18)]
		SQLDMO_PUBATTRIB_TYPE PublicationAttributes { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x06001A42 RID: 6722
		[DispId(20)]
		bool HasSubscription { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x06001A43 RID: 6723
		// (set) Token: 0x06001A44 RID: 6724
		[DispId(30)]
		bool AllowSynchronousTransactions { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x06001A45 RID: 6725
		// (set) Token: 0x06001A46 RID: 6726
		[DispId(31)]
		bool AutogenerateSyncProcedures { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06001A47 RID: 6727
		// (set) Token: 0x06001A48 RID: 6728
		[DispId(32)]
		SQLDMO_REPFREQ_TYPE ReplicationFrequency { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x06001A49 RID: 6729
		[DispId(50)]
		TransArticles TransArticles { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x06001A4A RID: 6730
		[DispId(51)]
		TransSubscriptions TransSubscriptions { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001A4B RID: 6731
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001A4C RID: 6732
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001A4D RID: 6733
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001A4E RID: 6734
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001A4F RID: 6735
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ActivateSubscriptions();

		// Token: 0x06001A50 RID: 6736
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);

		// Token: 0x06001A51 RID: 6737
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumSubscriptions();

		// Token: 0x06001A52 RID: 6738
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshChildren();

		// Token: 0x06001A53 RID: 6739
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReInitializeAllSubscriptions();

		// Token: 0x06001A54 RID: 6740
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumPublicationAccesses([In] [Optional] bool bReturnGranted);

		// Token: 0x06001A55 RID: 6741
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GrantPublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);

		// Token: 0x06001A56 RID: 6742
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RevokePublicationAccess([MarshalAs(UnmanagedType.BStr)] [In] string szLoginName);
	}
}
