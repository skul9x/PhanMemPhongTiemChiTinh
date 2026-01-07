using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200021E RID: 542
	[Guid("00020893-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface Window
	{
		// Token: 0x17001258 RID: 4696
		// (get) Token: 0x060023CF RID: 9167
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001259 RID: 4697
		// (get) Token: 0x060023D0 RID: 9168
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700125A RID: 4698
		// (get) Token: 0x060023D1 RID: 9169
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060023D2 RID: 9170
		[DispId(304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Activate();

		// Token: 0x060023D3 RID: 9171
		[DispId(1115)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ActivateNext();

		// Token: 0x060023D4 RID: 9172
		[DispId(1116)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ActivatePrevious();

		// Token: 0x1700125B RID: 4699
		// (get) Token: 0x060023D5 RID: 9173
		[DispId(305)]
		Range ActiveCell { [DispId(305)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700125C RID: 4700
		// (get) Token: 0x060023D6 RID: 9174
		[DispId(183)]
		Chart ActiveChart { [DispId(183)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700125D RID: 4701
		// (get) Token: 0x060023D7 RID: 9175
		[DispId(642)]
		Pane ActivePane { [DispId(642)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700125E RID: 4702
		// (get) Token: 0x060023D8 RID: 9176
		[DispId(307)]
		object ActiveSheet { [DispId(307)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700125F RID: 4703
		// (get) Token: 0x060023D9 RID: 9177
		// (set) Token: 0x060023DA RID: 9178
		[DispId(139)]
		object Caption { [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060023DB RID: 9179
		[DispId(277)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RouteWorkbook);

		// Token: 0x17001260 RID: 4704
		// (get) Token: 0x060023DC RID: 9180
		// (set) Token: 0x060023DD RID: 9181
		[DispId(644)]
		bool DisplayFormulas { [DispId(644)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(644)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001261 RID: 4705
		// (get) Token: 0x060023DE RID: 9182
		// (set) Token: 0x060023DF RID: 9183
		[DispId(645)]
		bool DisplayGridlines { [DispId(645)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(645)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001262 RID: 4706
		// (get) Token: 0x060023E0 RID: 9184
		// (set) Token: 0x060023E1 RID: 9185
		[DispId(646)]
		bool DisplayHeadings { [DispId(646)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(646)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001263 RID: 4707
		// (get) Token: 0x060023E2 RID: 9186
		// (set) Token: 0x060023E3 RID: 9187
		[DispId(921)]
		bool DisplayHorizontalScrollBar { [DispId(921)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(921)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001264 RID: 4708
		// (get) Token: 0x060023E4 RID: 9188
		// (set) Token: 0x060023E5 RID: 9189
		[DispId(647)]
		bool DisplayOutline { [DispId(647)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(647)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001265 RID: 4709
		// (get) Token: 0x060023E6 RID: 9190
		// (set) Token: 0x060023E7 RID: 9191
		[DispId(648)]
		bool _DisplayRightToLeft { [DispId(648)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(648)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001266 RID: 4710
		// (get) Token: 0x060023E8 RID: 9192
		// (set) Token: 0x060023E9 RID: 9193
		[DispId(922)]
		bool DisplayVerticalScrollBar { [DispId(922)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(922)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001267 RID: 4711
		// (get) Token: 0x060023EA RID: 9194
		// (set) Token: 0x060023EB RID: 9195
		[DispId(923)]
		bool DisplayWorkbookTabs { [DispId(923)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(923)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001268 RID: 4712
		// (get) Token: 0x060023EC RID: 9196
		// (set) Token: 0x060023ED RID: 9197
		[DispId(649)]
		bool DisplayZeros { [DispId(649)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(649)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001269 RID: 4713
		// (get) Token: 0x060023EE RID: 9198
		// (set) Token: 0x060023EF RID: 9199
		[DispId(1192)]
		bool EnableResize { [DispId(1192)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1192)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700126A RID: 4714
		// (get) Token: 0x060023F0 RID: 9200
		// (set) Token: 0x060023F1 RID: 9201
		[DispId(650)]
		bool FreezePanes { [DispId(650)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(650)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700126B RID: 4715
		// (get) Token: 0x060023F2 RID: 9202
		// (set) Token: 0x060023F3 RID: 9203
		[DispId(651)]
		int GridlineColor { [DispId(651)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(651)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700126C RID: 4716
		// (get) Token: 0x060023F4 RID: 9204
		// (set) Token: 0x060023F5 RID: 9205
		[DispId(652)]
		XlColorIndex GridlineColorIndex { [DispId(652)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(652)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700126D RID: 4717
		// (get) Token: 0x060023F6 RID: 9206
		// (set) Token: 0x060023F7 RID: 9207
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700126E RID: 4718
		// (get) Token: 0x060023F8 RID: 9208
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x060023F9 RID: 9209
		[DispId(547)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object LargeScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToLeft);

		// Token: 0x1700126F RID: 4719
		// (get) Token: 0x060023FA RID: 9210
		// (set) Token: 0x060023FB RID: 9211
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060023FC RID: 9212
		[DispId(280)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Window NewWindow();

		// Token: 0x17001270 RID: 4720
		// (get) Token: 0x060023FD RID: 9213
		// (set) Token: 0x060023FE RID: 9214
		[DispId(623)]
		string OnWindow { [DispId(623)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(623)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001271 RID: 4721
		// (get) Token: 0x060023FF RID: 9215
		[DispId(653)]
		Panes Panes { [DispId(653)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002400 RID: 9216
		[DispId(1772)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x06002401 RID: 9217
		[DispId(281)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x17001272 RID: 4722
		// (get) Token: 0x06002402 RID: 9218
		[DispId(1189)]
		Range RangeSelection { [DispId(1189)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001273 RID: 4723
		// (get) Token: 0x06002403 RID: 9219
		// (set) Token: 0x06002404 RID: 9220
		[DispId(654)]
		int ScrollColumn { [DispId(654)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(654)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001274 RID: 4724
		// (get) Token: 0x06002405 RID: 9221
		// (set) Token: 0x06002406 RID: 9222
		[DispId(655)]
		int ScrollRow { [DispId(655)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(655)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002407 RID: 9223
		[DispId(662)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ScrollWorkbookTabs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Sheets, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position);

		// Token: 0x17001275 RID: 4725
		// (get) Token: 0x06002408 RID: 9224
		[DispId(656)]
		Sheets SelectedSheets { [DispId(656)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001276 RID: 4726
		// (get) Token: 0x06002409 RID: 9225
		[DispId(147)]
		object Selection { [DispId(147)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600240A RID: 9226
		[DispId(548)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SmallScroll([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Down, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Up, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToRight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToLeft);

		// Token: 0x17001277 RID: 4727
		// (get) Token: 0x0600240B RID: 9227
		// (set) Token: 0x0600240C RID: 9228
		[DispId(657)]
		bool Split { [DispId(657)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(657)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001278 RID: 4728
		// (get) Token: 0x0600240D RID: 9229
		// (set) Token: 0x0600240E RID: 9230
		[DispId(658)]
		int SplitColumn { [DispId(658)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(658)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001279 RID: 4729
		// (get) Token: 0x0600240F RID: 9231
		// (set) Token: 0x06002410 RID: 9232
		[DispId(659)]
		double SplitHorizontal { [DispId(659)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(659)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700127A RID: 4730
		// (get) Token: 0x06002411 RID: 9233
		// (set) Token: 0x06002412 RID: 9234
		[DispId(660)]
		int SplitRow { [DispId(660)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(660)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700127B RID: 4731
		// (get) Token: 0x06002413 RID: 9235
		// (set) Token: 0x06002414 RID: 9236
		[DispId(661)]
		double SplitVertical { [DispId(661)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(661)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700127C RID: 4732
		// (get) Token: 0x06002415 RID: 9237
		// (set) Token: 0x06002416 RID: 9238
		[DispId(673)]
		double TabRatio { [DispId(673)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(673)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700127D RID: 4733
		// (get) Token: 0x06002417 RID: 9239
		// (set) Token: 0x06002418 RID: 9240
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700127E RID: 4734
		// (get) Token: 0x06002419 RID: 9241
		[DispId(108)]
		XlWindowType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700127F RID: 4735
		// (get) Token: 0x0600241A RID: 9242
		[DispId(389)]
		double UsableHeight { [DispId(389)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001280 RID: 4736
		// (get) Token: 0x0600241B RID: 9243
		[DispId(390)]
		double UsableWidth { [DispId(390)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001281 RID: 4737
		// (get) Token: 0x0600241C RID: 9244
		// (set) Token: 0x0600241D RID: 9245
		[DispId(558)]
		bool Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001282 RID: 4738
		// (get) Token: 0x0600241E RID: 9246
		[DispId(1118)]
		Range VisibleRange { [DispId(1118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001283 RID: 4739
		// (get) Token: 0x0600241F RID: 9247
		// (set) Token: 0x06002420 RID: 9248
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001284 RID: 4740
		// (get) Token: 0x06002421 RID: 9249
		[DispId(1119)]
		int WindowNumber { [DispId(1119)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001285 RID: 4741
		// (get) Token: 0x06002422 RID: 9250
		// (set) Token: 0x06002423 RID: 9251
		[DispId(396)]
		XlWindowState WindowState { [DispId(396)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(396)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001286 RID: 4742
		// (get) Token: 0x06002424 RID: 9252
		// (set) Token: 0x06002425 RID: 9253
		[DispId(663)]
		object Zoom { [DispId(663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(663)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001287 RID: 4743
		// (get) Token: 0x06002426 RID: 9254
		// (set) Token: 0x06002427 RID: 9255
		[DispId(1194)]
		XlWindowView View { [DispId(1194)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1194)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001288 RID: 4744
		// (get) Token: 0x06002428 RID: 9256
		// (set) Token: 0x06002429 RID: 9257
		[DispId(1774)]
		bool DisplayRightToLeft { [DispId(1774)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1774)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600242A RID: 9258
		[DispId(1776)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		int PointsToScreenPixelsX([In] int Points);

		// Token: 0x0600242B RID: 9259
		[DispId(1777)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		int PointsToScreenPixelsY([In] int Points);

		// Token: 0x0600242C RID: 9260
		[DispId(1778)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object RangeFromPoint([In] int x, [In] int y);

		// Token: 0x0600242D RID: 9261
		[DispId(1781)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ScrollIntoView([In] int Left, [In] int Top, [In] int Width, [In] int Height, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start);

		// Token: 0x17001289 RID: 4745
		// (get) Token: 0x0600242E RID: 9262
		[DispId(2368)]
		SheetViews SheetViews { [DispId(2368)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700128A RID: 4746
		// (get) Token: 0x0600242F RID: 9263
		[DispId(2369)]
		object ActiveSheetView { [DispId(2369)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002430 RID: 9264
		[DispId(2361)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x1700128B RID: 4747
		// (get) Token: 0x06002431 RID: 9265
		// (set) Token: 0x06002432 RID: 9266
		[DispId(2370)]
		bool DisplayRuler { [DispId(2370)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2370)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700128C RID: 4748
		// (get) Token: 0x06002433 RID: 9267
		// (set) Token: 0x06002434 RID: 9268
		[DispId(2371)]
		bool AutoFilterDateGrouping { [DispId(2371)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2371)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700128D RID: 4749
		// (get) Token: 0x06002435 RID: 9269
		// (set) Token: 0x06002436 RID: 9270
		[DispId(2372)]
		bool DisplayWhitespace { [DispId(2372)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2372)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
