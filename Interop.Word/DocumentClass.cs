using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;
using VBIDE;

namespace Word
{
	// Token: 0x02000191 RID: 401
	[ComSourceInterfaces("Word.DocumentEvents\0\0")]
	[Guid("00020906-0000-0000-C000-000000000046")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[DefaultMember("Name")]
	[ComImport]
	public class DocumentClass : _Document, Document, DocumentEvents_Event
	{
		// Token: 0x06001306 RID: 4870
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DocumentClass();

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06001307 RID: 4871
		[DispId(0)]
		[IndexerName("Name")]
		public virtual extern string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06001308 RID: 4872
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06001309 RID: 4873
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x0600130A RID: 4874
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x0600130B RID: 4875
		[DispId(1000)]
		public virtual extern object BuiltInDocumentProperties { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x0600130C RID: 4876
		[DispId(2)]
		public virtual extern object CustomDocumentProperties { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x0600130D RID: 4877
		[DispId(3)]
		public virtual extern string Path { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x0600130E RID: 4878
		[DispId(4)]
		public virtual extern Bookmarks Bookmarks { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x0600130F RID: 4879
		[DispId(6)]
		public virtual extern Tables Tables { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06001310 RID: 4880
		[DispId(7)]
		public virtual extern Footnotes Footnotes { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06001311 RID: 4881
		[DispId(8)]
		public virtual extern Endnotes Endnotes { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06001312 RID: 4882
		[DispId(9)]
		public virtual extern Comments Comments { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06001313 RID: 4883
		[DispId(10)]
		public virtual extern WdDocumentType Type { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06001314 RID: 4884
		// (set) Token: 0x06001315 RID: 4885
		[DispId(11)]
		public virtual extern bool AutoHyphenation { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06001316 RID: 4886
		// (set) Token: 0x06001317 RID: 4887
		[DispId(12)]
		public virtual extern bool HyphenateCaps { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06001318 RID: 4888
		// (set) Token: 0x06001319 RID: 4889
		[DispId(13)]
		public virtual extern int HyphenationZone { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x0600131A RID: 4890
		// (set) Token: 0x0600131B RID: 4891
		[DispId(14)]
		public virtual extern int ConsecutiveHyphensLimit { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x0600131C RID: 4892
		[DispId(15)]
		public virtual extern Sections Sections { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x0600131D RID: 4893
		[DispId(16)]
		public virtual extern Paragraphs Paragraphs { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x0600131E RID: 4894
		[DispId(17)]
		public virtual extern Words Words { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x0600131F RID: 4895
		[DispId(18)]
		public virtual extern Sentences Sentences { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06001320 RID: 4896
		[DispId(19)]
		public virtual extern Characters Characters { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06001321 RID: 4897
		[DispId(20)]
		public virtual extern Fields Fields { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06001322 RID: 4898
		[DispId(21)]
		public virtual extern FormFields FormFields { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x06001323 RID: 4899
		[DispId(22)]
		public virtual extern Styles Styles { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06001324 RID: 4900
		[DispId(23)]
		public virtual extern Frames Frames { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x06001325 RID: 4901
		[DispId(25)]
		public virtual extern TablesOfFigures TablesOfFigures { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06001326 RID: 4902
		[DispId(26)]
		public virtual extern Variables Variables { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06001327 RID: 4903
		[DispId(27)]
		public virtual extern MailMerge MailMerge { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06001328 RID: 4904
		[DispId(28)]
		public virtual extern Envelope Envelope { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x06001329 RID: 4905
		[DispId(29)]
		public virtual extern string FullName { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x0600132A RID: 4906
		[DispId(30)]
		public virtual extern Revisions Revisions { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x0600132B RID: 4907
		[DispId(31)]
		public virtual extern TablesOfContents TablesOfContents { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x0600132C RID: 4908
		[DispId(32)]
		public virtual extern TablesOfAuthorities TablesOfAuthorities { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x0600132D RID: 4909
		// (set) Token: 0x0600132E RID: 4910
		[DispId(1101)]
		public virtual extern PageSetup PageSetup { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x0600132F RID: 4911
		[DispId(34)]
		public virtual extern Windows Windows { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x06001330 RID: 4912
		// (set) Token: 0x06001331 RID: 4913
		[DispId(35)]
		public virtual extern bool HasRoutingSlip { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x06001332 RID: 4914
		[DispId(36)]
		public virtual extern RoutingSlip RoutingSlip { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x06001333 RID: 4915
		[DispId(37)]
		public virtual extern bool Routed { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06001334 RID: 4916
		[DispId(38)]
		public virtual extern TablesOfAuthoritiesCategories TablesOfAuthoritiesCategories { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06001335 RID: 4917
		[DispId(39)]
		public virtual extern Indexes Indexes { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06001336 RID: 4918
		// (set) Token: 0x06001337 RID: 4919
		[DispId(40)]
		public virtual extern bool Saved { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06001338 RID: 4920
		[DispId(41)]
		public virtual extern Range Content { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x06001339 RID: 4921
		[DispId(42)]
		public virtual extern Window ActiveWindow { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x0600133A RID: 4922
		// (set) Token: 0x0600133B RID: 4923
		[DispId(43)]
		public virtual extern WdDocumentKind Kind { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x0600133C RID: 4924
		[DispId(44)]
		public virtual extern bool ReadOnly { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x0600133D RID: 4925
		[DispId(45)]
		public virtual extern Subdocuments Subdocuments { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x0600133E RID: 4926
		[DispId(46)]
		public virtual extern bool IsMasterDocument { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x0600133F RID: 4927
		// (set) Token: 0x06001340 RID: 4928
		[DispId(48)]
		public virtual extern float DefaultTabStop { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x06001341 RID: 4929
		// (set) Token: 0x06001342 RID: 4930
		[DispId(50)]
		public virtual extern bool EmbedTrueTypeFonts { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06001343 RID: 4931
		// (set) Token: 0x06001344 RID: 4932
		[DispId(51)]
		public virtual extern bool SaveFormsData { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06001345 RID: 4933
		// (set) Token: 0x06001346 RID: 4934
		[DispId(52)]
		public virtual extern bool ReadOnlyRecommended { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06001347 RID: 4935
		// (set) Token: 0x06001348 RID: 4936
		[DispId(53)]
		public virtual extern bool SaveSubsetFonts { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06001349 RID: 4937
		// (set) Token: 0x0600134A RID: 4938
		[DispId(55)]
		public virtual extern bool Compatibility { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x0600134B RID: 4939
		[DispId(56)]
		public virtual extern StoryRanges StoryRanges { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x0600134C RID: 4940
		[DispId(57)]
		public virtual extern CommandBars CommandBars { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x0600134D RID: 4941
		[DispId(58)]
		public virtual extern bool IsSubdocument { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x0600134E RID: 4942
		[DispId(59)]
		public virtual extern int SaveFormat { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x0600134F RID: 4943
		[DispId(60)]
		public virtual extern WdProtectionType ProtectionType { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06001350 RID: 4944
		[DispId(61)]
		public virtual extern Hyperlinks Hyperlinks { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06001351 RID: 4945
		[DispId(62)]
		public virtual extern Shapes Shapes { [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06001352 RID: 4946
		[DispId(63)]
		public virtual extern ListTemplates ListTemplates { [DispId(63)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06001353 RID: 4947
		[DispId(64)]
		public virtual extern Lists Lists { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06001354 RID: 4948
		// (set) Token: 0x06001355 RID: 4949
		[DispId(66)]
		public virtual extern bool UpdateStylesOnOpen { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06001356 RID: 4950
		// (set) Token: 0x06001357 RID: 4951
		[DispId(67)]
		public virtual extern object AttachedTemplate { [TypeLibFunc(1024)] [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(1024)] [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06001358 RID: 4952
		[DispId(68)]
		public virtual extern InlineShapes InlineShapes { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06001359 RID: 4953
		// (set) Token: 0x0600135A RID: 4954
		[DispId(69)]
		public virtual extern Shape Background { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x0600135B RID: 4955
		// (set) Token: 0x0600135C RID: 4956
		[DispId(70)]
		public virtual extern bool GrammarChecked { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x0600135D RID: 4957
		// (set) Token: 0x0600135E RID: 4958
		[DispId(71)]
		public virtual extern bool SpellingChecked { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x0600135F RID: 4959
		// (set) Token: 0x06001360 RID: 4960
		[DispId(72)]
		public virtual extern bool ShowGrammaticalErrors { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06001361 RID: 4961
		// (set) Token: 0x06001362 RID: 4962
		[DispId(73)]
		public virtual extern bool ShowSpellingErrors { [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06001363 RID: 4963
		[DispId(75)]
		public virtual extern Versions Versions { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06001364 RID: 4964
		// (set) Token: 0x06001365 RID: 4965
		[DispId(76)]
		public virtual extern bool ShowSummary { [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06001366 RID: 4966
		// (set) Token: 0x06001367 RID: 4967
		[DispId(77)]
		public virtual extern WdSummaryMode SummaryViewMode { [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06001368 RID: 4968
		// (set) Token: 0x06001369 RID: 4969
		[DispId(78)]
		public virtual extern int SummaryLength { [DispId(78)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(78)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x0600136A RID: 4970
		// (set) Token: 0x0600136B RID: 4971
		[DispId(79)]
		public virtual extern bool PrintFractionalWidths { [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x0600136C RID: 4972
		// (set) Token: 0x0600136D RID: 4973
		[DispId(80)]
		public virtual extern bool PrintPostScriptOverText { [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x0600136E RID: 4974
		[DispId(82)]
		public virtual extern object Container { [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x0600136F RID: 4975
		// (set) Token: 0x06001370 RID: 4976
		[DispId(83)]
		public virtual extern bool PrintFormsData { [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06001371 RID: 4977
		[DispId(84)]
		public virtual extern ListParagraphs ListParagraphs { [DispId(84)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A5C RID: 2652
		// (set) Token: 0x06001372 RID: 4978
		[DispId(85)]
		public virtual extern string Password { [DispId(85)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A5D RID: 2653
		// (set) Token: 0x06001373 RID: 4979
		[DispId(86)]
		public virtual extern string WritePassword { [DispId(86)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06001374 RID: 4980
		[DispId(87)]
		public virtual extern bool HasPassword { [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06001375 RID: 4981
		[DispId(88)]
		public virtual extern bool WriteReserved { [DispId(88)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06001376 RID: 4982
		// (set) Token: 0x06001377 RID: 4983
		[DispId(90)]
		public virtual extern string ActiveWritingStyle { [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06001378 RID: 4984
		// (set) Token: 0x06001379 RID: 4985
		[DispId(92)]
		public virtual extern bool UserControl { [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x0600137A RID: 4986
		// (set) Token: 0x0600137B RID: 4987
		[DispId(93)]
		public virtual extern bool HasMailer { [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x0600137C RID: 4988
		[DispId(94)]
		public virtual extern Mailer Mailer { [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x0600137D RID: 4989
		[DispId(96)]
		public virtual extern ReadabilityStatistics ReadabilityStatistics { [DispId(96)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x0600137E RID: 4990
		[DispId(97)]
		public virtual extern ProofreadingErrors GrammaticalErrors { [DispId(97)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x0600137F RID: 4991
		[DispId(98)]
		public virtual extern ProofreadingErrors SpellingErrors { [DispId(98)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06001380 RID: 4992
		[DispId(99)]
		public virtual extern VBProject VBProject { [DispId(99)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06001381 RID: 4993
		[DispId(100)]
		public virtual extern bool FormsDesign { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06001382 RID: 4994
		// (set) Token: 0x06001383 RID: 4995
		[DispId(-2147418112)]
		public virtual extern string _CodeName { [TypeLibFunc(1024)] [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06001384 RID: 4996
		[DispId(262)]
		public virtual extern string CodeName { [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06001385 RID: 4997
		// (set) Token: 0x06001386 RID: 4998
		[DispId(300)]
		public virtual extern bool SnapToGrid { [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06001387 RID: 4999
		// (set) Token: 0x06001388 RID: 5000
		[DispId(301)]
		public virtual extern bool SnapToShapes { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06001389 RID: 5001
		// (set) Token: 0x0600138A RID: 5002
		[DispId(302)]
		public virtual extern float GridDistanceHorizontal { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x0600138B RID: 5003
		// (set) Token: 0x0600138C RID: 5004
		[DispId(303)]
		public virtual extern float GridDistanceVertical { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x0600138D RID: 5005
		// (set) Token: 0x0600138E RID: 5006
		[DispId(304)]
		public virtual extern float GridOriginHorizontal { [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x0600138F RID: 5007
		// (set) Token: 0x06001390 RID: 5008
		[DispId(305)]
		public virtual extern float GridOriginVertical { [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06001391 RID: 5009
		// (set) Token: 0x06001392 RID: 5010
		[DispId(306)]
		public virtual extern int GridSpaceBetweenHorizontalLines { [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06001393 RID: 5011
		// (set) Token: 0x06001394 RID: 5012
		[DispId(307)]
		public virtual extern int GridSpaceBetweenVerticalLines { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06001395 RID: 5013
		// (set) Token: 0x06001396 RID: 5014
		[DispId(308)]
		public virtual extern bool GridOriginFromMargin { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06001397 RID: 5015
		// (set) Token: 0x06001398 RID: 5016
		[DispId(309)]
		public virtual extern bool KerningByAlgorithm { [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06001399 RID: 5017
		// (set) Token: 0x0600139A RID: 5018
		[DispId(310)]
		public virtual extern WdJustificationMode JustificationMode { [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x0600139B RID: 5019
		// (set) Token: 0x0600139C RID: 5020
		[DispId(311)]
		public virtual extern WdFarEastLineBreakLevel FarEastLineBreakLevel { [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x0600139D RID: 5021
		// (set) Token: 0x0600139E RID: 5022
		[DispId(312)]
		public virtual extern string NoLineBreakBefore { [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x0600139F RID: 5023
		// (set) Token: 0x060013A0 RID: 5024
		[DispId(313)]
		public virtual extern string NoLineBreakAfter { [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x060013A1 RID: 5025
		// (set) Token: 0x060013A2 RID: 5026
		[DispId(314)]
		public virtual extern bool TrackRevisions { [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x060013A3 RID: 5027
		// (set) Token: 0x060013A4 RID: 5028
		[DispId(315)]
		public virtual extern bool PrintRevisions { [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x060013A5 RID: 5029
		// (set) Token: 0x060013A6 RID: 5030
		[DispId(316)]
		public virtual extern bool ShowRevisions { [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060013A7 RID: 5031
		[DispId(1105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OriginalFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RouteDocument);

		// Token: 0x060013A8 RID: 5032
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LockComments, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EmbedTrueTypeFonts, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveNativePictureFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveFormsData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveAsAOCELetter);

		// Token: 0x060013A9 RID: 5033
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Repaginate();

		// Token: 0x060013AA RID: 5034
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FitToPages();

		// Token: 0x060013AB RID: 5035
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ManualHyphenation();

		// Token: 0x060013AC RID: 5036
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Select();

		// Token: 0x060013AD RID: 5037
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DataForm();

		// Token: 0x060013AE RID: 5038
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Route();

		// Token: 0x060013AF RID: 5039
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Save();

		// Token: 0x060013B0 RID: 5040
		[DispId(109)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOutOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint);

		// Token: 0x060013B1 RID: 5041
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendMail();

		// Token: 0x060013B2 RID: 5042
		[DispId(2000)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range Range([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object End);

		// Token: 0x060013B3 RID: 5043
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RunAutoMacro([In] WdAutoMacros Which);

		// Token: 0x060013B4 RID: 5044
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Activate();

		// Token: 0x060013B5 RID: 5045
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintPreview();

		// Token: 0x060013B6 RID: 5046
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range GoTo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object What, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Which, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name);

		// Token: 0x060013B7 RID: 5047
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Undo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x060013B8 RID: 5048
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Redo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x060013B9 RID: 5049
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int ComputeStatistics([In] WdStatistic Statistic, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeFootnotesAndEndnotes);

		// Token: 0x060013BA RID: 5050
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void MakeCompatibilityDefault();

		// Token: 0x060013BB RID: 5051
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Protect([In] WdProtectionType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NoReset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password);

		// Token: 0x060013BC RID: 5052
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password);

		// Token: 0x060013BD RID: 5053
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void EditionOptions([In] WdEditionType Type, [In] WdEditionOption Option, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format);

		// Token: 0x060013BE RID: 5054
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RunLetterWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LetterContent, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WizardMode);

		// Token: 0x060013BF RID: 5055
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern LetterContent GetLetterContent();

		// Token: 0x060013C0 RID: 5056
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetLetterContent([MarshalAs(UnmanagedType.Struct)] [In] ref object LetterContent);

		// Token: 0x060013C1 RID: 5057
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CopyStylesFromTemplate([MarshalAs(UnmanagedType.BStr)] [In] string Template);

		// Token: 0x060013C2 RID: 5058
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateStyles();

		// Token: 0x060013C3 RID: 5059
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckGrammar();

		// Token: 0x060013C4 RID: 5060
		[DispId(132)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x060013C5 RID: 5061
		[DispId(135)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FollowHyperlink([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SubAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NewWindow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddHistory, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtraInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Method, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeaderInfo);

		// Token: 0x060013C6 RID: 5062
		[DispId(136)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddToFavorites();

		// Token: 0x060013C7 RID: 5063
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reload();

		// Token: 0x060013C8 RID: 5064
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range AutoSummarize([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Length, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Mode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpdateProperties);

		// Token: 0x060013C9 RID: 5065
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveNumbers([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x060013CA RID: 5066
		[DispId(141)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ConvertNumbersToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x060013CB RID: 5067
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int CountNumberedItems([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);

		// Token: 0x060013CC RID: 5068
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Post();

		// Token: 0x060013CD RID: 5069
		[DispId(144)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ToggleFormsDesign();

		// Token: 0x060013CE RID: 5070
		[DispId(145)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Compare([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x060013CF RID: 5071
		[DispId(146)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateSummaryProperties();

		// Token: 0x060013D0 RID: 5072
		[DispId(147)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object GetCrossReferenceItems([MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceType);

		// Token: 0x060013D1 RID: 5073
		[DispId(148)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AutoFormat();

		// Token: 0x060013D2 RID: 5074
		[DispId(149)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ViewCode();

		// Token: 0x060013D3 RID: 5075
		[DispId(150)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ViewPropertyBrowser();

		// Token: 0x060013D4 RID: 5076
		[DispId(250)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ForwardMailer();

		// Token: 0x060013D5 RID: 5077
		[DispId(251)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reply();

		// Token: 0x060013D6 RID: 5078
		[DispId(252)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReplyAll();

		// Token: 0x060013D7 RID: 5079
		[DispId(253)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendMailer([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Priority);

		// Token: 0x060013D8 RID: 5080
		[DispId(254)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UndoClear();

		// Token: 0x060013D9 RID: 5081
		[DispId(255)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PresentIt();

		// Token: 0x060013DA RID: 5082
		[DispId(256)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendFax([MarshalAs(UnmanagedType.BStr)] [In] string Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Subject);

		// Token: 0x060013DB RID: 5083
		[DispId(257)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Merge([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x060013DC RID: 5084
		[DispId(258)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ClosePrintPreview();

		// Token: 0x060013DD RID: 5085
		[DispId(259)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckConsistency();

		// Token: 0x060013DE RID: 5086
		[DispId(260)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern LetterContent CreateLetterContent([MarshalAs(UnmanagedType.BStr)] [In] string DateFormat, [In] bool IncludeHeaderFooter, [MarshalAs(UnmanagedType.BStr)] [In] string PageDesign, [In] WdLetterStyle LetterStyle, [In] bool Letterhead, [In] WdLetterheadLocation LetterheadLocation, [In] float LetterheadSize, [MarshalAs(UnmanagedType.BStr)] [In] string RecipientName, [MarshalAs(UnmanagedType.BStr)] [In] string RecipientAddress, [MarshalAs(UnmanagedType.BStr)] [In] string Salutation, [In] WdSalutationType SalutationType, [MarshalAs(UnmanagedType.BStr)] [In] string RecipientReference, [MarshalAs(UnmanagedType.BStr)] [In] string MailingInstructions, [MarshalAs(UnmanagedType.BStr)] [In] string AttentionLine, [MarshalAs(UnmanagedType.BStr)] [In] string Subject, [MarshalAs(UnmanagedType.BStr)] [In] string CCList, [MarshalAs(UnmanagedType.BStr)] [In] string ReturnAddress, [MarshalAs(UnmanagedType.BStr)] [In] string SenderName, [MarshalAs(UnmanagedType.BStr)] [In] string Closing, [MarshalAs(UnmanagedType.BStr)] [In] string SenderCompany, [MarshalAs(UnmanagedType.BStr)] [In] string SenderJobTitle, [MarshalAs(UnmanagedType.BStr)] [In] string SenderInitials, [In] int EnclosureNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InfoBlock, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientGender, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressShortForm, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderCity, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderGender, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderReference);

		// Token: 0x060013DF RID: 5087
		[DispId(317)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AcceptAllRevisions();

		// Token: 0x060013E0 RID: 5088
		[DispId(318)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RejectAllRevisions();

		// Token: 0x060013E1 RID: 5089
		[DispId(151)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DetectLanguage();

		// Token: 0x060013E2 RID: 5090
		[DispId(322)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ApplyTheme([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x060013E3 RID: 5091
		[DispId(323)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveTheme();

		// Token: 0x060013E4 RID: 5092
		[DispId(325)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void WebPagePreview();

		// Token: 0x060013E5 RID: 5093
		[DispId(331)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReloadAs([In] MsoEncoding Encoding);

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x060013E6 RID: 5094
		[DispId(540)]
		public virtual extern string ActiveTheme { [DispId(540)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x060013E7 RID: 5095
		[DispId(541)]
		public virtual extern string ActiveThemeDisplayName { [DispId(541)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x060013E8 RID: 5096
		[DispId(319)]
		public virtual extern Email Email { [DispId(319)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x060013E9 RID: 5097
		[DispId(320)]
		public virtual extern Scripts Scripts { [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x060013EA RID: 5098
		// (set) Token: 0x060013EB RID: 5099
		[DispId(321)]
		public virtual extern bool LanguageDetected { [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x060013EC RID: 5100
		// (set) Token: 0x060013ED RID: 5101
		[DispId(326)]
		public virtual extern WdFarEastLineBreakLanguageID FarEastLineBreakLanguage { [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x060013EE RID: 5102
		[DispId(327)]
		public virtual extern Frameset Frameset { [DispId(327)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x060013EF RID: 5103
		// (set) Token: 0x060013F0 RID: 5104
		[DispId(328)]
		public virtual extern object ClickAndTypeParagraphStyle { [TypeLibFunc(1024)] [DispId(328)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(1024)] [DispId(328)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x060013F1 RID: 5105
		[DispId(329)]
		public virtual extern HTMLProject HTMLProject { [DispId(329)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x060013F2 RID: 5106
		[DispId(330)]
		public virtual extern WebOptions WebOptions { [DispId(330)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x060013F3 RID: 5107
		[DispId(332)]
		public virtual extern MsoEncoding OpenEncoding { [DispId(332)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x060013F4 RID: 5108
		// (set) Token: 0x060013F5 RID: 5109
		[DispId(333)]
		public virtual extern MsoEncoding SaveEncoding { [DispId(333)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(333)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x060013F6 RID: 5110
		// (set) Token: 0x060013F7 RID: 5111
		[DispId(334)]
		public virtual extern bool OptimizeForWord97 { [DispId(334)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(334)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x060013F8 RID: 5112
		[DispId(335)]
		public virtual extern bool VBASigned { [DispId(335)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060013F9 RID: 5113
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x060013FA RID: 5114
		[TypeLibFunc(64)]
		[DispId(445)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void sblt([MarshalAs(UnmanagedType.BStr)] [In] string s);

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x060013FB RID: 5115
		// (remove) Token: 0x060013FC RID: 5116
		public virtual extern event DocumentEvents_NewEventHandler New;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x060013FD RID: 5117
		// (remove) Token: 0x060013FE RID: 5118
		public virtual extern event DocumentEvents_OpenEventHandler Open;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x060013FF RID: 5119
		// (remove) Token: 0x06001400 RID: 5120
		public virtual extern event DocumentEvents_CloseEventHandler DocumentEvents_Event_Close;
	}
}
