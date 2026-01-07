using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020000FB RID: 251
	[TypeLibType(4112)]
	[Guid("00020893-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IWindow
	{
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000186 RID: 390
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000187 RID: 391
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000188 RID: 392
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06000189 RID: 393
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Activate();

		// Token: 0x0600018A RID: 394
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ActivateNext();

		// Token: 0x0600018B RID: 395
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ActivatePrevious();

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600018C RID: 396
		[DispId(305)]
		Range ActiveCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600018D RID: 397
		[DispId(183)]
		Chart ActiveChart { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600018E RID: 398
		[DispId(642)]
		Pane ActivePane { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600018F RID: 399
		[DispId(307)]
		object ActiveSheet { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000190 RID: 400
		// (set) Token: 0x06000191 RID: 401
		[DispId(139)]
		object Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000192 RID: 402
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RouteWorkbook);

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000193 RID: 403
		// (set) Token: 0x06000194 RID: 404
		[DispId(644)]
		bool DisplayFormulas { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000195 RID: 405
		// (set) Token: 0x06000196 RID: 406
		[DispId(645)]
		bool DisplayGridlines { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000197 RID: 407
		// (set) Token: 0x06000198 RID: 408
		[DispId(646)]
		bool DisplayHeadings { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000199 RID: 409
		// (set) Token: 0x0600019A RID: 410
		[DispId(921)]
		bool DisplayHorizontalScrollBar { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600019B RID: 411
		// (set) Token: 0x0600019C RID: 412
		[DispId(647)]
		bool DisplayOutline { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600019D RID: 413
		// (set) Token: 0x0600019E RID: 414
		[DispId(648)]
		bool _DisplayRightToLeft { [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600019F RID: 415
		// (set) Token: 0x060001A0 RID: 416
		[DispId(922)]
		bool DisplayVerticalScrollBar { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060001A1 RID: 417
		// (set) Token: 0x060001A2 RID: 418
		[DispId(923)]
		bool DisplayWorkbookTabs { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060001A3 RID: 419
		// (set) Token: 0x060001A4 RID: 420
		[DispId(649)]
		bool DisplayZeros { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060001A5 RID: 421
		// (set) Token: 0x060001A6 RID: 422
		[DispId(1192)]
		bool EnableResize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060001A7 RID: 423
		// (set) Token: 0x060001A8 RID: 424
		[DispId(650)]
		bool FreezePanes { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060001A9 RID: 425
		// (set) Token: 0x060001AA RID: 426
		[DispId(651)]
		int GridlineColor { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060001AB RID: 427
		// (set) Token: 0x060001AC RID: 428
		[DispId(652)]
		XlColorIndex GridlineColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060001AD RID: 429
		// (set) Token: 0x060001AE RID: 430
		[DispId(123)]
		double Height { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060001AF RID: 431
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060001B0 RID: 432
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object LargeScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToLeft);

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x060001B1 RID: 433
		// (set) Token: 0x060001B2 RID: 434
		[DispId(127)]
		double Left { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060001B3 RID: 435
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window NewWindow();

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060001B4 RID: 436
		// (set) Token: 0x060001B5 RID: 437
		[DispId(623)]
		string OnWindow { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060001B6 RID: 438
		[DispId(653)]
		Panes Panes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060001B7 RID: 439
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x060001B8 RID: 440
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060001B9 RID: 441
		[DispId(1189)]
		Range RangeSelection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060001BA RID: 442
		// (set) Token: 0x060001BB RID: 443
		[DispId(654)]
		int ScrollColumn { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060001BC RID: 444
		// (set) Token: 0x060001BD RID: 445
		[DispId(655)]
		int ScrollRow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060001BE RID: 446
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ScrollWorkbookTabs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Sheets, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position);

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060001BF RID: 447
		[DispId(656)]
		Sheets SelectedSheets { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060001C0 RID: 448
		[DispId(147)]
		object Selection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060001C1 RID: 449
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SmallScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToLeft);

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060001C2 RID: 450
		// (set) Token: 0x060001C3 RID: 451
		[DispId(657)]
		bool Split { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060001C4 RID: 452
		// (set) Token: 0x060001C5 RID: 453
		[DispId(658)]
		int SplitColumn { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060001C6 RID: 454
		// (set) Token: 0x060001C7 RID: 455
		[DispId(659)]
		double SplitHorizontal { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060001C8 RID: 456
		// (set) Token: 0x060001C9 RID: 457
		[DispId(660)]
		int SplitRow { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060001CA RID: 458
		// (set) Token: 0x060001CB RID: 459
		[DispId(661)]
		double SplitVertical { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060001CC RID: 460
		// (set) Token: 0x060001CD RID: 461
		[DispId(673)]
		double TabRatio { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060001CE RID: 462
		// (set) Token: 0x060001CF RID: 463
		[DispId(126)]
		double Top { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060001D0 RID: 464
		[DispId(108)]
		XlWindowType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060001D1 RID: 465
		[DispId(389)]
		double UsableHeight { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060001D2 RID: 466
		[DispId(390)]
		double UsableWidth { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060001D3 RID: 467
		// (set) Token: 0x060001D4 RID: 468
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060001D5 RID: 469
		[DispId(1118)]
		Range VisibleRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060001D6 RID: 470
		// (set) Token: 0x060001D7 RID: 471
		[DispId(122)]
		double Width { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060001D8 RID: 472
		[DispId(1119)]
		int WindowNumber { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060001D9 RID: 473
		// (set) Token: 0x060001DA RID: 474
		[DispId(396)]
		XlWindowState WindowState { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060001DB RID: 475
		// (set) Token: 0x060001DC RID: 476
		[DispId(663)]
		object Zoom { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060001DD RID: 477
		// (set) Token: 0x060001DE RID: 478
		[DispId(1194)]
		XlWindowView View { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060001DF RID: 479
		// (set) Token: 0x060001E0 RID: 480
		[DispId(1774)]
		bool DisplayRightToLeft { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060001E1 RID: 481
		[MethodImpl(MethodImplOptions.InternalCall)]
		int PointsToScreenPixelsX([In] int Points);

		// Token: 0x060001E2 RID: 482
		[MethodImpl(MethodImplOptions.InternalCall)]
		int PointsToScreenPixelsY([In] int Points);

		// Token: 0x060001E3 RID: 483
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object RangeFromPoint([In] int x, [In] int y);

		// Token: 0x060001E4 RID: 484
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ScrollIntoView([In] int Left, [In] int Top, [In] int Width, [In] int Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start);

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060001E5 RID: 485
		[DispId(2368)]
		SheetViews SheetViews { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060001E6 RID: 486
		[DispId(2369)]
		object ActiveSheetView { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060001E7 RID: 487
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060001E8 RID: 488
		// (set) Token: 0x060001E9 RID: 489
		[DispId(2370)]
		bool DisplayRuler { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060001EA RID: 490
		// (set) Token: 0x060001EB RID: 491
		[DispId(2371)]
		bool AutoFilterDateGrouping { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060001EC RID: 492
		// (set) Token: 0x060001ED RID: 493
		[DispId(2372)]
		bool DisplayWhitespace { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
