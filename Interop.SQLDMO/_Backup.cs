using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001C2 RID: 450
	[TypeLibType(4288)]
	[Guid("10021F06-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _Backup : _IVSQLDMOStdObject
	{
		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x06002320 RID: 8992
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x06002321 RID: 8993
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x06002322 RID: 8994
		// (set) Token: 0x06002323 RID: 8995
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001199 RID: 4505
		// (get) Token: 0x06002324 RID: 8996
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700119A RID: 4506
		// (get) Token: 0x06002325 RID: 8997
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x06002326 RID: 8998
		// (set) Token: 0x06002327 RID: 8999
		[DispId(9)]
		int PercentCompleteNotification { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x06002328 RID: 9000
		// (set) Token: 0x06002329 RID: 9001
		[DispId(10)]
		bool SkipTapeHeader { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x0600232A RID: 9002
		// (set) Token: 0x0600232B RID: 9003
		[DispId(11)]
		bool UnloadTapeAfter { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x0600232C RID: 9004
		// (set) Token: 0x0600232D RID: 9005
		[DispId(12)]
		string Database { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x0600232E RID: 9006
		// (set) Token: 0x0600232F RID: 9007
		[DispId(13)]
		string Files { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x06002330 RID: 9008
		// (set) Token: 0x06002331 RID: 9009
		[DispId(14)]
		string DatabaseFileGroups { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x06002332 RID: 9010
		// (set) Token: 0x06002333 RID: 9011
		[DispId(15)]
		string DatabaseFiles { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x06002334 RID: 9012
		// (set) Token: 0x06002335 RID: 9013
		[DispId(16)]
		SQLDMO_BACKUP_TYPE Action { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x06002336 RID: 9014
		// (set) Token: 0x06002337 RID: 9015
		[DispId(17)]
		string BackupSetName { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x06002338 RID: 9016
		// (set) Token: 0x06002339 RID: 9017
		[DispId(18)]
		string BackupSetDescription { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x0600233A RID: 9018
		// (set) Token: 0x0600233B RID: 9019
		[DispId(19)]
		bool Restart { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x0600233C RID: 9020
		// (set) Token: 0x0600233D RID: 9021
		[DispId(20)]
		SQLDMO_BACKUP_LOG_TYPE TruncateLog { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x0600233E RID: 9022
		// (set) Token: 0x0600233F RID: 9023
		[DispId(21)]
		int BlockSize { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x06002340 RID: 9024
		// (set) Token: 0x06002341 RID: 9025
		[DispId(22)]
		bool FormatMedia { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x06002342 RID: 9026
		// (set) Token: 0x06002343 RID: 9027
		[DispId(23)]
		string MediaName { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x06002344 RID: 9028
		// (set) Token: 0x06002345 RID: 9029
		[DispId(24)]
		string MediaDescription { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x06002346 RID: 9030
		// (set) Token: 0x06002347 RID: 9031
		[DispId(25)]
		string Devices { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x06002348 RID: 9032
		// (set) Token: 0x06002349 RID: 9033
		[DispId(26)]
		string Tapes { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x0600234A RID: 9034
		// (set) Token: 0x0600234B RID: 9035
		[DispId(27)]
		string Pipes { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011AE RID: 4526
		// (get) Token: 0x0600234C RID: 9036
		// (set) Token: 0x0600234D RID: 9037
		[DispId(28)]
		string ExpirationDate { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x0600234E RID: 9038
		// (set) Token: 0x0600234F RID: 9039
		[DispId(29)]
		bool Initialize { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x06002350 RID: 9040
		// (set) Token: 0x06002351 RID: 9041
		[DispId(30)]
		int RetainDays { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002352 RID: 9042
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Abort();

		// Token: 0x06002353 RID: 9043
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SQLBackup([MarshalAs(UnmanagedType.Interface)] [In] _SQLServer ServerObject);

		// Token: 0x06002354 RID: 9044
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateSQL();
	}
}
