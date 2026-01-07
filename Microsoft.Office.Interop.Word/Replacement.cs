using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000D9 RID: 217
	[TypeLibType(4288)]
	[Guid("000209B1-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Replacement
	{
		// Token: 0x170002CA RID: 714
		// (get) Token: 0x0600055B RID: 1371
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x0600055C RID: 1372
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x0600055D RID: 1373
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x0600055E RID: 1374
		// (set) Token: 0x0600055F RID: 1375
		[DispId(10)]
		Font Font { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000560 RID: 1376
		// (set) Token: 0x06000561 RID: 1377
		[DispId(11)]
		ParagraphFormat ParagraphFormat { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000562 RID: 1378
		// (set) Token: 0x06000563 RID: 1379
		[DispId(12)]
		object Style { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000564 RID: 1380
		// (set) Token: 0x06000565 RID: 1381
		[DispId(15)]
		string Text { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000566 RID: 1382
		// (set) Token: 0x06000567 RID: 1383
		[DispId(16)]
		WdLanguageID LanguageID { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000568 RID: 1384
		// (set) Token: 0x06000569 RID: 1385
		[DispId(17)]
		int Highlight { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x0600056A RID: 1386
		[DispId(18)]
		Frame Frame { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x0600056B RID: 1387
		// (set) Token: 0x0600056C RID: 1388
		[DispId(19)]
		WdLanguageID LanguageIDFarEast { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600056D RID: 1389
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearFormatting();

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x0600056E RID: 1390
		// (set) Token: 0x0600056F RID: 1391
		[DispId(21)]
		int NoProofing { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
