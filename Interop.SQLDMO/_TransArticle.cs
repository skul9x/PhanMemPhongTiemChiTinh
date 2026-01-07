using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200017E RID: 382
	[Guid("10030206-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _TransArticle : _IVSQLDMOStdObject
	{
		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x06001ADA RID: 6874
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06001ADB RID: 6875
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x06001ADC RID: 6876
		// (set) Token: 0x06001ADD RID: 6877
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06001ADE RID: 6878
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06001ADF RID: 6879
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06001AE0 RID: 6880
		// (set) Token: 0x06001AE1 RID: 6881
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06001AE2 RID: 6882
		[DispId(10)]
		int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x06001AE3 RID: 6883
		// (set) Token: 0x06001AE4 RID: 6884
		[DispId(11)]
		string SourceObjectOwner { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x06001AE5 RID: 6885
		// (set) Token: 0x06001AE6 RID: 6886
		[DispId(12)]
		string SourceObjectName { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x06001AE7 RID: 6887
		// (set) Token: 0x06001AE8 RID: 6888
		[DispId(13)]
		string Description { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06001AE9 RID: 6889
		[DispId(14)]
		bool ReplicateAllColumns { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x06001AEA RID: 6890
		// (set) Token: 0x06001AEB RID: 6891
		[DispId(15)]
		string SnapshotObjectOwner { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x06001AEC RID: 6892
		// (set) Token: 0x06001AED RID: 6893
		[DispId(16)]
		string SnapshotObjectName { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x06001AEE RID: 6894
		// (set) Token: 0x06001AEF RID: 6895
		[DispId(17)]
		SQLDMO_ARTICLE_TYPE ArticleType { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x06001AF0 RID: 6896
		// (set) Token: 0x06001AF1 RID: 6897
		[DispId(18)]
		string InsertCommand { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x06001AF2 RID: 6898
		// (set) Token: 0x06001AF3 RID: 6899
		[DispId(19)]
		string UpdateCommand { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x06001AF4 RID: 6900
		// (set) Token: 0x06001AF5 RID: 6901
		[DispId(20)]
		string DeleteCommand { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x06001AF6 RID: 6902
		// (set) Token: 0x06001AF7 RID: 6903
		[DispId(21)]
		string ReplicationFilterProcOwner { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x06001AF8 RID: 6904
		// (set) Token: 0x06001AF9 RID: 6905
		[DispId(22)]
		string ReplicationFilterProcName { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x06001AFA RID: 6906
		// (set) Token: 0x06001AFB RID: 6907
		[DispId(23)]
		string CreationScriptPath { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x06001AFC RID: 6908
		// (set) Token: 0x06001AFD RID: 6909
		[DispId(24)]
		string DestinationOwnerName { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x06001AFE RID: 6910
		// (set) Token: 0x06001AFF RID: 6911
		[DispId(25)]
		string DestinationObjectName { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06001B00 RID: 6912
		// (set) Token: 0x06001B01 RID: 6913
		[DispId(26)]
		SQLDMO_PREARTICLE_TYPE PreCreationMethod { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06001B02 RID: 6914
		// (set) Token: 0x06001B03 RID: 6915
		[DispId(27)]
		string FilterClause { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06001B04 RID: 6916
		// (set) Token: 0x06001B05 RID: 6917
		[DispId(28)]
		SQLDMO_CREATIONSCRIPT_TYPE CreationScriptOptions { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06001B06 RID: 6918
		// (set) Token: 0x06001B07 RID: 6919
		[DispId(29)]
		SQLDMO_COMMANDOPTION_TYPE CommandOptions { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x06001B08 RID: 6920
		[DispId(50)]
		TransSubscriptions TransSubscriptions { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001B09 RID: 6921
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001B0A RID: 6922
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListReplicatedColumns();

		// Token: 0x06001B0B RID: 6923
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x06001B0C RID: 6924
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x06001B0D RID: 6925
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001B0E RID: 6926
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001B0F RID: 6927
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001B10 RID: 6928
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string ScriptDestinationObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Script2Type);
	}
}
