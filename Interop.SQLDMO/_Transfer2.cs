using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000E3 RID: 227
	[Guid("10021E16-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _Transfer2 : _Transfer
	{
		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06000D0F RID: 3343
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06000D10 RID: 3344
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06000D11 RID: 3345
		// (set) Token: 0x06000D12 RID: 3346
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06000D13 RID: 3347
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06000D14 RID: 3348
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06000D15 RID: 3349
		// (set) Token: 0x06000D16 RID: 3350
		[DispId(10)]
		string DestServer { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06000D17 RID: 3351
		// (set) Token: 0x06000D18 RID: 3352
		[DispId(11)]
		string DestLogin { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06000D19 RID: 3353
		// (set) Token: 0x06000D1A RID: 3354
		[DispId(12)]
		string DestPassword { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06000D1B RID: 3355
		// (set) Token: 0x06000D1C RID: 3356
		[DispId(13)]
		string DestDatabase { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06000D1D RID: 3357
		// (set) Token: 0x06000D1E RID: 3358
		[DispId(14)]
		SQLDMO_COPYDATA_TYPE CopyData { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06000D1F RID: 3359
		// (set) Token: 0x06000D20 RID: 3360
		[DispId(15)]
		bool CopySchema { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06000D21 RID: 3361
		// (set) Token: 0x06000D22 RID: 3362
		[DispId(16)]
		bool CopyAllObjects { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06000D23 RID: 3363
		// (set) Token: 0x06000D24 RID: 3364
		[DispId(17)]
		bool CopyAllTables { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06000D25 RID: 3365
		// (set) Token: 0x06000D26 RID: 3366
		[DispId(18)]
		bool CopyAllViews { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06000D27 RID: 3367
		// (set) Token: 0x06000D28 RID: 3368
		[DispId(19)]
		bool CopyAllStoredProcedures { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06000D29 RID: 3369
		// (set) Token: 0x06000D2A RID: 3370
		[DispId(20)]
		bool CopyAllUserDefinedDatatypes { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06000D2B RID: 3371
		// (set) Token: 0x06000D2C RID: 3372
		[DispId(21)]
		bool CopyAllRules { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x06000D2D RID: 3373
		// (set) Token: 0x06000D2E RID: 3374
		[DispId(22)]
		bool CopyAllDefaults { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06000D2F RID: 3375
		// (set) Token: 0x06000D30 RID: 3376
		[DispId(23)]
		bool CopyAllTriggers { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06000D31 RID: 3377
		// (set) Token: 0x06000D32 RID: 3378
		[DispId(24)]
		bool IncludeDependencies { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06000D33 RID: 3379
		// (set) Token: 0x06000D34 RID: 3380
		[DispId(25)]
		bool IncludeUsers { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06000D35 RID: 3381
		// (set) Token: 0x06000D36 RID: 3382
		[DispId(26)]
		bool IncludeGroups { [DispId(26)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06000D37 RID: 3383
		// (set) Token: 0x06000D38 RID: 3384
		[DispId(27)]
		bool IncludeLogins { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06000D39 RID: 3385
		// (set) Token: 0x06000D3A RID: 3386
		[DispId(28)]
		bool DropDestObjectsFirst { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06000D3B RID: 3387
		// (set) Token: 0x06000D3C RID: 3388
		[DispId(29)]
		SQLDMO_SCRIPT_TYPE ScriptType { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06000D3D RID: 3389
		// (set) Token: 0x06000D3E RID: 3390
		[DispId(30)]
		bool DestUseTrustedConnection { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000D3F RID: 3391
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddObjectByName([MarshalAs(UnmanagedType.BStr)] [In] string ObjectName, [In] SQLDMO_OBJECT_TYPE ObjectType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Owner);

		// Token: 0x06000D40 RID: 3392
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddObject([MarshalAs(UnmanagedType.Interface)] [In] DBObject DBObject);

		// Token: 0x06000D41 RID: 3393
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		NameList ListObjectNames([In] SQLDMO_OBJECT_TYPE ObjectType);

		// Token: 0x06000D42 RID: 3394
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Abort();

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06000D43 RID: 3395
		// (set) Token: 0x06000D44 RID: 3396
		[DispId(31)]
		SQLDMO_SCRIPT2_TYPE Script2Type { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000D45 RID: 3397
		[TypeLibFunc(64)]
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string RetrieveErrors();

		// Token: 0x06000D46 RID: 3398
		[TypeLibFunc(64)]
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string RetrieveWriteFileErrors();

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06000D47 RID: 3399
		// (set) Token: 0x06000D48 RID: 3400
		[DispId(32)]
		bool SourceTranslateChar { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06000D49 RID: 3401
		// (set) Token: 0x06000D4A RID: 3402
		[DispId(33)]
		bool DestTranslateChar { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06000D4B RID: 3403
		// (set) Token: 0x06000D4C RID: 3404
		[DispId(34)]
		bool IncludeDB { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06000D4D RID: 3405
		// (set) Token: 0x06000D4E RID: 3406
		[DispId(35)]
		bool CopyAllFunctions { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000D4F RID: 3407
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveAllObjects();

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06000D50 RID: 3408
		// (set) Token: 0x06000D51 RID: 3409
		[DispId(36)]
		bool UseCollation { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06000D52 RID: 3410
		// (set) Token: 0x06000D53 RID: 3411
		[DispId(37)]
		bool UseDestTransaction { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
