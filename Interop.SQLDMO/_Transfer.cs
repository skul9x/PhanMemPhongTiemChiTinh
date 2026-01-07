using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000E2 RID: 226
	[Guid("10021E06-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _Transfer : _IVSQLDMOStdObject
	{
		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06000CD7 RID: 3287
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06000CD8 RID: 3288
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06000CD9 RID: 3289
		// (set) Token: 0x06000CDA RID: 3290
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06000CDB RID: 3291
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06000CDC RID: 3292
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06000CDD RID: 3293
		// (set) Token: 0x06000CDE RID: 3294
		[DispId(10)]
		string DestServer { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06000CDF RID: 3295
		// (set) Token: 0x06000CE0 RID: 3296
		[DispId(11)]
		string DestLogin { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06000CE1 RID: 3297
		// (set) Token: 0x06000CE2 RID: 3298
		[DispId(12)]
		string DestPassword { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06000CE3 RID: 3299
		// (set) Token: 0x06000CE4 RID: 3300
		[DispId(13)]
		string DestDatabase { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06000CE5 RID: 3301
		// (set) Token: 0x06000CE6 RID: 3302
		[DispId(14)]
		SQLDMO_COPYDATA_TYPE CopyData { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06000CE7 RID: 3303
		// (set) Token: 0x06000CE8 RID: 3304
		[DispId(15)]
		bool CopySchema { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06000CE9 RID: 3305
		// (set) Token: 0x06000CEA RID: 3306
		[DispId(16)]
		bool CopyAllObjects { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06000CEB RID: 3307
		// (set) Token: 0x06000CEC RID: 3308
		[DispId(17)]
		bool CopyAllTables { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06000CED RID: 3309
		// (set) Token: 0x06000CEE RID: 3310
		[DispId(18)]
		bool CopyAllViews { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06000CEF RID: 3311
		// (set) Token: 0x06000CF0 RID: 3312
		[DispId(19)]
		bool CopyAllStoredProcedures { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06000CF1 RID: 3313
		// (set) Token: 0x06000CF2 RID: 3314
		[DispId(20)]
		bool CopyAllUserDefinedDatatypes { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06000CF3 RID: 3315
		// (set) Token: 0x06000CF4 RID: 3316
		[DispId(21)]
		bool CopyAllRules { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06000CF5 RID: 3317
		// (set) Token: 0x06000CF6 RID: 3318
		[DispId(22)]
		bool CopyAllDefaults { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06000CF7 RID: 3319
		// (set) Token: 0x06000CF8 RID: 3320
		[DispId(23)]
		bool CopyAllTriggers { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06000CF9 RID: 3321
		// (set) Token: 0x06000CFA RID: 3322
		[DispId(24)]
		bool IncludeDependencies { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06000CFB RID: 3323
		// (set) Token: 0x06000CFC RID: 3324
		[DispId(25)]
		bool IncludeUsers { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06000CFD RID: 3325
		// (set) Token: 0x06000CFE RID: 3326
		[DispId(26)]
		bool IncludeGroups { [DispId(26)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06000CFF RID: 3327
		// (set) Token: 0x06000D00 RID: 3328
		[DispId(27)]
		bool IncludeLogins { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06000D01 RID: 3329
		// (set) Token: 0x06000D02 RID: 3330
		[DispId(28)]
		bool DropDestObjectsFirst { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06000D03 RID: 3331
		// (set) Token: 0x06000D04 RID: 3332
		[DispId(29)]
		SQLDMO_SCRIPT_TYPE ScriptType { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06000D05 RID: 3333
		// (set) Token: 0x06000D06 RID: 3334
		[DispId(30)]
		bool DestUseTrustedConnection { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000D07 RID: 3335
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddObjectByName([MarshalAs(UnmanagedType.BStr)] [In] string ObjectName, [In] SQLDMO_OBJECT_TYPE ObjectType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Owner);

		// Token: 0x06000D08 RID: 3336
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddObject([MarshalAs(UnmanagedType.Interface)] [In] DBObject DBObject);

		// Token: 0x06000D09 RID: 3337
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		NameList ListObjectNames([In] SQLDMO_OBJECT_TYPE ObjectType);

		// Token: 0x06000D0A RID: 3338
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Abort();

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06000D0B RID: 3339
		// (set) Token: 0x06000D0C RID: 3340
		[DispId(31)]
		SQLDMO_SCRIPT2_TYPE Script2Type { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000D0D RID: 3341
		[TypeLibFunc(64)]
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string RetrieveErrors();

		// Token: 0x06000D0E RID: 3342
		[DispId(105)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string RetrieveWriteFileErrors();
	}
}
