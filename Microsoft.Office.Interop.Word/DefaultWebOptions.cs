using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000226 RID: 550
	[TypeLibType(4288)]
	[Guid("000209E3-0000-0000-C000-000000000046")]
	[ComImport]
	public interface DefaultWebOptions
	{
		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06001C09 RID: 7177
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x06001C0A RID: 7178
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06001C0B RID: 7179
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06001C0C RID: 7180
		// (set) Token: 0x06001C0D RID: 7181
		[DispId(1)]
		bool OptimizeForBrowser { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06001C0E RID: 7182
		// (set) Token: 0x06001C0F RID: 7183
		[DispId(2)]
		WdBrowserLevel BrowserLevel { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06001C10 RID: 7184
		// (set) Token: 0x06001C11 RID: 7185
		[DispId(3)]
		bool RelyOnCSS { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06001C12 RID: 7186
		// (set) Token: 0x06001C13 RID: 7187
		[DispId(4)]
		bool OrganizeInFolder { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x06001C14 RID: 7188
		// (set) Token: 0x06001C15 RID: 7189
		[DispId(5)]
		bool UpdateLinksOnSave { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06001C16 RID: 7190
		// (set) Token: 0x06001C17 RID: 7191
		[DispId(6)]
		bool UseLongFileNames { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06001C18 RID: 7192
		// (set) Token: 0x06001C19 RID: 7193
		[DispId(7)]
		bool CheckIfOfficeIsHTMLEditor { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06001C1A RID: 7194
		// (set) Token: 0x06001C1B RID: 7195
		[DispId(8)]
		bool CheckIfWordIsDefaultHTMLEditor { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x06001C1C RID: 7196
		// (set) Token: 0x06001C1D RID: 7197
		[DispId(9)]
		bool RelyOnVML { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06001C1E RID: 7198
		// (set) Token: 0x06001C1F RID: 7199
		[DispId(10)]
		bool AllowPNG { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06001C20 RID: 7200
		// (set) Token: 0x06001C21 RID: 7201
		[DispId(11)]
		MsoScreenSize ScreenSize { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06001C22 RID: 7202
		// (set) Token: 0x06001C23 RID: 7203
		[DispId(12)]
		int PixelsPerInch { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06001C24 RID: 7204
		// (set) Token: 0x06001C25 RID: 7205
		[DispId(13)]
		MsoEncoding Encoding { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06001C26 RID: 7206
		// (set) Token: 0x06001C27 RID: 7207
		[DispId(14)]
		bool AlwaysSaveInDefaultEncoding { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06001C28 RID: 7208
		[DispId(15)]
		WebPageFonts Fonts { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x06001C29 RID: 7209
		[DispId(16)]
		string FolderSuffix { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x06001C2A RID: 7210
		// (set) Token: 0x06001C2B RID: 7211
		[DispId(17)]
		MsoTargetBrowser TargetBrowser { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x06001C2C RID: 7212
		// (set) Token: 0x06001C2D RID: 7213
		[DispId(18)]
		bool SaveNewWebPagesAsWebArchives { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
