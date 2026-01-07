using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x020001DB RID: 475
	[TypeLibType(4288)]
	[Guid("000209E3-0000-0000-C000-000000000046")]
	[ComImport]
	public interface DefaultWebOptions
	{
		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06001581 RID: 5505
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06001582 RID: 5506
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06001583 RID: 5507
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06001584 RID: 5508
		// (set) Token: 0x06001585 RID: 5509
		[DispId(1)]
		bool OptimizeForBrowser { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06001586 RID: 5510
		// (set) Token: 0x06001587 RID: 5511
		[DispId(2)]
		WdBrowserLevel BrowserLevel { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06001588 RID: 5512
		// (set) Token: 0x06001589 RID: 5513
		[DispId(3)]
		bool RelyOnCSS { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x0600158A RID: 5514
		// (set) Token: 0x0600158B RID: 5515
		[DispId(4)]
		bool OrganizeInFolder { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x0600158C RID: 5516
		// (set) Token: 0x0600158D RID: 5517
		[DispId(5)]
		bool UpdateLinksOnSave { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x0600158E RID: 5518
		// (set) Token: 0x0600158F RID: 5519
		[DispId(6)]
		bool UseLongFileNames { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06001590 RID: 5520
		// (set) Token: 0x06001591 RID: 5521
		[DispId(7)]
		bool CheckIfOfficeIsHTMLEditor { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06001592 RID: 5522
		// (set) Token: 0x06001593 RID: 5523
		[DispId(8)]
		bool CheckIfWordIsDefaultHTMLEditor { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06001594 RID: 5524
		// (set) Token: 0x06001595 RID: 5525
		[DispId(9)]
		bool RelyOnVML { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06001596 RID: 5526
		// (set) Token: 0x06001597 RID: 5527
		[DispId(10)]
		bool AllowPNG { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06001598 RID: 5528
		// (set) Token: 0x06001599 RID: 5529
		[DispId(11)]
		MsoScreenSize ScreenSize { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x0600159A RID: 5530
		// (set) Token: 0x0600159B RID: 5531
		[DispId(12)]
		int PixelsPerInch { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x0600159C RID: 5532
		// (set) Token: 0x0600159D RID: 5533
		[DispId(13)]
		MsoEncoding Encoding { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x0600159E RID: 5534
		// (set) Token: 0x0600159F RID: 5535
		[DispId(14)]
		bool AlwaysSaveInDefaultEncoding { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x060015A0 RID: 5536
		[DispId(15)]
		WebPageFonts Fonts { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x060015A1 RID: 5537
		[DispId(16)]
		string FolderSuffix { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
