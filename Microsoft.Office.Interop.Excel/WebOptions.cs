using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001B5 RID: 437
	[TypeLibType(4288)]
	[Guid("00024449-0000-0000-C000-000000000046")]
	[ComImport]
	public interface WebOptions
	{
		// Token: 0x17000EE2 RID: 3810
		// (get) Token: 0x06001EAA RID: 7850
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EE3 RID: 3811
		// (get) Token: 0x06001EAB RID: 7851
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x06001EAC RID: 7852
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x06001EAD RID: 7853
		// (set) Token: 0x06001EAE RID: 7854
		[DispId(1899)]
		bool RelyOnCSS { [DispId(1899)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1899)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x06001EAF RID: 7855
		// (set) Token: 0x06001EB0 RID: 7856
		[DispId(1902)]
		bool OrganizeInFolder { [DispId(1902)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1902)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x06001EB1 RID: 7857
		// (set) Token: 0x06001EB2 RID: 7858
		[DispId(1904)]
		bool UseLongFileNames { [DispId(1904)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1904)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x06001EB3 RID: 7859
		// (set) Token: 0x06001EB4 RID: 7860
		[DispId(1906)]
		bool DownloadComponents { [DispId(1906)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1906)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x06001EB5 RID: 7861
		// (set) Token: 0x06001EB6 RID: 7862
		[DispId(1907)]
		bool RelyOnVML { [DispId(1907)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1907)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x06001EB7 RID: 7863
		// (set) Token: 0x06001EB8 RID: 7864
		[DispId(1908)]
		bool AllowPNG { [DispId(1908)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1908)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x06001EB9 RID: 7865
		// (set) Token: 0x06001EBA RID: 7866
		[DispId(1909)]
		MsoScreenSize ScreenSize { [DispId(1909)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1909)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x06001EBB RID: 7867
		// (set) Token: 0x06001EBC RID: 7868
		[DispId(1910)]
		int PixelsPerInch { [DispId(1910)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1910)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x06001EBD RID: 7869
		// (set) Token: 0x06001EBE RID: 7870
		[DispId(1911)]
		string LocationOfComponents { [DispId(1911)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1911)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x06001EBF RID: 7871
		// (set) Token: 0x06001EC0 RID: 7872
		[DispId(1822)]
		MsoEncoding Encoding { [DispId(1822)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x06001EC1 RID: 7873
		[DispId(1914)]
		string FolderSuffix { [DispId(1914)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001EC2 RID: 7874
		[DispId(1915)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UseDefaultFolderSuffix();

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x06001EC3 RID: 7875
		// (set) Token: 0x06001EC4 RID: 7876
		[DispId(2179)]
		MsoTargetBrowser TargetBrowser { [DispId(2179)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2179)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
