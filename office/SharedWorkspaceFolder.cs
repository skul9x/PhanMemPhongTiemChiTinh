using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000EC RID: 236
	[DefaultMember("FolderName")]
	[Guid("000C037D-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SharedWorkspaceFolder : _IMsoDispObj
	{
		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000823 RID: 2083
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000824 RID: 2084
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000825 RID: 2085
		[DispId(0)]
		[IndexerName("FolderName")]
		string FolderName { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000826 RID: 2086
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DeleteEventIfFolderContainsFiles);

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000827 RID: 2087
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
