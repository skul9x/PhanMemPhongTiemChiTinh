using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001E8 RID: 488
	[Guid("10021F00-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[ComSourceInterfaces("SQLDMO.BackupSink\0\0")]
	[TypeLibType(2)]
	[ComImport]
	public class BackupClass : _Backup, Backup, BackupSink_Event, _Backup2
	{
		// Token: 0x06002A38 RID: 10808
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern BackupClass();

		// Token: 0x17001516 RID: 5398
		// (get) Token: 0x06002A39 RID: 10809
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001517 RID: 5399
		// (get) Token: 0x06002A3A RID: 10810
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001518 RID: 5400
		// (get) Token: 0x06002A3B RID: 10811
		// (set) Token: 0x06002A3C RID: 10812
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001519 RID: 5401
		// (get) Token: 0x06002A3D RID: 10813
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700151A RID: 5402
		// (get) Token: 0x06002A3E RID: 10814
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700151B RID: 5403
		// (get) Token: 0x06002A3F RID: 10815
		// (set) Token: 0x06002A40 RID: 10816
		[DispId(9)]
		public virtual extern int PercentCompleteNotification { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700151C RID: 5404
		// (get) Token: 0x06002A41 RID: 10817
		// (set) Token: 0x06002A42 RID: 10818
		[DispId(10)]
		public virtual extern bool SkipTapeHeader { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700151D RID: 5405
		// (get) Token: 0x06002A43 RID: 10819
		// (set) Token: 0x06002A44 RID: 10820
		[DispId(11)]
		public virtual extern bool UnloadTapeAfter { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700151E RID: 5406
		// (get) Token: 0x06002A45 RID: 10821
		// (set) Token: 0x06002A46 RID: 10822
		[DispId(12)]
		public virtual extern string Database { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700151F RID: 5407
		// (get) Token: 0x06002A47 RID: 10823
		// (set) Token: 0x06002A48 RID: 10824
		[DispId(13)]
		public virtual extern string Files { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001520 RID: 5408
		// (get) Token: 0x06002A49 RID: 10825
		// (set) Token: 0x06002A4A RID: 10826
		[DispId(14)]
		public virtual extern string DatabaseFileGroups { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001521 RID: 5409
		// (get) Token: 0x06002A4B RID: 10827
		// (set) Token: 0x06002A4C RID: 10828
		[DispId(15)]
		public virtual extern string DatabaseFiles { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001522 RID: 5410
		// (get) Token: 0x06002A4D RID: 10829
		// (set) Token: 0x06002A4E RID: 10830
		[DispId(16)]
		public virtual extern SQLDMO_BACKUP_TYPE Action { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001523 RID: 5411
		// (get) Token: 0x06002A4F RID: 10831
		// (set) Token: 0x06002A50 RID: 10832
		[DispId(17)]
		public virtual extern string BackupSetName { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001524 RID: 5412
		// (get) Token: 0x06002A51 RID: 10833
		// (set) Token: 0x06002A52 RID: 10834
		[DispId(18)]
		public virtual extern string BackupSetDescription { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001525 RID: 5413
		// (get) Token: 0x06002A53 RID: 10835
		// (set) Token: 0x06002A54 RID: 10836
		[DispId(19)]
		public virtual extern bool Restart { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001526 RID: 5414
		// (get) Token: 0x06002A55 RID: 10837
		// (set) Token: 0x06002A56 RID: 10838
		[DispId(20)]
		public virtual extern SQLDMO_BACKUP_LOG_TYPE TruncateLog { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001527 RID: 5415
		// (get) Token: 0x06002A57 RID: 10839
		// (set) Token: 0x06002A58 RID: 10840
		[DispId(21)]
		public virtual extern int BlockSize { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001528 RID: 5416
		// (get) Token: 0x06002A59 RID: 10841
		// (set) Token: 0x06002A5A RID: 10842
		[DispId(22)]
		public virtual extern bool FormatMedia { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001529 RID: 5417
		// (get) Token: 0x06002A5B RID: 10843
		// (set) Token: 0x06002A5C RID: 10844
		[DispId(23)]
		public virtual extern string MediaName { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700152A RID: 5418
		// (get) Token: 0x06002A5D RID: 10845
		// (set) Token: 0x06002A5E RID: 10846
		[DispId(24)]
		public virtual extern string MediaDescription { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700152B RID: 5419
		// (get) Token: 0x06002A5F RID: 10847
		// (set) Token: 0x06002A60 RID: 10848
		[DispId(25)]
		public virtual extern string Devices { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700152C RID: 5420
		// (get) Token: 0x06002A61 RID: 10849
		// (set) Token: 0x06002A62 RID: 10850
		[DispId(26)]
		public virtual extern string Tapes { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700152D RID: 5421
		// (get) Token: 0x06002A63 RID: 10851
		// (set) Token: 0x06002A64 RID: 10852
		[DispId(27)]
		public virtual extern string Pipes { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700152E RID: 5422
		// (get) Token: 0x06002A65 RID: 10853
		// (set) Token: 0x06002A66 RID: 10854
		[DispId(28)]
		public virtual extern string ExpirationDate { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700152F RID: 5423
		// (get) Token: 0x06002A67 RID: 10855
		// (set) Token: 0x06002A68 RID: 10856
		[DispId(29)]
		public virtual extern bool Initialize { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001530 RID: 5424
		// (get) Token: 0x06002A69 RID: 10857
		// (set) Token: 0x06002A6A RID: 10858
		[DispId(30)]
		public virtual extern int RetainDays { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002A6B RID: 10859
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Abort();

		// Token: 0x06002A6C RID: 10860
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SQLBackup([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06002A6D RID: 10861
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateSQL();

		// Token: 0x17001531 RID: 5425
		// (get) Token: 0x06002A6E RID: 10862
		public virtual extern Application _Backup2_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001532 RID: 5426
		// (get) Token: 0x06002A6F RID: 10863
		public virtual extern _IVSQLDMOStdObject _Backup2_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001533 RID: 5427
		// (get) Token: 0x06002A70 RID: 10864
		// (set) Token: 0x06002A71 RID: 10865
		public virtual extern int _Backup2_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001534 RID: 5428
		// (get) Token: 0x06002A72 RID: 10866
		public virtual extern SQLDMO_OBJECT_TYPE _Backup2_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001535 RID: 5429
		// (get) Token: 0x06002A73 RID: 10867
		public virtual extern Properties _Backup2_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001536 RID: 5430
		// (get) Token: 0x06002A74 RID: 10868
		// (set) Token: 0x06002A75 RID: 10869
		public virtual extern int _Backup2_PercentCompleteNotification { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001537 RID: 5431
		// (get) Token: 0x06002A76 RID: 10870
		// (set) Token: 0x06002A77 RID: 10871
		public virtual extern bool _Backup2_SkipTapeHeader { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001538 RID: 5432
		// (get) Token: 0x06002A78 RID: 10872
		// (set) Token: 0x06002A79 RID: 10873
		public virtual extern bool _Backup2_UnloadTapeAfter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001539 RID: 5433
		// (get) Token: 0x06002A7A RID: 10874
		// (set) Token: 0x06002A7B RID: 10875
		public virtual extern string _Backup2_Database { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700153A RID: 5434
		// (get) Token: 0x06002A7C RID: 10876
		// (set) Token: 0x06002A7D RID: 10877
		public virtual extern string _Backup2_Files { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700153B RID: 5435
		// (get) Token: 0x06002A7E RID: 10878
		// (set) Token: 0x06002A7F RID: 10879
		public virtual extern string _Backup2_DatabaseFileGroups { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700153C RID: 5436
		// (get) Token: 0x06002A80 RID: 10880
		// (set) Token: 0x06002A81 RID: 10881
		public virtual extern string _Backup2_DatabaseFiles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700153D RID: 5437
		// (get) Token: 0x06002A82 RID: 10882
		// (set) Token: 0x06002A83 RID: 10883
		public virtual extern SQLDMO_BACKUP_TYPE _Backup2_Action { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700153E RID: 5438
		// (get) Token: 0x06002A84 RID: 10884
		// (set) Token: 0x06002A85 RID: 10885
		public virtual extern string _Backup2_BackupSetName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700153F RID: 5439
		// (get) Token: 0x06002A86 RID: 10886
		// (set) Token: 0x06002A87 RID: 10887
		public virtual extern string _Backup2_BackupSetDescription { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001540 RID: 5440
		// (get) Token: 0x06002A88 RID: 10888
		// (set) Token: 0x06002A89 RID: 10889
		public virtual extern bool _Backup2_Restart { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001541 RID: 5441
		// (get) Token: 0x06002A8A RID: 10890
		// (set) Token: 0x06002A8B RID: 10891
		public virtual extern SQLDMO_BACKUP_LOG_TYPE _Backup2_TruncateLog { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001542 RID: 5442
		// (get) Token: 0x06002A8C RID: 10892
		// (set) Token: 0x06002A8D RID: 10893
		public virtual extern int _Backup2_BlockSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001543 RID: 5443
		// (get) Token: 0x06002A8E RID: 10894
		// (set) Token: 0x06002A8F RID: 10895
		public virtual extern bool _Backup2_FormatMedia { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001544 RID: 5444
		// (get) Token: 0x06002A90 RID: 10896
		// (set) Token: 0x06002A91 RID: 10897
		public virtual extern string _Backup2_MediaName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001545 RID: 5445
		// (get) Token: 0x06002A92 RID: 10898
		// (set) Token: 0x06002A93 RID: 10899
		public virtual extern string _Backup2_MediaDescription { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001546 RID: 5446
		// (get) Token: 0x06002A94 RID: 10900
		// (set) Token: 0x06002A95 RID: 10901
		public virtual extern string _Backup2_Devices { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001547 RID: 5447
		// (get) Token: 0x06002A96 RID: 10902
		// (set) Token: 0x06002A97 RID: 10903
		public virtual extern string _Backup2_Tapes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001548 RID: 5448
		// (get) Token: 0x06002A98 RID: 10904
		// (set) Token: 0x06002A99 RID: 10905
		public virtual extern string _Backup2_Pipes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001549 RID: 5449
		// (get) Token: 0x06002A9A RID: 10906
		// (set) Token: 0x06002A9B RID: 10907
		public virtual extern string _Backup2_ExpirationDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700154A RID: 5450
		// (get) Token: 0x06002A9C RID: 10908
		// (set) Token: 0x06002A9D RID: 10909
		public virtual extern bool _Backup2_Initialize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700154B RID: 5451
		// (get) Token: 0x06002A9E RID: 10910
		// (set) Token: 0x06002A9F RID: 10911
		public virtual extern int _Backup2_RetainDays { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002AA0 RID: 10912
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Backup2_Abort();

		// Token: 0x06002AA1 RID: 10913
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Backup2_SQLBackup([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06002AA2 RID: 10914
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Backup2_GenerateSQL();

		// Token: 0x1700154C RID: 5452
		// (get) Token: 0x06002AA3 RID: 10915
		// (set) Token: 0x06002AA4 RID: 10916
		public virtual extern string Password { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700154D RID: 5453
		// (get) Token: 0x06002AA5 RID: 10917
		// (set) Token: 0x06002AA6 RID: 10918
		public virtual extern string MediaPassword { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700154E RID: 5454
		// (get) Token: 0x06002AA7 RID: 10919
		// (set) Token: 0x06002AA8 RID: 10920
		public virtual extern bool NoRewind { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06002AA9 RID: 10921
		// (remove) Token: 0x06002AAA RID: 10922
		public virtual extern event BackupSink_PercentCompleteEventHandler PercentComplete;

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06002AAB RID: 10923
		// (remove) Token: 0x06002AAC RID: 10924
		public virtual extern event BackupSink_NextMediaEventHandler NextMedia;

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x06002AAD RID: 10925
		// (remove) Token: 0x06002AAE RID: 10926
		public virtual extern event BackupSink_CompleteEventHandler Complete;
	}
}
