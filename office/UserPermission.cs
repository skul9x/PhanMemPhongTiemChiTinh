using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000FC RID: 252
	[DefaultMember("UserId")]
	[Guid("000C0375-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface UserPermission : _IMsoDispObj
	{
		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000878 RID: 2168
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000879 RID: 2169
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x0600087A RID: 2170
		[DispId(0)]
		[IndexerName("UserId")]
		string UserId { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x0600087B RID: 2171
		// (set) Token: 0x0600087C RID: 2172
		[DispId(1)]
		int Permission { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x0600087D RID: 2173
		// (set) Token: 0x0600087E RID: 2174
		[DispId(2)]
		object ExpirationDate { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x0600087F RID: 2175
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000880 RID: 2176
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();
	}
}
