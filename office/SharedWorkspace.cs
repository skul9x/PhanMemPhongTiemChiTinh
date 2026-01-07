using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000F0 RID: 240
	[TypeLibType(4288)]
	[DefaultMember("Name")]
	[Guid("000C0385-0000-0000-C000-000000000046")]
	[ComImport]
	public interface SharedWorkspace : _IMsoDispObj
	{
		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000847 RID: 2119
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000848 RID: 2120
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000849 RID: 2121
		// (set) Token: 0x0600084A RID: 2122
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600084B RID: 2123
		[DispId(1)]
		SharedWorkspaceMembers Members { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x0600084C RID: 2124
		[DispId(2)]
		SharedWorkspaceTasks Tasks { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x0600084D RID: 2125
		[DispId(3)]
		SharedWorkspaceFiles Files { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x0600084E RID: 2126
		[DispId(4)]
		SharedWorkspaceFolders Folders { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x0600084F RID: 2127
		[DispId(5)]
		SharedWorkspaceLinks Links { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000850 RID: 2128
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Refresh();

		// Token: 0x06000851 RID: 2129
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreateNew([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object URL, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name);

		// Token: 0x06000852 RID: 2130
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000853 RID: 2131
		[DispId(9)]
		object Parent { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000854 RID: 2132
		[DispId(10)]
		string URL { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000855 RID: 2133
		[DispId(11)]
		bool Connected { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000856 RID: 2134
		[DispId(12)]
		object LastRefreshed { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000857 RID: 2135
		// (set) Token: 0x06000858 RID: 2136
		[DispId(13)]
		string SourceURL { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000859 RID: 2137
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveDocument();

		// Token: 0x0600085A RID: 2138
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Disconnect();
	}
}
