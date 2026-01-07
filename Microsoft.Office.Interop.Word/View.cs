using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200015A RID: 346
	[Guid("000209A5-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[DefaultMember("Type")]
	[ComImport]
	public interface View
	{
		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x060010C3 RID: 4291
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x060010C4 RID: 4292
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x060010C5 RID: 4293
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x060010C6 RID: 4294
		// (set) Token: 0x060010C7 RID: 4295
		[DispId(0)]
		[IndexerName("Type")]
		WdViewType Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x060010C8 RID: 4296
		// (set) Token: 0x060010C9 RID: 4297
		[DispId(1)]
		bool FullScreen { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x060010CA RID: 4298
		// (set) Token: 0x060010CB RID: 4299
		[DispId(2)]
		bool Draft { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x060010CC RID: 4300
		// (set) Token: 0x060010CD RID: 4301
		[DispId(3)]
		bool ShowAll { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x060010CE RID: 4302
		// (set) Token: 0x060010CF RID: 4303
		[DispId(4)]
		bool ShowFieldCodes { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x060010D0 RID: 4304
		// (set) Token: 0x060010D1 RID: 4305
		[DispId(5)]
		bool MailMergeDataView { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x060010D2 RID: 4306
		// (set) Token: 0x060010D3 RID: 4307
		[DispId(7)]
		bool Magnifier { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x060010D4 RID: 4308
		// (set) Token: 0x060010D5 RID: 4309
		[DispId(8)]
		bool ShowFirstLineOnly { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x060010D6 RID: 4310
		// (set) Token: 0x060010D7 RID: 4311
		[DispId(9)]
		bool ShowFormat { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x060010D8 RID: 4312
		[DispId(10)]
		Zoom Zoom { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x060010D9 RID: 4313
		// (set) Token: 0x060010DA RID: 4314
		[DispId(11)]
		bool ShowObjectAnchors { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x060010DB RID: 4315
		// (set) Token: 0x060010DC RID: 4316
		[DispId(12)]
		bool ShowTextBoundaries { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x060010DD RID: 4317
		// (set) Token: 0x060010DE RID: 4318
		[DispId(13)]
		bool ShowHighlight { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x060010DF RID: 4319
		// (set) Token: 0x060010E0 RID: 4320
		[DispId(14)]
		bool ShowDrawings { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x060010E1 RID: 4321
		// (set) Token: 0x060010E2 RID: 4322
		[DispId(15)]
		bool ShowTabs { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x060010E3 RID: 4323
		// (set) Token: 0x060010E4 RID: 4324
		[DispId(16)]
		bool ShowSpaces { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x060010E5 RID: 4325
		// (set) Token: 0x060010E6 RID: 4326
		[DispId(17)]
		bool ShowParagraphs { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x060010E7 RID: 4327
		// (set) Token: 0x060010E8 RID: 4328
		[DispId(18)]
		bool ShowHyphens { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x060010E9 RID: 4329
		// (set) Token: 0x060010EA RID: 4330
		[DispId(19)]
		bool ShowHiddenText { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x060010EB RID: 4331
		// (set) Token: 0x060010EC RID: 4332
		[DispId(20)]
		bool WrapToWindow { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x060010ED RID: 4333
		// (set) Token: 0x060010EE RID: 4334
		[DispId(21)]
		bool ShowPicturePlaceHolders { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x060010EF RID: 4335
		// (set) Token: 0x060010F0 RID: 4336
		[DispId(22)]
		bool ShowBookmarks { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x060010F1 RID: 4337
		// (set) Token: 0x060010F2 RID: 4338
		[DispId(23)]
		WdFieldShading FieldShading { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x060010F3 RID: 4339
		// (set) Token: 0x060010F4 RID: 4340
		[DispId(24)]
		bool ShowAnimation { [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(24)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x060010F5 RID: 4341
		// (set) Token: 0x060010F6 RID: 4342
		[DispId(25)]
		bool TableGridlines { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x060010F7 RID: 4343
		// (set) Token: 0x060010F8 RID: 4344
		[DispId(26)]
		int EnlargeFontsLessThan { [DispId(26)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x060010F9 RID: 4345
		// (set) Token: 0x060010FA RID: 4346
		[DispId(27)]
		bool ShowMainTextLayer { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x060010FB RID: 4347
		// (set) Token: 0x060010FC RID: 4348
		[DispId(28)]
		WdSeekView SeekView { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x060010FD RID: 4349
		// (set) Token: 0x060010FE RID: 4350
		[DispId(29)]
		WdSpecialPane SplitSpecial { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x060010FF RID: 4351
		// (set) Token: 0x06001100 RID: 4352
		[DispId(30)]
		int BrowseToWindow { [TypeLibFunc(64)] [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(30)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06001101 RID: 4353
		// (set) Token: 0x06001102 RID: 4354
		[DispId(31)]
		bool ShowOptionalBreaks { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001103 RID: 4355
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CollapseOutline([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06001104 RID: 4356
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExpandOutline([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range);

		// Token: 0x06001105 RID: 4357
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowAllHeadings();

		// Token: 0x06001106 RID: 4358
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowHeading([In] int Level);

		// Token: 0x06001107 RID: 4359
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PreviousHeaderFooter();

		// Token: 0x06001108 RID: 4360
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void NextHeaderFooter();

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x06001109 RID: 4361
		// (set) Token: 0x0600110A RID: 4362
		[DispId(32)]
		bool DisplayPageBoundaries { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x0600110B RID: 4363
		// (set) Token: 0x0600110C RID: 4364
		[DispId(33)]
		bool DisplaySmartTags { [DispId(33)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(33)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x0600110D RID: 4365
		// (set) Token: 0x0600110E RID: 4366
		[DispId(34)]
		bool ShowRevisionsAndComments { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x0600110F RID: 4367
		// (set) Token: 0x06001110 RID: 4368
		[DispId(35)]
		bool ShowComments { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06001111 RID: 4369
		// (set) Token: 0x06001112 RID: 4370
		[DispId(36)]
		bool ShowInsertionsAndDeletions { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06001113 RID: 4371
		// (set) Token: 0x06001114 RID: 4372
		[DispId(37)]
		bool ShowFormatChanges { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06001115 RID: 4373
		// (set) Token: 0x06001116 RID: 4374
		[DispId(38)]
		WdRevisionsView RevisionsView { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06001117 RID: 4375
		// (set) Token: 0x06001118 RID: 4376
		[DispId(39)]
		WdRevisionsMode RevisionsMode { [TypeLibFunc(64)] [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(39)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06001119 RID: 4377
		// (set) Token: 0x0600111A RID: 4378
		[DispId(40)]
		float RevisionsBalloonWidth { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x0600111B RID: 4379
		// (set) Token: 0x0600111C RID: 4380
		[DispId(41)]
		WdRevisionsBalloonWidthType RevisionsBalloonWidthType { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x0600111D RID: 4381
		// (set) Token: 0x0600111E RID: 4382
		[DispId(42)]
		WdRevisionsBalloonMargin RevisionsBalloonSide { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x0600111F RID: 4383
		[DispId(43)]
		Reviewers Reviewers { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06001120 RID: 4384
		// (set) Token: 0x06001121 RID: 4385
		[DispId(44)]
		bool RevisionsBalloonShowConnectingLines { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x06001122 RID: 4386
		// (set) Token: 0x06001123 RID: 4387
		[DispId(45)]
		bool ReadingLayout { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x06001124 RID: 4388
		// (set) Token: 0x06001125 RID: 4389
		[DispId(46)]
		int ShowXMLMarkup { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06001126 RID: 4390
		// (set) Token: 0x06001127 RID: 4391
		[DispId(47)]
		int ShadeEditableRanges { [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(47)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06001128 RID: 4392
		// (set) Token: 0x06001129 RID: 4393
		[DispId(48)]
		bool ShowInkAnnotations { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x0600112A RID: 4394
		// (set) Token: 0x0600112B RID: 4395
		[DispId(49)]
		bool DisplayBackgrounds { [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(49)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x0600112C RID: 4396
		// (set) Token: 0x0600112D RID: 4397
		[DispId(50)]
		bool ReadingLayoutActualView { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x0600112E RID: 4398
		// (set) Token: 0x0600112F RID: 4399
		[DispId(51)]
		bool ReadingLayoutAllowMultiplePages { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x06001130 RID: 4400
		// (set) Token: 0x06001131 RID: 4401
		[DispId(53)]
		bool ReadingLayoutAllowEditing { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x06001132 RID: 4402
		// (set) Token: 0x06001133 RID: 4403
		[DispId(54)]
		WdReadingLayoutMargin ReadingLayoutTruncateMargins { [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(54)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06001134 RID: 4404
		// (set) Token: 0x06001135 RID: 4405
		[DispId(52)]
		bool ShowMarkupAreaHighlight { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06001136 RID: 4406
		// (set) Token: 0x06001137 RID: 4407
		[DispId(55)]
		bool Panning { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06001138 RID: 4408
		// (set) Token: 0x06001139 RID: 4409
		[DispId(56)]
		bool ShowCropMarks { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x0600113A RID: 4410
		// (set) Token: 0x0600113B RID: 4411
		[DispId(57)]
		WdRevisionsMode MarkupMode { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x0600113C RID: 4412
		// (set) Token: 0x0600113D RID: 4413
		[DispId(58)]
		bool ConflictMode { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x0600113E RID: 4414
		// (set) Token: 0x0600113F RID: 4415
		[DispId(59)]
		bool ShowOtherAuthors { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
