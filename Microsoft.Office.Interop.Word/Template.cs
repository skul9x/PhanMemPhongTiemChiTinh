using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Vbe.Interop;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000C9 RID: 201
	[TypeLibType(4288)]
	[DefaultMember("Name")]
	[Guid("0002096A-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Template
	{
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600031C RID: 796
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600031D RID: 797
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600031E RID: 798
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600031F RID: 799
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000320 RID: 800
		[DispId(1)]
		string Path { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000321 RID: 801
		[DispId(2)]
		AutoTextEntries AutoTextEntries { [TypeLibFunc(64)] [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000322 RID: 802
		// (set) Token: 0x06000323 RID: 803
		[DispId(4)]
		WdLanguageID LanguageID { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000324 RID: 804
		// (set) Token: 0x06000325 RID: 805
		[DispId(5)]
		bool Saved { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000326 RID: 806
		[DispId(6)]
		WdTemplateType Type { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000327 RID: 807
		[DispId(7)]
		string FullName { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000328 RID: 808
		[DispId(8)]
		object BuiltInDocumentProperties { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000329 RID: 809
		[DispId(9)]
		object CustomDocumentProperties { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600032A RID: 810
		[DispId(10)]
		ListTemplates ListTemplates { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600032B RID: 811
		// (set) Token: 0x0600032C RID: 812
		[DispId(11)]
		WdLanguageID LanguageIDFarEast { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x0600032D RID: 813
		[DispId(99)]
		VBProject VBProject { [DispId(99)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x0600032E RID: 814
		// (set) Token: 0x0600032F RID: 815
		[DispId(12)]
		bool KerningByAlgorithm { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000330 RID: 816
		// (set) Token: 0x06000331 RID: 817
		[DispId(13)]
		WdJustificationMode JustificationMode { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000332 RID: 818
		// (set) Token: 0x06000333 RID: 819
		[DispId(14)]
		WdFarEastLineBreakLevel FarEastLineBreakLevel { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000334 RID: 820
		// (set) Token: 0x06000335 RID: 821
		[DispId(15)]
		string NoLineBreakBefore { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000336 RID: 822
		// (set) Token: 0x06000337 RID: 823
		[DispId(16)]
		string NoLineBreakAfter { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000338 RID: 824
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document OpenAsDocument();

		// Token: 0x06000339 RID: 825
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save();

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600033A RID: 826
		// (set) Token: 0x0600033B RID: 827
		[DispId(17)]
		int NoProofing { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600033C RID: 828
		// (set) Token: 0x0600033D RID: 829
		[DispId(18)]
		WdFarEastLineBreakLanguageID FarEastLineBreakLanguage { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600033E RID: 830
		[DispId(19)]
		BuildingBlockEntries BuildingBlockEntries { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600033F RID: 831
		[DispId(20)]
		BuildingBlockTypes BuildingBlockTypes { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
