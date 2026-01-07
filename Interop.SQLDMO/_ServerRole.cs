using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001AC RID: 428
	[TypeLibType(4288)]
	[Guid("10022F06-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _ServerRole : _IVSQLDMOStdObject
	{
		// Token: 0x1700109B RID: 4251
		// (get) Token: 0x06002140 RID: 8512
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700109C RID: 4252
		// (get) Token: 0x06002141 RID: 8513
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700109D RID: 4253
		// (get) Token: 0x06002142 RID: 8514
		// (set) Token: 0x06002143 RID: 8515
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700109E RID: 4254
		// (get) Token: 0x06002144 RID: 8516
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700109F RID: 4255
		// (get) Token: 0x06002145 RID: 8517
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010A0 RID: 4256
		// (get) Token: 0x06002146 RID: 8518
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010A1 RID: 4257
		// (get) Token: 0x06002147 RID: 8519
		[DispId(10)]
		string FullName { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010A2 RID: 4258
		// (get) Token: 0x06002148 RID: 8520
		[DispId(11)]
		string Description { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002149 RID: 8521
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumServerRolePermission();

		// Token: 0x0600214A RID: 8522
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		QueryResults EnumServerRoleMember();

		// Token: 0x0600214B RID: 8523
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddMember([MarshalAs(UnmanagedType.BStr)] [In] string LoginName);

		// Token: 0x0600214C RID: 8524
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DropMember([MarshalAs(UnmanagedType.BStr)] [In] string LoginName);
	}
}
