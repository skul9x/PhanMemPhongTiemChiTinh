using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001C0 RID: 448
	[Guid("10021906-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _RegisteredServer : _IVSQLDMOStdObject
	{
		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x060022FC RID: 8956
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x060022FD RID: 8957
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x060022FE RID: 8958
		// (set) Token: 0x060022FF RID: 8959
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x06002300 RID: 8960
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x06002301 RID: 8961
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x06002302 RID: 8962
		// (set) Token: 0x06002303 RID: 8963
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x06002304 RID: 8964
		// (set) Token: 0x06002305 RID: 8965
		[DispId(10)]
		string Login { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x06002306 RID: 8966
		// (set) Token: 0x06002307 RID: 8967
		[DispId(11)]
		string Password { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x06002308 RID: 8968
		// (set) Token: 0x06002309 RID: 8969
		[DispId(12)]
		int UseTrustedConnection { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x0600230A RID: 8970
		[DispId(13)]
		int VersionMajor { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001185 RID: 4485
		// (get) Token: 0x0600230B RID: 8971
		[DispId(14)]
		int VersionMinor { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001186 RID: 4486
		// (get) Token: 0x0600230C RID: 8972
		[DispId(15)]
		bool SaLogin { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x0600230D RID: 8973
		// (set) Token: 0x0600230E RID: 8974
		[DispId(16)]
		int PersistFlags { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600230F RID: 8975
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();
	}
}
