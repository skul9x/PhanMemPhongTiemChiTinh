using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000AD RID: 173
	[DefaultMember("Item")]
	[Guid("000C0362-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface FileDialog : _IMsoDispObj
	{
		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000649 RID: 1609
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x0600064A RID: 1610
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x0600064B RID: 1611
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x0600064C RID: 1612
		[DispId(1610809345)]
		FileDialogFilters Filters { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x0600064D RID: 1613
		// (set) Token: 0x0600064E RID: 1614
		[DispId(1610809346)]
		int FilterIndex { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x0600064F RID: 1615
		// (set) Token: 0x06000650 RID: 1616
		[DispId(1610809348)]
		string Title { [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809348)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000651 RID: 1617
		// (set) Token: 0x06000652 RID: 1618
		[DispId(1610809350)]
		string ButtonName { [DispId(1610809350)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809350)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000653 RID: 1619
		// (set) Token: 0x06000654 RID: 1620
		[DispId(1610809352)]
		bool AllowMultiSelect { [DispId(1610809352)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809352)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000655 RID: 1621
		// (set) Token: 0x06000656 RID: 1622
		[DispId(1610809354)]
		MsoFileDialogView InitialView { [DispId(1610809354)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809354)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000657 RID: 1623
		// (set) Token: 0x06000658 RID: 1624
		[DispId(1610809356)]
		string InitialFileName { [DispId(1610809356)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809356)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000659 RID: 1625
		[DispId(1610809358)]
		FileDialogSelectedItems SelectedItems { [DispId(1610809358)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x0600065A RID: 1626
		[DispId(1610809359)]
		MsoFileDialogType DialogType { [DispId(1610809359)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x0600065B RID: 1627
		[DispId(0)]
		string Item { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600065C RID: 1628
		[DispId(1610809361)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int Show();

		// Token: 0x0600065D RID: 1629
		[DispId(1610809362)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute();
	}
}
