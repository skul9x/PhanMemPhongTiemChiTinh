using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200016F RID: 367
	[Guid("10031306-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _DistributionDatabase : _IVSQLDMOStdObject
	{
		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06001903 RID: 6403
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06001904 RID: 6404
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x06001905 RID: 6405
		// (set) Token: 0x06001906 RID: 6406
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x06001907 RID: 6407
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x06001908 RID: 6408
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x06001909 RID: 6409
		// (set) Token: 0x0600190A RID: 6410
		[DispId(10)]
		string Name { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x0600190B RID: 6411
		// (set) Token: 0x0600190C RID: 6412
		[DispId(14)]
		int MinDistributionRetention { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x0600190D RID: 6413
		// (set) Token: 0x0600190E RID: 6414
		[DispId(15)]
		int MaxDistributionRetention { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x0600190F RID: 6415
		// (set) Token: 0x06001910 RID: 6416
		[DispId(16)]
		int HistoryRetention { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x06001911 RID: 6417
		[DispId(17)]
		string HistoryCleanupTaskName { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x06001912 RID: 6418
		[DispId(18)]
		string DistributionCleanupTaskName { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x06001913 RID: 6419
		[DispId(20)]
		SQLDMO_TASKSTATUS_TYPE AgentsStatus { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06001914 RID: 6420
		// (set) Token: 0x06001915 RID: 6421
		[DispId(21)]
		string DataFolder { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06001916 RID: 6422
		// (set) Token: 0x06001917 RID: 6423
		[DispId(22)]
		string DataFile { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06001918 RID: 6424
		// (set) Token: 0x06001919 RID: 6425
		[DispId(23)]
		int DataFileSize { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x0600191A RID: 6426
		// (set) Token: 0x0600191B RID: 6427
		[DispId(24)]
		string LogFolder { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x0600191C RID: 6428
		// (set) Token: 0x0600191D RID: 6429
		[DispId(25)]
		string LogFile { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x0600191E RID: 6430
		// (set) Token: 0x0600191F RID: 6431
		[DispId(26)]
		int LogFileSize { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C75 RID: 3189
		// (set) Token: 0x06001920 RID: 6432
		[DispId(27)]
		SQLDMO_SECURITY_TYPE SecurityMode { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C76 RID: 3190
		// (set) Token: 0x06001921 RID: 6433
		[DispId(28)]
		string StandardLogin { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C77 RID: 3191
		// (set) Token: 0x06001922 RID: 6434
		[DispId(29)]
		string StandardPassword { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001923 RID: 6435
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001924 RID: 6436
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x06001925 RID: 6437
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001926 RID: 6438
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001927 RID: 6439
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001928 RID: 6440
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string Script([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ScriptFilePath);
	}
}
