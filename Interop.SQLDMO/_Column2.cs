using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000090 RID: 144
	[TypeLibType(4288)]
	[Guid("10020516-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _Column2 : _Column
	{
		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000512 RID: 1298
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000513 RID: 1299
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000514 RID: 1300
		// (set) Token: 0x06000515 RID: 1301
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000516 RID: 1302
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000517 RID: 1303
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000518 RID: 1304
		// (set) Token: 0x06000519 RID: 1305
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x0600051A RID: 1306
		// (set) Token: 0x0600051B RID: 1307
		[DispId(10)]
		int IdentityIncrement { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600051C RID: 1308
		// (set) Token: 0x0600051D RID: 1309
		[DispId(11)]
		int IdentitySeed { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600051E RID: 1310
		[DispId(12)]
		DRIDefault DRIDefault { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600051F RID: 1311
		[DispId(13)]
		bool InPrimaryKey { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000520 RID: 1312
		// (set) Token: 0x06000521 RID: 1313
		[DispId(14)]
		string Datatype { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000522 RID: 1314
		[DispId(15)]
		string PhysicalDatatype { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000523 RID: 1315
		// (set) Token: 0x06000524 RID: 1316
		[DispId(16)]
		int Length { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000525 RID: 1317
		// (set) Token: 0x06000526 RID: 1318
		[DispId(17)]
		string Default { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000527 RID: 1319
		// (set) Token: 0x06000528 RID: 1320
		[DispId(18)]
		string Rule { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000529 RID: 1321
		// (set) Token: 0x0600052A RID: 1322
		[DispId(19)]
		bool AllowNulls { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x0600052B RID: 1323
		[DispId(20)]
		int ID { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600052C RID: 1324
		// (set) Token: 0x0600052D RID: 1325
		[DispId(21)]
		bool Identity { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600052E RID: 1326
		// (set) Token: 0x0600052F RID: 1327
		[DispId(22)]
		int NumericPrecision { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000530 RID: 1328
		// (set) Token: 0x06000531 RID: 1329
		[DispId(23)]
		int NumericScale { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000532 RID: 1330
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06000533 RID: 1331
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListKeys();

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000534 RID: 1332
		// (set) Token: 0x06000535 RID: 1333
		[DispId(24)]
		bool IsRowGuidCol { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000536 RID: 1334
		// (set) Token: 0x06000537 RID: 1335
		[DispId(25)]
		bool IsComputed { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000538 RID: 1336
		// (set) Token: 0x06000539 RID: 1337
		[DispId(26)]
		string ComputedText { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600053A RID: 1338
		// (set) Token: 0x0600053B RID: 1339
		[DispId(27)]
		bool NotForRepl { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600053C RID: 1340
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateStatisticsWith([In] SQLDMO_STAT_SCAN_TYPE ScanType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScanNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReCompute);

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600053D RID: 1341
		// (set) Token: 0x0600053E RID: 1342
		[DispId(28)]
		bool FullTextIndex { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600053F RID: 1343
		[DispId(29)]
		bool AnsiPaddingStatus { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000540 RID: 1344
		[DispId(30)]
		string DefaultOwner { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000541 RID: 1345
		[DispId(31)]
		string RuleOwner { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000542 RID: 1346
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BindDefault([MarshalAs(UnmanagedType.BStr)] [In] string DefaultOwner, [MarshalAs(UnmanagedType.BStr)] [In] string DefaultName, [In] bool Bind);

		// Token: 0x06000543 RID: 1347
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BindRule([MarshalAs(UnmanagedType.BStr)] [In] string RuleOwner, [MarshalAs(UnmanagedType.BStr)] [In] string RuleName, [In] bool Bind);

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000544 RID: 1348
		// (set) Token: 0x06000545 RID: 1349
		[DispId(32)]
		string Collation { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000546 RID: 1350
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFullTextIndexWithOptions([In] bool Index, [In] int LanguageID = -1, [MarshalAs(UnmanagedType.BStr)] [In] string ColumnType = "0");

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000547 RID: 1351
		[DispId(33)]
		string FullTextImageColumnType { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000548 RID: 1352
		[DispId(34)]
		int FullTextColumnLanguageID { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000549 RID: 1353
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AlterDataType([MarshalAs(UnmanagedType.BStr)] [In] string Datatype, [In] int Length = -1, [In] int Precision = -1, [In] int Scale = -1);
	}
}
