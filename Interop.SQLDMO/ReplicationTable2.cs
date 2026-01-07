using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000219 RID: 537
	[Guid("10031416-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ReplicationTable2 : ReplicationTable
	{
		// Token: 0x170018B8 RID: 6328
		// (get) Token: 0x060031AC RID: 12716
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018B9 RID: 6329
		// (get) Token: 0x060031AD RID: 12717
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018BA RID: 6330
		// (get) Token: 0x060031AE RID: 12718
		// (set) Token: 0x060031AF RID: 12719
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170018BB RID: 6331
		// (get) Token: 0x060031B0 RID: 12720
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018BC RID: 6332
		// (get) Token: 0x060031B1 RID: 12721
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018BD RID: 6333
		// (get) Token: 0x060031B2 RID: 12722
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170018BE RID: 6334
		// (get) Token: 0x060031B3 RID: 12723
		[DispId(10)]
		string Owner { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170018BF RID: 6335
		// (get) Token: 0x060031B4 RID: 12724
		[DispId(11)]
		bool HasPrimaryKey { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018C0 RID: 6336
		// (get) Token: 0x060031B5 RID: 12725
		[DispId(12)]
		Columns Columns { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170018C1 RID: 6337
		// (get) Token: 0x060031B6 RID: 12726
		[DispId(13)]
		bool HasGuidColumn { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018C2 RID: 6338
		// (get) Token: 0x060031B7 RID: 12727
		[DispId(14)]
		bool HasTimeStampColumn { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060031B8 RID: 12728
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumPublicationArticles();

		// Token: 0x170018C3 RID: 6339
		// (get) Token: 0x060031B9 RID: 12729
		[DispId(15)]
		int ID { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018C4 RID: 6340
		// (get) Token: 0x060031BA RID: 12730
		[DispId(16)]
		bool HasRowVersionColumn { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018C5 RID: 6341
		// (get) Token: 0x060031BB RID: 12731
		[DispId(17)]
		bool HasIdentityColumn { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018C6 RID: 6342
		// (get) Token: 0x060031BC RID: 12732
		[DispId(18)]
		bool HasSQLVariantColumn { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018C7 RID: 6343
		// (get) Token: 0x060031BD RID: 12733
		[DispId(19)]
		bool HasBigIntColumn { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018C8 RID: 6344
		// (get) Token: 0x060031BE RID: 12734
		[DispId(20)]
		bool HasBigIntIdentityColumn { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018C9 RID: 6345
		// (get) Token: 0x060031BF RID: 12735
		[DispId(21)]
		bool PublishedInMerge { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018CA RID: 6346
		// (get) Token: 0x060031C0 RID: 12736
		[DispId(22)]
		bool PublishedInQueuedTransactions { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170018CB RID: 6347
		// (get) Token: 0x060031C1 RID: 12737
		[DispId(23)]
		bool HasIdentityNotForReplColumn { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060031C2 RID: 12738
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumIdentityRangeInfo();

		// Token: 0x060031C3 RID: 12739
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplicationAddColumn([MarshalAs(UnmanagedType.BStr)] [In] string ColumnName, [MarshalAs(UnmanagedType.BStr)] [In] string TypeText, [MarshalAs(UnmanagedType.BStr)] [In] string PublicationName, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string SchemaChangeScript);

		// Token: 0x060031C4 RID: 12740
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplicationDropColumn([MarshalAs(UnmanagedType.BStr)] [In] string ColumnName, [MarshalAs(UnmanagedType.BStr)] [In] [Optional] string SchemaChangeScript);
	}
}
