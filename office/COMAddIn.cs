using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000087 RID: 135
	[Guid("000C033A-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Description")]
	[ComImport]
	public interface COMAddIn : _IMsoDispObj
	{
		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060004F6 RID: 1270
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060004F7 RID: 1271
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060004F8 RID: 1272
		// (set) Token: 0x060004F9 RID: 1273
		[DispId(0)]
		[IndexerName("Description")]
		string Description { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060004FA RID: 1274
		[DispId(3)]
		string ProgId { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060004FB RID: 1275
		[DispId(4)]
		string Guid { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060004FC RID: 1276
		// (set) Token: 0x060004FD RID: 1277
		[DispId(6)]
		bool Connect { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060004FE RID: 1278
		// (set) Token: 0x060004FF RID: 1279
		[DispId(7)]
		object Object { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.IDispatch)] [param: In] set; }

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000500 RID: 1280
		[DispId(8)]
		object Parent { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
