using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000A6 RID: 166
	[DefaultMember("State")]
	[Guid("000C0356-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface HTMLProject : _IMsoDispObj
	{
		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000623 RID: 1571
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000624 RID: 1572
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000625 RID: 1573
		[DispId(0)]
		[IndexerName("State")]
		MsoHTMLProjectState State { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000626 RID: 1574
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshProject([In] bool Refresh = true);

		// Token: 0x06000627 RID: 1575
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshDocument([In] bool Refresh = true);

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000628 RID: 1576
		[DispId(3)]
		HTMLProjectItems HTMLProjectItems { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000629 RID: 1577
		[DispId(4)]
		object Parent { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600062A RID: 1578
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open([In] MsoHTMLProjectOpen OpenKind = (MsoHTMLProjectOpen)0);
	}
}
