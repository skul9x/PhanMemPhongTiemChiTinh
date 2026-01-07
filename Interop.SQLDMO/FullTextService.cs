using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001B6 RID: 438
	[Guid("10023606-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface FullTextService : _IVSQLDMOStdObject
	{
		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x0600220D RID: 8717
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x0600220E RID: 8718
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x0600220F RID: 8719
		// (set) Token: 0x06002210 RID: 8720
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001104 RID: 4356
		// (get) Token: 0x06002211 RID: 8721
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001105 RID: 4357
		// (get) Token: 0x06002212 RID: 8722
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001106 RID: 4358
		// (get) Token: 0x06002213 RID: 8723
		[DispId(9)]
		SQLDMO_SVCSTATUS_TYPE Status { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x06002214 RID: 8724
		[DispId(10)]
		string DefaultPath { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x06002215 RID: 8725
		// (set) Token: 0x06002216 RID: 8726
		[DispId(11)]
		int ResourceUsage { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x06002217 RID: 8727
		// (set) Token: 0x06002218 RID: 8728
		[DispId(12)]
		int ConnectTimeout { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x06002219 RID: 8729
		[DispId(13)]
		bool IsFullTextInstalled { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600221A RID: 8730
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Start();

		// Token: 0x0600221B RID: 8731
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Stop();

		// Token: 0x0600221C RID: 8732
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CleanUp();
	}
}
