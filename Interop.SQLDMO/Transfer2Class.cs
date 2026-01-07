using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001E4 RID: 484
	[ComSourceInterfaces("SQLDMO.TransferSink\0\0")]
	[Guid("10021EC1-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class Transfer2Class : _Transfer2, Transfer2, TransferSink_Event, _Transfer
	{
		// Token: 0x06002974 RID: 10612
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern Transfer2Class();

		// Token: 0x170014BC RID: 5308
		// (get) Token: 0x06002975 RID: 10613
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014BD RID: 5309
		// (get) Token: 0x06002976 RID: 10614
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014BE RID: 5310
		// (get) Token: 0x06002977 RID: 10615
		// (set) Token: 0x06002978 RID: 10616
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014BF RID: 5311
		// (get) Token: 0x06002979 RID: 10617
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014C0 RID: 5312
		// (get) Token: 0x0600297A RID: 10618
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014C1 RID: 5313
		// (get) Token: 0x0600297B RID: 10619
		// (set) Token: 0x0600297C RID: 10620
		[DispId(10)]
		public virtual extern string DestServer { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014C2 RID: 5314
		// (get) Token: 0x0600297D RID: 10621
		// (set) Token: 0x0600297E RID: 10622
		[DispId(11)]
		public virtual extern string DestLogin { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014C3 RID: 5315
		// (get) Token: 0x0600297F RID: 10623
		// (set) Token: 0x06002980 RID: 10624
		[DispId(12)]
		public virtual extern string DestPassword { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014C4 RID: 5316
		// (get) Token: 0x06002981 RID: 10625
		// (set) Token: 0x06002982 RID: 10626
		[DispId(13)]
		public virtual extern string DestDatabase { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014C5 RID: 5317
		// (get) Token: 0x06002983 RID: 10627
		// (set) Token: 0x06002984 RID: 10628
		[DispId(14)]
		public virtual extern SQLDMO_COPYDATA_TYPE CopyData { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014C6 RID: 5318
		// (get) Token: 0x06002985 RID: 10629
		// (set) Token: 0x06002986 RID: 10630
		[DispId(15)]
		public virtual extern bool CopySchema { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014C7 RID: 5319
		// (get) Token: 0x06002987 RID: 10631
		// (set) Token: 0x06002988 RID: 10632
		[DispId(16)]
		public virtual extern bool CopyAllObjects { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014C8 RID: 5320
		// (get) Token: 0x06002989 RID: 10633
		// (set) Token: 0x0600298A RID: 10634
		[DispId(17)]
		public virtual extern bool CopyAllTables { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014C9 RID: 5321
		// (get) Token: 0x0600298B RID: 10635
		// (set) Token: 0x0600298C RID: 10636
		[DispId(18)]
		public virtual extern bool CopyAllViews { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014CA RID: 5322
		// (get) Token: 0x0600298D RID: 10637
		// (set) Token: 0x0600298E RID: 10638
		[DispId(19)]
		public virtual extern bool CopyAllStoredProcedures { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014CB RID: 5323
		// (get) Token: 0x0600298F RID: 10639
		// (set) Token: 0x06002990 RID: 10640
		[DispId(20)]
		public virtual extern bool CopyAllUserDefinedDatatypes { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014CC RID: 5324
		// (get) Token: 0x06002991 RID: 10641
		// (set) Token: 0x06002992 RID: 10642
		[DispId(21)]
		public virtual extern bool CopyAllRules { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014CD RID: 5325
		// (get) Token: 0x06002993 RID: 10643
		// (set) Token: 0x06002994 RID: 10644
		[DispId(22)]
		public virtual extern bool CopyAllDefaults { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014CE RID: 5326
		// (get) Token: 0x06002995 RID: 10645
		// (set) Token: 0x06002996 RID: 10646
		[DispId(23)]
		public virtual extern bool CopyAllTriggers { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014CF RID: 5327
		// (get) Token: 0x06002997 RID: 10647
		// (set) Token: 0x06002998 RID: 10648
		[DispId(24)]
		public virtual extern bool IncludeDependencies { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014D0 RID: 5328
		// (get) Token: 0x06002999 RID: 10649
		// (set) Token: 0x0600299A RID: 10650
		[DispId(25)]
		public virtual extern bool IncludeUsers { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014D1 RID: 5329
		// (get) Token: 0x0600299B RID: 10651
		// (set) Token: 0x0600299C RID: 10652
		[DispId(26)]
		public virtual extern bool IncludeGroups { [DispId(26)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014D2 RID: 5330
		// (get) Token: 0x0600299D RID: 10653
		// (set) Token: 0x0600299E RID: 10654
		[DispId(27)]
		public virtual extern bool IncludeLogins { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014D3 RID: 5331
		// (get) Token: 0x0600299F RID: 10655
		// (set) Token: 0x060029A0 RID: 10656
		[DispId(28)]
		public virtual extern bool DropDestObjectsFirst { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014D4 RID: 5332
		// (get) Token: 0x060029A1 RID: 10657
		// (set) Token: 0x060029A2 RID: 10658
		[DispId(29)]
		public virtual extern SQLDMO_SCRIPT_TYPE ScriptType { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014D5 RID: 5333
		// (get) Token: 0x060029A3 RID: 10659
		// (set) Token: 0x060029A4 RID: 10660
		[DispId(30)]
		public virtual extern bool DestUseTrustedConnection { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060029A5 RID: 10661
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddObjectByName([MarshalAs(UnmanagedType.BStr)] [In] string ObjectName, [In] SQLDMO_OBJECT_TYPE ObjectType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Owner);

		// Token: 0x060029A6 RID: 10662
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddObject([MarshalAs(UnmanagedType.Interface)] [In] DBObject DBObject);

		// Token: 0x060029A7 RID: 10663
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList ListObjectNames([In] SQLDMO_OBJECT_TYPE ObjectType);

		// Token: 0x060029A8 RID: 10664
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Abort();

		// Token: 0x170014D6 RID: 5334
		// (get) Token: 0x060029A9 RID: 10665
		// (set) Token: 0x060029AA RID: 10666
		[DispId(31)]
		public virtual extern SQLDMO_SCRIPT2_TYPE Script2Type { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060029AB RID: 10667
		[DispId(104)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string RetrieveErrors();

		// Token: 0x060029AC RID: 10668
		[TypeLibFunc(64)]
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string RetrieveWriteFileErrors();

		// Token: 0x170014D7 RID: 5335
		// (get) Token: 0x060029AD RID: 10669
		// (set) Token: 0x060029AE RID: 10670
		[DispId(32)]
		public virtual extern bool SourceTranslateChar { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014D8 RID: 5336
		// (get) Token: 0x060029AF RID: 10671
		// (set) Token: 0x060029B0 RID: 10672
		[DispId(33)]
		public virtual extern bool DestTranslateChar { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014D9 RID: 5337
		// (get) Token: 0x060029B1 RID: 10673
		// (set) Token: 0x060029B2 RID: 10674
		[DispId(34)]
		public virtual extern bool IncludeDB { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014DA RID: 5338
		// (get) Token: 0x060029B3 RID: 10675
		// (set) Token: 0x060029B4 RID: 10676
		[DispId(35)]
		public virtual extern bool CopyAllFunctions { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060029B5 RID: 10677
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveAllObjects();

		// Token: 0x170014DB RID: 5339
		// (get) Token: 0x060029B6 RID: 10678
		// (set) Token: 0x060029B7 RID: 10679
		[DispId(36)]
		public virtual extern bool UseCollation { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014DC RID: 5340
		// (get) Token: 0x060029B8 RID: 10680
		// (set) Token: 0x060029B9 RID: 10681
		[DispId(37)]
		public virtual extern bool UseDestTransaction { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014DD RID: 5341
		// (get) Token: 0x060029BA RID: 10682
		public virtual extern Application _Transfer_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014DE RID: 5342
		// (get) Token: 0x060029BB RID: 10683
		public virtual extern _IVSQLDMOStdObject _Transfer_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014DF RID: 5343
		// (get) Token: 0x060029BC RID: 10684
		// (set) Token: 0x060029BD RID: 10685
		public virtual extern int _Transfer_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014E0 RID: 5344
		// (get) Token: 0x060029BE RID: 10686
		public virtual extern SQLDMO_OBJECT_TYPE _Transfer_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014E1 RID: 5345
		// (get) Token: 0x060029BF RID: 10687
		public virtual extern Properties _Transfer_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014E2 RID: 5346
		// (get) Token: 0x060029C0 RID: 10688
		// (set) Token: 0x060029C1 RID: 10689
		public virtual extern string _Transfer_DestServer { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014E3 RID: 5347
		// (get) Token: 0x060029C2 RID: 10690
		// (set) Token: 0x060029C3 RID: 10691
		public virtual extern string _Transfer_DestLogin { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014E4 RID: 5348
		// (get) Token: 0x060029C4 RID: 10692
		// (set) Token: 0x060029C5 RID: 10693
		public virtual extern string _Transfer_DestPassword { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014E5 RID: 5349
		// (get) Token: 0x060029C6 RID: 10694
		// (set) Token: 0x060029C7 RID: 10695
		public virtual extern string _Transfer_DestDatabase { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170014E6 RID: 5350
		// (get) Token: 0x060029C8 RID: 10696
		// (set) Token: 0x060029C9 RID: 10697
		public virtual extern SQLDMO_COPYDATA_TYPE _Transfer_CopyData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014E7 RID: 5351
		// (get) Token: 0x060029CA RID: 10698
		// (set) Token: 0x060029CB RID: 10699
		public virtual extern bool _Transfer_CopySchema { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014E8 RID: 5352
		// (get) Token: 0x060029CC RID: 10700
		// (set) Token: 0x060029CD RID: 10701
		public virtual extern bool _Transfer_CopyAllObjects { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014E9 RID: 5353
		// (get) Token: 0x060029CE RID: 10702
		// (set) Token: 0x060029CF RID: 10703
		public virtual extern bool _Transfer_CopyAllTables { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014EA RID: 5354
		// (get) Token: 0x060029D0 RID: 10704
		// (set) Token: 0x060029D1 RID: 10705
		public virtual extern bool _Transfer_CopyAllViews { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014EB RID: 5355
		// (get) Token: 0x060029D2 RID: 10706
		// (set) Token: 0x060029D3 RID: 10707
		public virtual extern bool _Transfer_CopyAllStoredProcedures { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014EC RID: 5356
		// (get) Token: 0x060029D4 RID: 10708
		// (set) Token: 0x060029D5 RID: 10709
		public virtual extern bool _Transfer_CopyAllUserDefinedDatatypes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014ED RID: 5357
		// (get) Token: 0x060029D6 RID: 10710
		// (set) Token: 0x060029D7 RID: 10711
		public virtual extern bool _Transfer_CopyAllRules { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014EE RID: 5358
		// (get) Token: 0x060029D8 RID: 10712
		// (set) Token: 0x060029D9 RID: 10713
		public virtual extern bool _Transfer_CopyAllDefaults { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014EF RID: 5359
		// (get) Token: 0x060029DA RID: 10714
		// (set) Token: 0x060029DB RID: 10715
		public virtual extern bool _Transfer_CopyAllTriggers { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014F0 RID: 5360
		// (get) Token: 0x060029DC RID: 10716
		// (set) Token: 0x060029DD RID: 10717
		public virtual extern bool _Transfer_IncludeDependencies { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014F1 RID: 5361
		// (get) Token: 0x060029DE RID: 10718
		// (set) Token: 0x060029DF RID: 10719
		public virtual extern bool _Transfer_IncludeUsers { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014F2 RID: 5362
		// (get) Token: 0x060029E0 RID: 10720
		// (set) Token: 0x060029E1 RID: 10721
		public virtual extern bool _Transfer_IncludeGroups { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014F3 RID: 5363
		// (get) Token: 0x060029E2 RID: 10722
		// (set) Token: 0x060029E3 RID: 10723
		public virtual extern bool _Transfer_IncludeLogins { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014F4 RID: 5364
		// (get) Token: 0x060029E4 RID: 10724
		// (set) Token: 0x060029E5 RID: 10725
		public virtual extern bool _Transfer_DropDestObjectsFirst { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014F5 RID: 5365
		// (get) Token: 0x060029E6 RID: 10726
		// (set) Token: 0x060029E7 RID: 10727
		public virtual extern SQLDMO_SCRIPT_TYPE _Transfer_ScriptType { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014F6 RID: 5366
		// (get) Token: 0x060029E8 RID: 10728
		// (set) Token: 0x060029E9 RID: 10729
		public virtual extern bool _Transfer_DestUseTrustedConnection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060029EA RID: 10730
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Transfer_AddObjectByName([MarshalAs(UnmanagedType.BStr)] [In] string ObjectName, [In] SQLDMO_OBJECT_TYPE ObjectType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Owner);

		// Token: 0x060029EB RID: 10731
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Transfer_AddObject([MarshalAs(UnmanagedType.Interface)] [In] DBObject DBObject);

		// Token: 0x060029EC RID: 10732
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern NameList _Transfer_ListObjectNames([In] SQLDMO_OBJECT_TYPE ObjectType);

		// Token: 0x060029ED RID: 10733
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Transfer_Abort();

		// Token: 0x170014F7 RID: 5367
		// (get) Token: 0x060029EE RID: 10734
		// (set) Token: 0x060029EF RID: 10735
		public virtual extern SQLDMO_SCRIPT2_TYPE _Transfer_Script2Type { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060029F0 RID: 10736
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Transfer_RetrieveErrors();

		// Token: 0x060029F1 RID: 10737
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Transfer_RetrieveWriteFileErrors();

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x060029F2 RID: 10738
		// (remove) Token: 0x060029F3 RID: 10739
		public virtual extern event TransferSink_StatusMessageEventHandler StatusMessage;

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x060029F4 RID: 10740
		// (remove) Token: 0x060029F5 RID: 10741
		public virtual extern event TransferSink_PercentCompleteAtStepEventHandler PercentCompleteAtStep;

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x060029F6 RID: 10742
		// (remove) Token: 0x060029F7 RID: 10743
		public virtual extern event TransferSink_ScriptTransferPercentCompleteEventHandler ScriptTransferPercentComplete;

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x060029F8 RID: 10744
		// (remove) Token: 0x060029F9 RID: 10745
		public virtual extern event TransferSink_TransferPercentCompleteEventHandler TransferPercentComplete;
	}
}
