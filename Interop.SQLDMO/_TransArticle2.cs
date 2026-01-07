using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000184 RID: 388
	[Guid("10030216-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _TransArticle2 : _TransArticle
	{
		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06001BA0 RID: 7072
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x06001BA1 RID: 7073
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06001BA2 RID: 7074
		// (set) Token: 0x06001BA3 RID: 7075
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06001BA4 RID: 7076
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06001BA5 RID: 7077
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x06001BA6 RID: 7078
		// (set) Token: 0x06001BA7 RID: 7079
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06001BA8 RID: 7080
		[DispId(10)]
		int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06001BA9 RID: 7081
		// (set) Token: 0x06001BAA RID: 7082
		[DispId(11)]
		string SourceObjectOwner { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x06001BAB RID: 7083
		// (set) Token: 0x06001BAC RID: 7084
		[DispId(12)]
		string SourceObjectName { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06001BAD RID: 7085
		// (set) Token: 0x06001BAE RID: 7086
		[DispId(13)]
		string Description { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06001BAF RID: 7087
		[DispId(14)]
		bool ReplicateAllColumns { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06001BB0 RID: 7088
		// (set) Token: 0x06001BB1 RID: 7089
		[DispId(15)]
		string SnapshotObjectOwner { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06001BB2 RID: 7090
		// (set) Token: 0x06001BB3 RID: 7091
		[DispId(16)]
		string SnapshotObjectName { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06001BB4 RID: 7092
		// (set) Token: 0x06001BB5 RID: 7093
		[DispId(17)]
		SQLDMO_ARTICLE_TYPE ArticleType { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x06001BB6 RID: 7094
		// (set) Token: 0x06001BB7 RID: 7095
		[DispId(18)]
		string InsertCommand { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x06001BB8 RID: 7096
		// (set) Token: 0x06001BB9 RID: 7097
		[DispId(19)]
		string UpdateCommand { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x06001BBA RID: 7098
		// (set) Token: 0x06001BBB RID: 7099
		[DispId(20)]
		string DeleteCommand { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x06001BBC RID: 7100
		// (set) Token: 0x06001BBD RID: 7101
		[DispId(21)]
		string ReplicationFilterProcOwner { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x06001BBE RID: 7102
		// (set) Token: 0x06001BBF RID: 7103
		[DispId(22)]
		string ReplicationFilterProcName { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x06001BC0 RID: 7104
		// (set) Token: 0x06001BC1 RID: 7105
		[DispId(23)]
		string CreationScriptPath { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06001BC2 RID: 7106
		// (set) Token: 0x06001BC3 RID: 7107
		[DispId(24)]
		string DestinationOwnerName { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x06001BC4 RID: 7108
		// (set) Token: 0x06001BC5 RID: 7109
		[DispId(25)]
		string DestinationObjectName { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x06001BC6 RID: 7110
		// (set) Token: 0x06001BC7 RID: 7111
		[DispId(26)]
		SQLDMO_PREARTICLE_TYPE PreCreationMethod { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x06001BC8 RID: 7112
		// (set) Token: 0x06001BC9 RID: 7113
		[DispId(27)]
		string FilterClause { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06001BCA RID: 7114
		// (set) Token: 0x06001BCB RID: 7115
		[DispId(28)]
		SQLDMO_CREATIONSCRIPT_TYPE CreationScriptOptions { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06001BCC RID: 7116
		// (set) Token: 0x06001BCD RID: 7117
		[DispId(29)]
		SQLDMO_COMMANDOPTION_TYPE CommandOptions { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06001BCE RID: 7118
		[DispId(50)]
		TransSubscriptions TransSubscriptions { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001BCF RID: 7119
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001BD0 RID: 7120
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListReplicatedColumns();

		// Token: 0x06001BD1 RID: 7121
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x06001BD2 RID: 7122
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveReplicatedColumns([MarshalAs(UnmanagedType.BStr)] [In] string Columns);

		// Token: 0x06001BD3 RID: 7123
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001BD4 RID: 7124
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001BD5 RID: 7125
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001BD6 RID: 7126
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string ScriptDestinationObject([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Script2Type);

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06001BD7 RID: 7127
		// (set) Token: 0x06001BD8 RID: 7128
		[DispId(30)]
		bool AutoIdentityRange { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06001BD9 RID: 7129
		// (set) Token: 0x06001BDA RID: 7130
		[DispId(31)]
		string PublisherIdentityRangeSize { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x06001BDB RID: 7131
		// (set) Token: 0x06001BDC RID: 7132
		[DispId(32)]
		string SubscriberIdentityRangeSize { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x06001BDD RID: 7133
		// (set) Token: 0x06001BDE RID: 7134
		[DispId(33)]
		int IdentityRangeThreshold { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
