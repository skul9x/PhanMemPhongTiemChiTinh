using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000119 RID: 281
	[Guid("10040506-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface AlertSystem : _IVSQLDMOStdObject
	{
		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x0600118C RID: 4492
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x0600118D RID: 4493
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x0600118E RID: 4494
		// (set) Token: 0x0600118F RID: 4495
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06001190 RID: 4496
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06001191 RID: 4497
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06001192 RID: 4498
		// (set) Token: 0x06001193 RID: 4499
		[DispId(10)]
		string FailSafeOperator { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06001194 RID: 4500
		// (set) Token: 0x06001195 RID: 4501
		[DispId(11)]
		SQLDMO_NOTIFY_TYPE NotificationMethod { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06001196 RID: 4502
		// (set) Token: 0x06001197 RID: 4503
		[DispId(12)]
		string ForwardingServer { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06001198 RID: 4504
		// (set) Token: 0x06001199 RID: 4505
		[DispId(13)]
		int ForwardingSeverity { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x0600119A RID: 4506
		// (set) Token: 0x0600119B RID: 4507
		[DispId(14)]
		string PagerToTemplate { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x0600119C RID: 4508
		// (set) Token: 0x0600119D RID: 4509
		[DispId(15)]
		string PagerCCTemplate { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x0600119E RID: 4510
		// (set) Token: 0x0600119F RID: 4511
		[DispId(16)]
		string PagerSubjectTemplate { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x060011A0 RID: 4512
		// (set) Token: 0x060011A1 RID: 4513
		[DispId(17)]
		bool PagerSendSubjectOnly { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060011A2 RID: 4514
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x060011A3 RID: 4515
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x060011A4 RID: 4516
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x060011A5 RID: 4517
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x060011A6 RID: 4518
		// (set) Token: 0x060011A7 RID: 4519
		[DispId(18)]
		bool ForwardAlways { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
