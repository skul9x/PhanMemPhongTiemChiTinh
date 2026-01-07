using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using VBIDE;

namespace Word
{
	// Token: 0x020000C9 RID: 201
	[TypeLibType(4288)]
	[Guid("0002096A-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[ComImport]
	public interface Template
	{
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000224 RID: 548
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000225 RID: 549
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000226 RID: 550
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000227 RID: 551
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000228 RID: 552
		[DispId(1)]
		string Path { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000229 RID: 553
		[DispId(2)]
		AutoTextEntries AutoTextEntries { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600022A RID: 554
		// (set) Token: 0x0600022B RID: 555
		[DispId(4)]
		WdLanguageID LanguageID { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600022C RID: 556
		// (set) Token: 0x0600022D RID: 557
		[DispId(5)]
		bool Saved { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x0600022E RID: 558
		[DispId(6)]
		WdTemplateType Type { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600022F RID: 559
		[DispId(7)]
		string FullName { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000230 RID: 560
		[DispId(8)]
		object BuiltInDocumentProperties { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000231 RID: 561
		[DispId(9)]
		object CustomDocumentProperties { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000232 RID: 562
		[DispId(10)]
		ListTemplates ListTemplates { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000233 RID: 563
		// (set) Token: 0x06000234 RID: 564
		[DispId(11)]
		WdLanguageID LanguageIDFarEast { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000235 RID: 565
		[DispId(99)]
		VBProject VBProject { [DispId(99)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000236 RID: 566
		// (set) Token: 0x06000237 RID: 567
		[DispId(12)]
		bool KerningByAlgorithm { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000238 RID: 568
		// (set) Token: 0x06000239 RID: 569
		[DispId(13)]
		WdJustificationMode JustificationMode { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600023A RID: 570
		// (set) Token: 0x0600023B RID: 571
		[DispId(14)]
		WdFarEastLineBreakLevel FarEastLineBreakLevel { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x0600023C RID: 572
		// (set) Token: 0x0600023D RID: 573
		[DispId(15)]
		string NoLineBreakBefore { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x0600023E RID: 574
		// (set) Token: 0x0600023F RID: 575
		[DispId(16)]
		string NoLineBreakAfter { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000240 RID: 576
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Document OpenAsDocument();

		// Token: 0x06000241 RID: 577
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save();

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000242 RID: 578
		// (set) Token: 0x06000243 RID: 579
		[DispId(17)]
		int NoProofing { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000244 RID: 580
		// (set) Token: 0x06000245 RID: 581
		[DispId(18)]
		WdFarEastLineBreakLanguageID FarEastLineBreakLanguage { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
