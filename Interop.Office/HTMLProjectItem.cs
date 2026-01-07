using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x020000A4 RID: 164
	[Guid("000C0358-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Name")]
	[ComImport]
	public interface HTMLProjectItem : _IMsoDispObj
	{
		// Token: 0x17000336 RID: 822
		// (get) Token: 0x060005DB RID: 1499
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x060005DC RID: 1500
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060005DD RID: 1501
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x060005DE RID: 1502
		[DispId(4)]
		bool IsOpen { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060005DF RID: 1503
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LoadFromFile([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x060005E0 RID: 1504
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Open([In] MsoHTMLProjectOpen OpenKind = (MsoHTMLProjectOpen)0);

		// Token: 0x060005E1 RID: 1505
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveCopyAs([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x060005E2 RID: 1506
		// (set) Token: 0x060005E3 RID: 1507
		[DispId(8)]
		string Text { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x060005E4 RID: 1508
		[DispId(10)]
		object Parent { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
