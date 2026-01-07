using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000230 RID: 560
	[Guid("0002085C-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4112)]
	[ComImport]
	public interface Toolbar
	{
		// Token: 0x17001363 RID: 4963
		// (get) Token: 0x0600270A RID: 9994
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001364 RID: 4964
		// (get) Token: 0x0600270B RID: 9995
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001365 RID: 4965
		// (get) Token: 0x0600270C RID: 9996
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001366 RID: 4966
		// (get) Token: 0x0600270D RID: 9997
		[DispId(553)]
		bool BuiltIn { [DispId(553)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600270E RID: 9998
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001367 RID: 4967
		// (get) Token: 0x0600270F RID: 9999
		// (set) Token: 0x06002710 RID: 10000
		[DispId(123)]
		int Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001368 RID: 4968
		// (get) Token: 0x06002711 RID: 10001
		// (set) Token: 0x06002712 RID: 10002
		[DispId(127)]
		int Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001369 RID: 4969
		// (get) Token: 0x06002713 RID: 10003
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700136A RID: 4970
		// (get) Token: 0x06002714 RID: 10004
		// (set) Token: 0x06002715 RID: 10005
		[DispId(133)]
		int Position { [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700136B RID: 4971
		// (get) Token: 0x06002716 RID: 10006
		// (set) Token: 0x06002717 RID: 10007
		[DispId(176)]
		XlToolbarProtection Protection { [DispId(176)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(176)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002718 RID: 10008
		[DispId(555)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x1700136C RID: 4972
		// (get) Token: 0x06002719 RID: 10009
		[DispId(964)]
		ToolbarButtons ToolbarButtons { [DispId(964)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700136D RID: 4973
		// (get) Token: 0x0600271A RID: 10010
		// (set) Token: 0x0600271B RID: 10011
		[DispId(126)]
		int Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700136E RID: 4974
		// (get) Token: 0x0600271C RID: 10012
		// (set) Token: 0x0600271D RID: 10013
		[DispId(558)]
		bool Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700136F RID: 4975
		// (get) Token: 0x0600271E RID: 10014
		// (set) Token: 0x0600271F RID: 10015
		[DispId(122)]
		int Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
