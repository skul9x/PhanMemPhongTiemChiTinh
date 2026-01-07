using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000F9 RID: 249
	[DefaultMember("Modified")]
	[TypeLibType(4288)]
	[Guid("000C0387-0000-0000-C000-000000000046")]
	[ComImport]
	public interface DocumentLibraryVersion : _IMsoDispObj
	{
		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000867 RID: 2151
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000868 RID: 2152
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000869 RID: 2153
		[DispId(0)]
		[IndexerName("Modified")]
		object Modified { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x0600086A RID: 2154
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x0600086B RID: 2155
		[DispId(2)]
		object Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x0600086C RID: 2156
		[DispId(3)]
		string ModifiedBy { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x0600086D RID: 2157
		[DispId(4)]
		string Comments { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600086E RID: 2158
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x0600086F RID: 2159
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Open();

		// Token: 0x06000870 RID: 2160
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Restore();
	}
}
