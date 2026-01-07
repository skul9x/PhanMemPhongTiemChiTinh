using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020000D3 RID: 211
	[Guid("10022606-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TransactionLog : _IVSQLDMOStdObject
	{
		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06000B8D RID: 2957
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06000B8E RID: 2958
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06000B8F RID: 2959
		// (set) Token: 0x06000B90 RID: 2960
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06000B91 RID: 2961
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06000B92 RID: 2962
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06000B93 RID: 2963
		[DispId(10)]
		string CreateDate { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06000B94 RID: 2964
		[DispId(11)]
		string LastBackup { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06000B95 RID: 2965
		[DispId(12)]
		int Size { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06000B96 RID: 2966
		[DispId(13)]
		int SpaceAvailable { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06000B97 RID: 2967
		[DispId(14)]
		float SpaceAvailableInMB { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06000B98 RID: 2968
		[DispId(15)]
		int SpaceAllocatedOnFiles { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000B99 RID: 2969
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Truncate();

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06000B9A RID: 2970
		[DispId(16)]
		LogFiles LogFiles { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
