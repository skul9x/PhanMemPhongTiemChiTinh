using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000254 RID: 596
	[Guid("00020883-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4112)]
	[ComImport]
	public interface EditBox
	{
		// Token: 0x170015DB RID: 5595
		// (get) Token: 0x06002BD9 RID: 11225
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015DC RID: 5596
		// (get) Token: 0x06002BDA RID: 11226
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015DD RID: 5597
		// (get) Token: 0x06002BDB RID: 11227
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170015DE RID: 5598
		// (get) Token: 0x06002BDC RID: 11228
		[DispId(615)]
		Range BottomRightCell { [DispId(615)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002BDD RID: 11229
		[DispId(602)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x06002BDE RID: 11230
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x06002BDF RID: 11231
		[DispId(213)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x06002BE0 RID: 11232
		[DispId(565)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x06002BE1 RID: 11233
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x06002BE2 RID: 11234
		[DispId(1039)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x170015DF RID: 5599
		// (get) Token: 0x06002BE3 RID: 11235
		// (set) Token: 0x06002BE4 RID: 11236
		[DispId(600)]
		bool Enabled { [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015E0 RID: 5600
		// (get) Token: 0x06002BE5 RID: 11237
		// (set) Token: 0x06002BE6 RID: 11238
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015E1 RID: 5601
		// (get) Token: 0x06002BE7 RID: 11239
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015E2 RID: 5602
		// (get) Token: 0x06002BE8 RID: 11240
		// (set) Token: 0x06002BE9 RID: 11241
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015E3 RID: 5603
		// (get) Token: 0x06002BEA RID: 11242
		// (set) Token: 0x06002BEB RID: 11243
		[DispId(269)]
		bool Locked { [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015E4 RID: 5604
		// (get) Token: 0x06002BEC RID: 11244
		// (set) Token: 0x06002BED RID: 11245
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015E5 RID: 5605
		// (get) Token: 0x06002BEE RID: 11246
		// (set) Token: 0x06002BEF RID: 11247
		[DispId(596)]
		string OnAction { [DispId(596)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(596)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015E6 RID: 5606
		// (get) Token: 0x06002BF0 RID: 11248
		// (set) Token: 0x06002BF1 RID: 11249
		[DispId(617)]
		object Placement { [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170015E7 RID: 5607
		// (get) Token: 0x06002BF2 RID: 11250
		// (set) Token: 0x06002BF3 RID: 11251
		[DispId(618)]
		bool PrintObject { [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002BF4 RID: 11252
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06002BF5 RID: 11253
		[DispId(605)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x170015E8 RID: 5608
		// (get) Token: 0x06002BF6 RID: 11254
		// (set) Token: 0x06002BF7 RID: 11255
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015E9 RID: 5609
		// (get) Token: 0x06002BF8 RID: 11256
		[DispId(620)]
		Range TopLeftCell { [DispId(620)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015EA RID: 5610
		// (get) Token: 0x06002BF9 RID: 11257
		// (set) Token: 0x06002BFA RID: 11258
		[DispId(558)]
		bool Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015EB RID: 5611
		// (get) Token: 0x06002BFB RID: 11259
		// (set) Token: 0x06002BFC RID: 11260
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015EC RID: 5612
		// (get) Token: 0x06002BFD RID: 11261
		[DispId(622)]
		int ZOrder { [DispId(622)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015ED RID: 5613
		// (get) Token: 0x06002BFE RID: 11262
		[DispId(1528)]
		ShapeRange ShapeRange { [DispId(1528)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015EE RID: 5614
		// (get) Token: 0x06002BFF RID: 11263
		// (set) Token: 0x06002C00 RID: 11264
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015EF RID: 5615
		// (get) Token: 0x06002C01 RID: 11265
		[DispId(603)]
		Characters Characters { [DispId(603)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002C02 RID: 11266
		[DispId(505)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x170015F0 RID: 5616
		// (get) Token: 0x06002C03 RID: 11267
		// (set) Token: 0x06002C04 RID: 11268
		[DispId(616)]
		bool LockedText { [DispId(616)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(616)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015F1 RID: 5617
		// (get) Token: 0x06002C05 RID: 11269
		// (set) Token: 0x06002C06 RID: 11270
		[DispId(138)]
		string Text { [DispId(138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015F2 RID: 5618
		// (get) Token: 0x06002C07 RID: 11271
		// (set) Token: 0x06002C08 RID: 11272
		[DispId(922)]
		bool DisplayVerticalScrollBar { [DispId(922)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(922)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015F3 RID: 5619
		// (get) Token: 0x06002C09 RID: 11273
		// (set) Token: 0x06002C0A RID: 11274
		[DispId(854)]
		int InputType { [DispId(854)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(854)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015F4 RID: 5620
		// (get) Token: 0x06002C0B RID: 11275
		[DispId(862)]
		string LinkedObject { [DispId(862)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170015F5 RID: 5621
		// (get) Token: 0x06002C0C RID: 11276
		// (set) Token: 0x06002C0D RID: 11277
		[DispId(855)]
		bool MultiLine { [DispId(855)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(855)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015F6 RID: 5622
		// (get) Token: 0x06002C0E RID: 11278
		// (set) Token: 0x06002C0F RID: 11279
		[DispId(1162)]
		bool PasswordEdit { [DispId(1162)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1162)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
