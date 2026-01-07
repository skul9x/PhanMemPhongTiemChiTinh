using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000278 RID: 632
	[InterfaceType(2)]
	[Guid("000208A8-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface Drawing
	{
		// Token: 0x1700194A RID: 6474
		// (get) Token: 0x06003391 RID: 13201
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700194B RID: 6475
		// (get) Token: 0x06003392 RID: 13202
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700194C RID: 6476
		// (get) Token: 0x06003393 RID: 13203
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700194D RID: 6477
		// (get) Token: 0x06003394 RID: 13204
		[DispId(615)]
		Range BottomRightCell { [DispId(615)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003395 RID: 13205
		[DispId(602)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x06003396 RID: 13206
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x06003397 RID: 13207
		[DispId(213)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x06003398 RID: 13208
		[DispId(565)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x06003399 RID: 13209
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x0600339A RID: 13210
		[DispId(1039)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x1700194E RID: 6478
		// (get) Token: 0x0600339B RID: 13211
		// (set) Token: 0x0600339C RID: 13212
		[DispId(600)]
		bool Enabled { [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700194F RID: 6479
		// (get) Token: 0x0600339D RID: 13213
		// (set) Token: 0x0600339E RID: 13214
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001950 RID: 6480
		// (get) Token: 0x0600339F RID: 13215
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001951 RID: 6481
		// (get) Token: 0x060033A0 RID: 13216
		// (set) Token: 0x060033A1 RID: 13217
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001952 RID: 6482
		// (get) Token: 0x060033A2 RID: 13218
		// (set) Token: 0x060033A3 RID: 13219
		[DispId(269)]
		bool Locked { [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001953 RID: 6483
		// (get) Token: 0x060033A4 RID: 13220
		// (set) Token: 0x060033A5 RID: 13221
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001954 RID: 6484
		// (get) Token: 0x060033A6 RID: 13222
		// (set) Token: 0x060033A7 RID: 13223
		[DispId(596)]
		string OnAction { [TypeLibFunc(64)] [DispId(596)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(596)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001955 RID: 6485
		// (get) Token: 0x060033A8 RID: 13224
		// (set) Token: 0x060033A9 RID: 13225
		[DispId(617)]
		object Placement { [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001956 RID: 6486
		// (get) Token: 0x060033AA RID: 13226
		// (set) Token: 0x060033AB RID: 13227
		[DispId(618)]
		bool PrintObject { [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060033AC RID: 13228
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x060033AD RID: 13229
		[DispId(605)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x17001957 RID: 6487
		// (get) Token: 0x060033AE RID: 13230
		// (set) Token: 0x060033AF RID: 13231
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001958 RID: 6488
		// (get) Token: 0x060033B0 RID: 13232
		[DispId(620)]
		Range TopLeftCell { [DispId(620)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001959 RID: 6489
		// (get) Token: 0x060033B1 RID: 13233
		// (set) Token: 0x060033B2 RID: 13234
		[DispId(558)]
		bool Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700195A RID: 6490
		// (get) Token: 0x060033B3 RID: 13235
		// (set) Token: 0x060033B4 RID: 13236
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700195B RID: 6491
		// (get) Token: 0x060033B5 RID: 13237
		[DispId(622)]
		int ZOrder { [DispId(622)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700195C RID: 6492
		// (get) Token: 0x060033B6 RID: 13238
		[DispId(1528)]
		ShapeRange ShapeRange { [DispId(1528)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700195D RID: 6493
		// (get) Token: 0x060033B7 RID: 13239
		// (set) Token: 0x060033B8 RID: 13240
		[DispId(1063)]
		bool AddIndent { [DispId(1063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700195E RID: 6494
		// (get) Token: 0x060033B9 RID: 13241
		// (set) Token: 0x060033BA RID: 13242
		[DispId(1525)]
		object AutoScaleFont { [DispId(1525)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1525)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700195F RID: 6495
		// (get) Token: 0x060033BB RID: 13243
		// (set) Token: 0x060033BC RID: 13244
		[DispId(614)]
		bool AutoSize { [DispId(614)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(614)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001960 RID: 6496
		// (get) Token: 0x060033BD RID: 13245
		// (set) Token: 0x060033BE RID: 13246
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001961 RID: 6497
		// (get) Token: 0x060033BF RID: 13247
		[DispId(603)]
		Characters Characters { [DispId(603)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060033C0 RID: 13248
		[DispId(505)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x17001962 RID: 6498
		// (get) Token: 0x060033C1 RID: 13249
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001963 RID: 6499
		// (get) Token: 0x060033C2 RID: 13250
		// (set) Token: 0x060033C3 RID: 13251
		[DispId(261)]
		string Formula { [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(261)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001964 RID: 6500
		// (get) Token: 0x060033C4 RID: 13252
		// (set) Token: 0x060033C5 RID: 13253
		[DispId(136)]
		object HorizontalAlignment { [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001965 RID: 6501
		// (get) Token: 0x060033C6 RID: 13254
		// (set) Token: 0x060033C7 RID: 13255
		[DispId(616)]
		bool LockedText { [DispId(616)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(616)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001966 RID: 6502
		// (get) Token: 0x060033C8 RID: 13256
		// (set) Token: 0x060033C9 RID: 13257
		[DispId(134)]
		object Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001967 RID: 6503
		// (get) Token: 0x060033CA RID: 13258
		// (set) Token: 0x060033CB RID: 13259
		[DispId(138)]
		string Text { [DispId(138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001968 RID: 6504
		// (get) Token: 0x060033CC RID: 13260
		// (set) Token: 0x060033CD RID: 13261
		[DispId(137)]
		object VerticalAlignment { [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001969 RID: 6505
		// (get) Token: 0x060033CE RID: 13262
		// (set) Token: 0x060033CF RID: 13263
		[DispId(975)]
		int ReadingOrder { [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700196A RID: 6506
		// (get) Token: 0x060033D0 RID: 13264
		[DispId(128)]
		Border Border { [DispId(128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700196B RID: 6507
		// (get) Token: 0x060033D1 RID: 13265
		[DispId(129)]
		Interior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700196C RID: 6508
		// (get) Token: 0x060033D2 RID: 13266
		// (set) Token: 0x060033D3 RID: 13267
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060033D4 RID: 13268
		[DispId(601)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AddVertex([In] double Left, [In] double Top);

		// Token: 0x060033D5 RID: 13269
		[DispId(604)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Reshape([In] int Vertex, [In] bool Insert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Top);

		// Token: 0x1700196D RID: 6509
		// (get) Token: 0x060033D6 RID: 13270
		[DispId(621)]
		object Vertices { [DispId(621)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
