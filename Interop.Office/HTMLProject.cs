using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x020000A6 RID: 166
	[Guid("000C0356-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("State")]
	[ComImport]
	public interface HTMLProject : _IMsoDispObj
	{
		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060005EB RID: 1515
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060005EC RID: 1516
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060005ED RID: 1517
		[DispId(0)]
		[IndexerName("State")]
		MsoHTMLProjectState State { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060005EE RID: 1518
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshProject([In] bool Refresh = true);

		// Token: 0x060005EF RID: 1519
		[DispId(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshDocument([In] bool Refresh = true);

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060005F0 RID: 1520
		[DispId(3)]
		HTMLProjectItems HTMLProjectItems { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060005F1 RID: 1521
		[DispId(4)]
		object Parent { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060005F2 RID: 1522
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open([In] MsoHTMLProjectOpen OpenKind = (MsoHTMLProjectOpen)0);
	}
}
