using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001C1 RID: 449
	[TypeLibType(4288)]
	[Guid("10022906-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface Permission : _IVSQLDMOStdObject
	{
		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x06002310 RID: 8976
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x06002311 RID: 8977
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x06002312 RID: 8978
		// (set) Token: 0x06002313 RID: 8979
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x06002314 RID: 8980
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x06002315 RID: 8981
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x06002316 RID: 8982
		[DispId(12)]
		string PrivilegeTypeName { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x06002317 RID: 8983
		[DispId(13)]
		SQLDMO_PRIVILEGE_TYPE PrivilegeType { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x06002318 RID: 8984
		[DispId(14)]
		string ObjectName { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x06002319 RID: 8985
		[DispId(15)]
		string ObjectOwner { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x0600231A RID: 8986
		[DispId(16)]
		string ObjectTypeName { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x0600231B RID: 8987
		[DispId(17)]
		SQLDMO_OBJECT_TYPE ObjectType { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x0600231C RID: 8988
		[DispId(18)]
		int ObjectID { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x0600231D RID: 8989
		[DispId(19)]
		string Grantee { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x0600231E RID: 8990
		[DispId(20)]
		bool Granted { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600231F RID: 8991
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		SQLObjectList ListPrivilegeColumns();
	}
}
