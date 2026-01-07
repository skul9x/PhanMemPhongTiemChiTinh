using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000E8 RID: 232
	[DefaultMember("Title")]
	[Guid("000C0379-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SharedWorkspaceTask : _IMsoDispObj
	{
		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x060007F5 RID: 2037
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x060007F6 RID: 2038
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x060007F7 RID: 2039
		// (set) Token: 0x060007F8 RID: 2040
		[DispId(0)]
		[IndexerName("Title")]
		string Title { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x060007F9 RID: 2041
		// (set) Token: 0x060007FA RID: 2042
		[DispId(1)]
		string AssignedTo { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x060007FB RID: 2043
		// (set) Token: 0x060007FC RID: 2044
		[DispId(2)]
		MsoSharedWorkspaceTaskStatus Status { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x060007FD RID: 2045
		// (set) Token: 0x060007FE RID: 2046
		[DispId(3)]
		MsoSharedWorkspaceTaskPriority Priority { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x060007FF RID: 2047
		// (set) Token: 0x06000800 RID: 2048
		[DispId(4)]
		string Description { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000801 RID: 2049
		// (set) Token: 0x06000802 RID: 2050
		[DispId(5)]
		object DueDate { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000803 RID: 2051
		[DispId(6)]
		string CreatedBy { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000804 RID: 2052
		[DispId(7)]
		object CreatedDate { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000805 RID: 2053
		[DispId(8)]
		string ModifiedBy { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000806 RID: 2054
		[DispId(9)]
		object ModifiedDate { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06000807 RID: 2055
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save();

		// Token: 0x06000808 RID: 2056
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000809 RID: 2057
		[DispId(12)]
		object Parent { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
