using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x02000136 RID: 310
	[TypeLibType(4288)]
	[Guid("10041106-E260-11CF-AE68-00AA004A34D5")]
	[ComImport]
	public interface _TargetServerGroup : _IVSQLDMOStdObject
	{
		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06001447 RID: 5191
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06001448 RID: 5192
		[DispId(2)]
		_IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06001449 RID: 5193
		// (set) Token: 0x0600144A RID: 5194
		[DispId(3)]
		int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x0600144B RID: 5195
		[DispId(4)]
		SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x0600144C RID: 5196
		[DispId(7)]
		Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x0600144D RID: 5197
		// (set) Token: 0x0600144E RID: 5198
		[DispId(9)]
		string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x0600144F RID: 5199
		[DispId(10)]
		int GroupID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001450 RID: 5200
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001451 RID: 5201
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeginAlter();

		// Token: 0x06001452 RID: 5202
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoAlter();

		// Token: 0x06001453 RID: 5203
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAlter();

		// Token: 0x06001454 RID: 5204
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x06001455 RID: 5205
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		NameList ListMemberServers();

		// Token: 0x06001456 RID: 5206
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddMemberServer([MarshalAs(UnmanagedType.BStr)] [In] string Val);

		// Token: 0x06001457 RID: 5207
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveMemberServer([MarshalAs(UnmanagedType.BStr)] [In] string Val);
	}
}
