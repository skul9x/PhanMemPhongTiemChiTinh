using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000F8 RID: 248
	[DefaultMember("Status")]
	[Guid("000C0386-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Sync : _IMsoDispObj
	{
		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x0600085B RID: 2139
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x0600085C RID: 2140
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x0600085D RID: 2141
		[DispId(0)]
		[IndexerName("Status")]
		MsoSyncStatusType Status { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x0600085E RID: 2142
		[DispId(1)]
		string WorkspaceLastChangedBy { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x0600085F RID: 2143
		[DispId(2)]
		object LastSyncTime { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06000860 RID: 2144
		[DispId(4)]
		MsoSyncErrorType ErrorType { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000861 RID: 2145
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void GetUpdate();

		// Token: 0x06000862 RID: 2146
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PutUpdate();

		// Token: 0x06000863 RID: 2147
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenVersion([In] MsoSyncVersionType SyncVersionType);

		// Token: 0x06000864 RID: 2148
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResolveConflict([In] MsoSyncConflictResolutionType SyncConflictResolution);

		// Token: 0x06000865 RID: 2149
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unsuspend();

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000866 RID: 2150
		[DispId(14)]
		object Parent { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
