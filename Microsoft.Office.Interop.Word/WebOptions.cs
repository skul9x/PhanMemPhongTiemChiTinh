using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000227 RID: 551
	[Guid("000209E4-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface WebOptions
	{
		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06001C2E RID: 7214
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x06001C2F RID: 7215
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x06001C30 RID: 7216
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x06001C31 RID: 7217
		// (set) Token: 0x06001C32 RID: 7218
		[DispId(1)]
		bool OptimizeForBrowser { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x06001C33 RID: 7219
		// (set) Token: 0x06001C34 RID: 7220
		[DispId(2)]
		WdBrowserLevel BrowserLevel { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x06001C35 RID: 7221
		// (set) Token: 0x06001C36 RID: 7222
		[DispId(3)]
		bool RelyOnCSS { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06001C37 RID: 7223
		// (set) Token: 0x06001C38 RID: 7224
		[DispId(4)]
		bool OrganizeInFolder { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06001C39 RID: 7225
		// (set) Token: 0x06001C3A RID: 7226
		[DispId(5)]
		bool UseLongFileNames { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06001C3B RID: 7227
		// (set) Token: 0x06001C3C RID: 7228
		[DispId(6)]
		bool RelyOnVML { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x06001C3D RID: 7229
		// (set) Token: 0x06001C3E RID: 7230
		[DispId(7)]
		bool AllowPNG { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x06001C3F RID: 7231
		// (set) Token: 0x06001C40 RID: 7232
		[DispId(8)]
		MsoScreenSize ScreenSize { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x06001C41 RID: 7233
		// (set) Token: 0x06001C42 RID: 7234
		[DispId(9)]
		int PixelsPerInch { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x06001C43 RID: 7235
		// (set) Token: 0x06001C44 RID: 7236
		[DispId(10)]
		MsoEncoding Encoding { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x06001C45 RID: 7237
		[DispId(11)]
		string FolderSuffix { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06001C46 RID: 7238
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UseDefaultFolderSuffix();

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x06001C47 RID: 7239
		// (set) Token: 0x06001C48 RID: 7240
		[DispId(12)]
		MsoTargetBrowser TargetBrowser { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
