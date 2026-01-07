using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001B4 RID: 436
	[Guid("00024448-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface DefaultWebOptions
	{
		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x06001E83 RID: 7811
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x06001E84 RID: 7812
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x06001E85 RID: 7813
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x06001E86 RID: 7814
		// (set) Token: 0x06001E87 RID: 7815
		[DispId(1899)]
		bool RelyOnCSS { [DispId(1899)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1899)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x06001E88 RID: 7816
		// (set) Token: 0x06001E89 RID: 7817
		[DispId(1900)]
		bool SaveHiddenData { [DispId(1900)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1900)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x06001E8A RID: 7818
		// (set) Token: 0x06001E8B RID: 7819
		[DispId(1901)]
		bool LoadPictures { [DispId(1901)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1901)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x06001E8C RID: 7820
		// (set) Token: 0x06001E8D RID: 7821
		[DispId(1902)]
		bool OrganizeInFolder { [DispId(1902)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1902)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x06001E8E RID: 7822
		// (set) Token: 0x06001E8F RID: 7823
		[DispId(1903)]
		bool UpdateLinksOnSave { [DispId(1903)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1903)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x06001E90 RID: 7824
		// (set) Token: 0x06001E91 RID: 7825
		[DispId(1904)]
		bool UseLongFileNames { [DispId(1904)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1904)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED5 RID: 3797
		// (get) Token: 0x06001E92 RID: 7826
		// (set) Token: 0x06001E93 RID: 7827
		[DispId(1905)]
		bool CheckIfOfficeIsHTMLEditor { [DispId(1905)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1905)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED6 RID: 3798
		// (get) Token: 0x06001E94 RID: 7828
		// (set) Token: 0x06001E95 RID: 7829
		[DispId(1906)]
		bool DownloadComponents { [DispId(1906)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1906)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED7 RID: 3799
		// (get) Token: 0x06001E96 RID: 7830
		// (set) Token: 0x06001E97 RID: 7831
		[DispId(1907)]
		bool RelyOnVML { [DispId(1907)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1907)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x06001E98 RID: 7832
		// (set) Token: 0x06001E99 RID: 7833
		[DispId(1908)]
		bool AllowPNG { [DispId(1908)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1908)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x06001E9A RID: 7834
		// (set) Token: 0x06001E9B RID: 7835
		[DispId(1909)]
		MsoScreenSize ScreenSize { [DispId(1909)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1909)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x06001E9C RID: 7836
		// (set) Token: 0x06001E9D RID: 7837
		[DispId(1910)]
		int PixelsPerInch { [DispId(1910)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1910)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x06001E9E RID: 7838
		// (set) Token: 0x06001E9F RID: 7839
		[DispId(1911)]
		string LocationOfComponents { [DispId(1911)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1911)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EDC RID: 3804
		// (get) Token: 0x06001EA0 RID: 7840
		// (set) Token: 0x06001EA1 RID: 7841
		[DispId(1822)]
		MsoEncoding Encoding { [DispId(1822)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1822)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EDD RID: 3805
		// (get) Token: 0x06001EA2 RID: 7842
		// (set) Token: 0x06001EA3 RID: 7843
		[DispId(1912)]
		bool AlwaysSaveInDefaultEncoding { [DispId(1912)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1912)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EDE RID: 3806
		// (get) Token: 0x06001EA4 RID: 7844
		[DispId(1913)]
		WebPageFonts Fonts { [DispId(1913)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06001EA5 RID: 7845
		[DispId(1914)]
		string FolderSuffix { [DispId(1914)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x06001EA6 RID: 7846
		// (set) Token: 0x06001EA7 RID: 7847
		[DispId(2179)]
		MsoTargetBrowser TargetBrowser { [DispId(2179)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2179)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EE1 RID: 3809
		// (get) Token: 0x06001EA8 RID: 7848
		// (set) Token: 0x06001EA9 RID: 7849
		[DispId(2180)]
		bool SaveNewWebPagesAsWebArchives { [DispId(2180)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2180)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
