using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000237 RID: 567
	[Guid("00020864-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4112)]
	[ComImport]
	public interface MenuBar
	{
		// Token: 0x17001397 RID: 5015
		// (get) Token: 0x0600277B RID: 10107
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001398 RID: 5016
		// (get) Token: 0x0600277C RID: 10108
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001399 RID: 5017
		// (get) Token: 0x0600277D RID: 10109
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600277E RID: 10110
		[DispId(304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x1700139A RID: 5018
		// (get) Token: 0x0600277F RID: 10111
		[DispId(553)]
		bool BuiltIn { [DispId(553)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700139B RID: 5019
		// (get) Token: 0x06002780 RID: 10112
		// (set) Token: 0x06002781 RID: 10113
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06002782 RID: 10114
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x1700139C RID: 5020
		// (get) Token: 0x06002783 RID: 10115
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700139D RID: 5021
		// (get) Token: 0x06002784 RID: 10116
		[DispId(591)]
		Menus Menus { [DispId(591)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002785 RID: 10117
		[DispId(555)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Reset();
	}
}
