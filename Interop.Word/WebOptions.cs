using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x020001DC RID: 476
	[TypeLibType(4288)]
	[Guid("000209E4-0000-0000-C000-000000000046")]
	[ComImport]
	public interface WebOptions
	{
		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x060015A2 RID: 5538
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x060015A3 RID: 5539
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x060015A4 RID: 5540
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x060015A5 RID: 5541
		// (set) Token: 0x060015A6 RID: 5542
		[DispId(1)]
		bool OptimizeForBrowser { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x060015A7 RID: 5543
		// (set) Token: 0x060015A8 RID: 5544
		[DispId(2)]
		WdBrowserLevel BrowserLevel { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x060015A9 RID: 5545
		// (set) Token: 0x060015AA RID: 5546
		[DispId(3)]
		bool RelyOnCSS { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x060015AB RID: 5547
		// (set) Token: 0x060015AC RID: 5548
		[DispId(4)]
		bool OrganizeInFolder { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x060015AD RID: 5549
		// (set) Token: 0x060015AE RID: 5550
		[DispId(5)]
		bool UseLongFileNames { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x060015AF RID: 5551
		// (set) Token: 0x060015B0 RID: 5552
		[DispId(6)]
		bool RelyOnVML { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x060015B1 RID: 5553
		// (set) Token: 0x060015B2 RID: 5554
		[DispId(7)]
		bool AllowPNG { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x060015B3 RID: 5555
		// (set) Token: 0x060015B4 RID: 5556
		[DispId(8)]
		MsoScreenSize ScreenSize { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x060015B5 RID: 5557
		// (set) Token: 0x060015B6 RID: 5558
		[DispId(9)]
		int PixelsPerInch { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x060015B7 RID: 5559
		// (set) Token: 0x060015B8 RID: 5560
		[DispId(10)]
		MsoEncoding Encoding { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x060015B9 RID: 5561
		[DispId(11)]
		string FolderSuffix { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060015BA RID: 5562
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UseDefaultFolderSuffix();
	}
}
