using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001E3 RID: 483
	[Guid("10022916-E260-11CF-AE68-00AA004A34D5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Permission2 : Permission
	{
		// Token: 0x170014AD RID: 5293
		// (get) Token: 0x06002963 RID: 10595
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014AE RID: 5294
		// (get) Token: 0x06002964 RID: 10596
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014AF RID: 5295
		// (get) Token: 0x06002965 RID: 10597
		// (set) Token: 0x06002966 RID: 10598
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170014B0 RID: 5296
		// (get) Token: 0x06002967 RID: 10599
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014B1 RID: 5297
		// (get) Token: 0x06002968 RID: 10600
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170014B2 RID: 5298
		// (get) Token: 0x06002969 RID: 10601
		[DispId(12)]
		string PrivilegeTypeName { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170014B3 RID: 5299
		// (get) Token: 0x0600296A RID: 10602
		[DispId(13)]
		SQLDMO_PRIVILEGE_TYPE PrivilegeType { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014B4 RID: 5300
		// (get) Token: 0x0600296B RID: 10603
		[DispId(14)]
		string ObjectName { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170014B5 RID: 5301
		// (get) Token: 0x0600296C RID: 10604
		[DispId(15)]
		string ObjectOwner { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170014B6 RID: 5302
		// (get) Token: 0x0600296D RID: 10605
		[DispId(16)]
		string ObjectTypeName { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170014B7 RID: 5303
		// (get) Token: 0x0600296E RID: 10606
		[DispId(17)]
		SQLDMO_OBJECT_TYPE ObjectType { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014B8 RID: 5304
		// (get) Token: 0x0600296F RID: 10607
		[DispId(18)]
		int ObjectID { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170014B9 RID: 5305
		// (get) Token: 0x06002970 RID: 10608
		[DispId(19)]
		string Grantee { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170014BA RID: 5306
		// (get) Token: 0x06002971 RID: 10609
		[DispId(20)]
		bool Granted { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002972 RID: 10610
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListPrivilegeColumns();

		// Token: 0x170014BB RID: 5307
		// (get) Token: 0x06002973 RID: 10611
		[DispId(21)]
		bool GrantedGranted { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
