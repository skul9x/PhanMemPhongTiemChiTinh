using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001EE RID: 494
	[Guid("10021FC1-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[ComSourceInterfaces("SQLDMO.BackupSink\0\0")]
	[TypeLibType(2)]
	[ComImport]
	public class Backup2Class : _Backup2, Backup2, BackupSink_Event, _Backup
	{
		// Token: 0x06002ABB RID: 10939
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern Backup2Class();

		// Token: 0x1700154F RID: 5455
		// (get) Token: 0x06002ABC RID: 10940
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001550 RID: 5456
		// (get) Token: 0x06002ABD RID: 10941
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001551 RID: 5457
		// (get) Token: 0x06002ABE RID: 10942
		// (set) Token: 0x06002ABF RID: 10943
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001552 RID: 5458
		// (get) Token: 0x06002AC0 RID: 10944
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001553 RID: 5459
		// (get) Token: 0x06002AC1 RID: 10945
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001554 RID: 5460
		// (get) Token: 0x06002AC2 RID: 10946
		// (set) Token: 0x06002AC3 RID: 10947
		[DispId(9)]
		public virtual extern int PercentCompleteNotification { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001555 RID: 5461
		// (get) Token: 0x06002AC4 RID: 10948
		// (set) Token: 0x06002AC5 RID: 10949
		[DispId(10)]
		public virtual extern bool SkipTapeHeader { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001556 RID: 5462
		// (get) Token: 0x06002AC6 RID: 10950
		// (set) Token: 0x06002AC7 RID: 10951
		[DispId(11)]
		public virtual extern bool UnloadTapeAfter { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001557 RID: 5463
		// (get) Token: 0x06002AC8 RID: 10952
		// (set) Token: 0x06002AC9 RID: 10953
		[DispId(12)]
		public virtual extern string Database { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001558 RID: 5464
		// (get) Token: 0x06002ACA RID: 10954
		// (set) Token: 0x06002ACB RID: 10955
		[DispId(13)]
		public virtual extern string Files { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001559 RID: 5465
		// (get) Token: 0x06002ACC RID: 10956
		// (set) Token: 0x06002ACD RID: 10957
		[DispId(14)]
		public virtual extern string DatabaseFileGroups { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700155A RID: 5466
		// (get) Token: 0x06002ACE RID: 10958
		// (set) Token: 0x06002ACF RID: 10959
		[DispId(15)]
		public virtual extern string DatabaseFiles { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700155B RID: 5467
		// (get) Token: 0x06002AD0 RID: 10960
		// (set) Token: 0x06002AD1 RID: 10961
		[DispId(16)]
		public virtual extern SQLDMO_BACKUP_TYPE Action { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700155C RID: 5468
		// (get) Token: 0x06002AD2 RID: 10962
		// (set) Token: 0x06002AD3 RID: 10963
		[DispId(17)]
		public virtual extern string BackupSetName { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700155D RID: 5469
		// (get) Token: 0x06002AD4 RID: 10964
		// (set) Token: 0x06002AD5 RID: 10965
		[DispId(18)]
		public virtual extern string BackupSetDescription { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700155E RID: 5470
		// (get) Token: 0x06002AD6 RID: 10966
		// (set) Token: 0x06002AD7 RID: 10967
		[DispId(19)]
		public virtual extern bool Restart { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700155F RID: 5471
		// (get) Token: 0x06002AD8 RID: 10968
		// (set) Token: 0x06002AD9 RID: 10969
		[DispId(20)]
		public virtual extern SQLDMO_BACKUP_LOG_TYPE TruncateLog { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001560 RID: 5472
		// (get) Token: 0x06002ADA RID: 10970
		// (set) Token: 0x06002ADB RID: 10971
		[DispId(21)]
		public virtual extern int BlockSize { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001561 RID: 5473
		// (get) Token: 0x06002ADC RID: 10972
		// (set) Token: 0x06002ADD RID: 10973
		[DispId(22)]
		public virtual extern bool FormatMedia { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001562 RID: 5474
		// (get) Token: 0x06002ADE RID: 10974
		// (set) Token: 0x06002ADF RID: 10975
		[DispId(23)]
		public virtual extern string MediaName { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001563 RID: 5475
		// (get) Token: 0x06002AE0 RID: 10976
		// (set) Token: 0x06002AE1 RID: 10977
		[DispId(24)]
		public virtual extern string MediaDescription { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001564 RID: 5476
		// (get) Token: 0x06002AE2 RID: 10978
		// (set) Token: 0x06002AE3 RID: 10979
		[DispId(25)]
		public virtual extern string Devices { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001565 RID: 5477
		// (get) Token: 0x06002AE4 RID: 10980
		// (set) Token: 0x06002AE5 RID: 10981
		[DispId(26)]
		public virtual extern string Tapes { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001566 RID: 5478
		// (get) Token: 0x06002AE6 RID: 10982
		// (set) Token: 0x06002AE7 RID: 10983
		[DispId(27)]
		public virtual extern string Pipes { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001567 RID: 5479
		// (get) Token: 0x06002AE8 RID: 10984
		// (set) Token: 0x06002AE9 RID: 10985
		[DispId(28)]
		public virtual extern string ExpirationDate { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001568 RID: 5480
		// (get) Token: 0x06002AEA RID: 10986
		// (set) Token: 0x06002AEB RID: 10987
		[DispId(29)]
		public virtual extern bool Initialize { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001569 RID: 5481
		// (get) Token: 0x06002AEC RID: 10988
		// (set) Token: 0x06002AED RID: 10989
		[DispId(30)]
		public virtual extern int RetainDays { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002AEE RID: 10990
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Abort();

		// Token: 0x06002AEF RID: 10991
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SQLBackup([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06002AF0 RID: 10992
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GenerateSQL();

		// Token: 0x1700156A RID: 5482
		// (get) Token: 0x06002AF1 RID: 10993
		// (set) Token: 0x06002AF2 RID: 10994
		[DispId(31)]
		public virtual extern string Password { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700156B RID: 5483
		// (get) Token: 0x06002AF3 RID: 10995
		// (set) Token: 0x06002AF4 RID: 10996
		[DispId(32)]
		public virtual extern string MediaPassword { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700156C RID: 5484
		// (get) Token: 0x06002AF5 RID: 10997
		// (set) Token: 0x06002AF6 RID: 10998
		[DispId(33)]
		public virtual extern bool NoRewind { [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700156D RID: 5485
		// (get) Token: 0x06002AF7 RID: 10999
		public virtual extern Application _Backup_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700156E RID: 5486
		// (get) Token: 0x06002AF8 RID: 11000
		public virtual extern _IVSQLDMOStdObject _Backup_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700156F RID: 5487
		// (get) Token: 0x06002AF9 RID: 11001
		// (set) Token: 0x06002AFA RID: 11002
		public virtual extern int _Backup_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001570 RID: 5488
		// (get) Token: 0x06002AFB RID: 11003
		public virtual extern SQLDMO_OBJECT_TYPE _Backup_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001571 RID: 5489
		// (get) Token: 0x06002AFC RID: 11004
		public virtual extern Properties _Backup_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001572 RID: 5490
		// (get) Token: 0x06002AFD RID: 11005
		// (set) Token: 0x06002AFE RID: 11006
		public virtual extern int _Backup_PercentCompleteNotification { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001573 RID: 5491
		// (get) Token: 0x06002AFF RID: 11007
		// (set) Token: 0x06002B00 RID: 11008
		public virtual extern bool _Backup_SkipTapeHeader { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001574 RID: 5492
		// (get) Token: 0x06002B01 RID: 11009
		// (set) Token: 0x06002B02 RID: 11010
		public virtual extern bool _Backup_UnloadTapeAfter { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001575 RID: 5493
		// (get) Token: 0x06002B03 RID: 11011
		// (set) Token: 0x06002B04 RID: 11012
		public virtual extern string _Backup_Database { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001576 RID: 5494
		// (get) Token: 0x06002B05 RID: 11013
		// (set) Token: 0x06002B06 RID: 11014
		public virtual extern string _Backup_Files { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001577 RID: 5495
		// (get) Token: 0x06002B07 RID: 11015
		// (set) Token: 0x06002B08 RID: 11016
		public virtual extern string _Backup_DatabaseFileGroups { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001578 RID: 5496
		// (get) Token: 0x06002B09 RID: 11017
		// (set) Token: 0x06002B0A RID: 11018
		public virtual extern string _Backup_DatabaseFiles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001579 RID: 5497
		// (get) Token: 0x06002B0B RID: 11019
		// (set) Token: 0x06002B0C RID: 11020
		public virtual extern SQLDMO_BACKUP_TYPE _Backup_Action { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700157A RID: 5498
		// (get) Token: 0x06002B0D RID: 11021
		// (set) Token: 0x06002B0E RID: 11022
		public virtual extern string _Backup_BackupSetName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700157B RID: 5499
		// (get) Token: 0x06002B0F RID: 11023
		// (set) Token: 0x06002B10 RID: 11024
		public virtual extern string _Backup_BackupSetDescription { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700157C RID: 5500
		// (get) Token: 0x06002B11 RID: 11025
		// (set) Token: 0x06002B12 RID: 11026
		public virtual extern bool _Backup_Restart { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700157D RID: 5501
		// (get) Token: 0x06002B13 RID: 11027
		// (set) Token: 0x06002B14 RID: 11028
		public virtual extern SQLDMO_BACKUP_LOG_TYPE _Backup_TruncateLog { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700157E RID: 5502
		// (get) Token: 0x06002B15 RID: 11029
		// (set) Token: 0x06002B16 RID: 11030
		public virtual extern int _Backup_BlockSize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700157F RID: 5503
		// (get) Token: 0x06002B17 RID: 11031
		// (set) Token: 0x06002B18 RID: 11032
		public virtual extern bool _Backup_FormatMedia { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001580 RID: 5504
		// (get) Token: 0x06002B19 RID: 11033
		// (set) Token: 0x06002B1A RID: 11034
		public virtual extern string _Backup_MediaName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001581 RID: 5505
		// (get) Token: 0x06002B1B RID: 11035
		// (set) Token: 0x06002B1C RID: 11036
		public virtual extern string _Backup_MediaDescription { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001582 RID: 5506
		// (get) Token: 0x06002B1D RID: 11037
		// (set) Token: 0x06002B1E RID: 11038
		public virtual extern string _Backup_Devices { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001583 RID: 5507
		// (get) Token: 0x06002B1F RID: 11039
		// (set) Token: 0x06002B20 RID: 11040
		public virtual extern string _Backup_Tapes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001584 RID: 5508
		// (get) Token: 0x06002B21 RID: 11041
		// (set) Token: 0x06002B22 RID: 11042
		public virtual extern string _Backup_Pipes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001585 RID: 5509
		// (get) Token: 0x06002B23 RID: 11043
		// (set) Token: 0x06002B24 RID: 11044
		public virtual extern string _Backup_ExpirationDate { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001586 RID: 5510
		// (get) Token: 0x06002B25 RID: 11045
		// (set) Token: 0x06002B26 RID: 11046
		public virtual extern bool _Backup_Initialize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001587 RID: 5511
		// (get) Token: 0x06002B27 RID: 11047
		// (set) Token: 0x06002B28 RID: 11048
		public virtual extern int _Backup_RetainDays { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002B29 RID: 11049
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Backup_Abort();

		// Token: 0x06002B2A RID: 11050
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Backup_SQLBackup([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06002B2B RID: 11051
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _Backup_GenerateSQL();

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x06002B2C RID: 11052
		// (remove) Token: 0x06002B2D RID: 11053
		public virtual extern event BackupSink_PercentCompleteEventHandler PercentComplete;

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x06002B2E RID: 11054
		// (remove) Token: 0x06002B2F RID: 11055
		public virtual extern event BackupSink_NextMediaEventHandler NextMedia;

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x06002B30 RID: 11056
		// (remove) Token: 0x06002B31 RID: 11057
		public virtual extern event BackupSink_CompleteEventHandler Complete;
	}
}
