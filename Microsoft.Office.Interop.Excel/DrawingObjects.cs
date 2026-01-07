using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200023D RID: 573
	[Guid("0002086F-0000-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[TypeLibType(4112)]
	[InterfaceType(2)]
	[ComImport]
	public interface DrawingObjects
	{
		// Token: 0x170013C5 RID: 5061
		// (get) Token: 0x060027C9 RID: 10185
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013C6 RID: 5062
		// (get) Token: 0x060027CA RID: 10186
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013C7 RID: 5063
		// (get) Token: 0x060027CB RID: 10187
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060027CC RID: 10188
		[DispId(65539)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy3();

		// Token: 0x060027CD RID: 10189
		[DispId(602)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BringToFront();

		// Token: 0x060027CE RID: 10190
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy();

		// Token: 0x060027CF RID: 10191
		[DispId(213)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlPrinter, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x060027D0 RID: 10192
		[DispId(565)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut();

		// Token: 0x060027D1 RID: 10193
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x060027D2 RID: 10194
		[DispId(1039)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Duplicate();

		// Token: 0x170013C8 RID: 5064
		// (get) Token: 0x060027D3 RID: 10195
		// (set) Token: 0x060027D4 RID: 10196
		[DispId(600)]
		bool Enabled { [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013C9 RID: 5065
		// (get) Token: 0x060027D5 RID: 10197
		// (set) Token: 0x060027D6 RID: 10198
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060027D7 RID: 10199
		[DispId(65548)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy12();

		// Token: 0x170013CA RID: 5066
		// (get) Token: 0x060027D8 RID: 10200
		// (set) Token: 0x060027D9 RID: 10201
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013CB RID: 5067
		// (get) Token: 0x060027DA RID: 10202
		// (set) Token: 0x060027DB RID: 10203
		[DispId(269)]
		bool Locked { [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(269)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060027DC RID: 10204
		[DispId(65551)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy15();

		// Token: 0x170013CC RID: 5068
		// (get) Token: 0x060027DD RID: 10205
		// (set) Token: 0x060027DE RID: 10206
		[DispId(596)]
		string OnAction { [TypeLibFunc(64)] [DispId(596)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(596)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013CD RID: 5069
		// (get) Token: 0x060027DF RID: 10207
		// (set) Token: 0x060027E0 RID: 10208
		[DispId(617)]
		object Placement { [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(617)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170013CE RID: 5070
		// (get) Token: 0x060027E1 RID: 10209
		// (set) Token: 0x060027E2 RID: 10210
		[DispId(618)]
		bool PrintObject { [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(618)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060027E3 RID: 10211
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x060027E4 RID: 10212
		[DispId(605)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SendToBack();

		// Token: 0x170013CF RID: 5071
		// (get) Token: 0x060027E5 RID: 10213
		// (set) Token: 0x060027E6 RID: 10214
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060027E7 RID: 10215
		[DispId(65558)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy22();

		// Token: 0x170013D0 RID: 5072
		// (get) Token: 0x060027E8 RID: 10216
		// (set) Token: 0x060027E9 RID: 10217
		[DispId(558)]
		bool Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013D1 RID: 5073
		// (get) Token: 0x060027EA RID: 10218
		// (set) Token: 0x060027EB RID: 10219
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013D2 RID: 5074
		// (get) Token: 0x060027EC RID: 10220
		[DispId(622)]
		int ZOrder { [DispId(622)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x170013D3 RID: 5075
		// (get) Token: 0x060027ED RID: 10221
		[DispId(1528)]
		ShapeRange ShapeRange { [DispId(1528)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013D4 RID: 5076
		// (get) Token: 0x060027EE RID: 10222
		// (set) Token: 0x060027EF RID: 10223
		[DispId(846)]
		object Accelerator { [DispId(846)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(846)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060027F0 RID: 10224
		[DispId(65564)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy28();

		// Token: 0x170013D5 RID: 5077
		// (get) Token: 0x060027F1 RID: 10225
		// (set) Token: 0x060027F2 RID: 10226
		[DispId(1063)]
		bool AddIndent { [DispId(1063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1063)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060027F3 RID: 10227
		[DispId(851)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AddItem([MarshalAs(UnmanagedType.Struct)] [In] object Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170013D6 RID: 5078
		// (get) Token: 0x060027F4 RID: 10228
		// (set) Token: 0x060027F5 RID: 10229
		[DispId(611)]
		object ArrowHeadLength { [DispId(611)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(611)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170013D7 RID: 5079
		// (get) Token: 0x060027F6 RID: 10230
		// (set) Token: 0x060027F7 RID: 10231
		[DispId(612)]
		object ArrowHeadStyle { [DispId(612)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(612)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170013D8 RID: 5080
		// (get) Token: 0x060027F8 RID: 10232
		// (set) Token: 0x060027F9 RID: 10233
		[DispId(613)]
		object ArrowHeadWidth { [DispId(613)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(613)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170013D9 RID: 5081
		// (get) Token: 0x060027FA RID: 10234
		// (set) Token: 0x060027FB RID: 10235
		[DispId(614)]
		bool AutoSize { [DispId(614)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(614)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013DA RID: 5082
		// (get) Token: 0x060027FC RID: 10236
		[DispId(128)]
		Border Border { [DispId(128)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013DB RID: 5083
		// (get) Token: 0x060027FD RID: 10237
		// (set) Token: 0x060027FE RID: 10238
		[DispId(858)]
		bool CancelButton { [DispId(858)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(858)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013DC RID: 5084
		// (get) Token: 0x060027FF RID: 10239
		// (set) Token: 0x06002800 RID: 10240
		[DispId(139)]
		string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013DD RID: 5085
		// (get) Token: 0x06002801 RID: 10241
		[DispId(603)]
		Characters Characters { [DispId(603)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002802 RID: 10242
		[DispId(505)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x170013DE RID: 5086
		// (get) Token: 0x06002803 RID: 10243
		// (set) Token: 0x06002804 RID: 10244
		[DispId(0)]
		[IndexerName("_Default")]
		int _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013DF RID: 5087
		// (get) Token: 0x06002805 RID: 10245
		// (set) Token: 0x06002806 RID: 10246
		[DispId(857)]
		bool DefaultButton { [DispId(857)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(857)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013E0 RID: 5088
		// (get) Token: 0x06002807 RID: 10247
		// (set) Token: 0x06002808 RID: 10248
		[DispId(859)]
		bool DismissButton { [DispId(859)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(859)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013E1 RID: 5089
		// (get) Token: 0x06002809 RID: 10249
		// (set) Token: 0x0600280A RID: 10250
		[DispId(1122)]
		bool Display3DShading { [DispId(1122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013E2 RID: 5090
		// (get) Token: 0x0600280B RID: 10251
		// (set) Token: 0x0600280C RID: 10252
		[DispId(922)]
		bool DisplayVerticalScrollBar { [DispId(922)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(922)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013E3 RID: 5091
		// (get) Token: 0x0600280D RID: 10253
		// (set) Token: 0x0600280E RID: 10254
		[DispId(848)]
		int DropDownLines { [DispId(848)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(848)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013E4 RID: 5092
		// (get) Token: 0x0600280F RID: 10255
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002810 RID: 10256
		[TypeLibFunc(1089)]
		[DispId(65583)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy47();

		// Token: 0x170013E5 RID: 5093
		// (get) Token: 0x06002811 RID: 10257
		// (set) Token: 0x06002812 RID: 10258
		[DispId(860)]
		bool HelpButton { [DispId(860)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(860)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013E6 RID: 5094
		// (get) Token: 0x06002813 RID: 10259
		// (set) Token: 0x06002814 RID: 10260
		[DispId(136)]
		object HorizontalAlignment { [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(136)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170013E7 RID: 5095
		// (get) Token: 0x06002815 RID: 10261
		// (set) Token: 0x06002816 RID: 10262
		[DispId(854)]
		int InputType { [DispId(854)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(854)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013E8 RID: 5096
		// (get) Token: 0x06002817 RID: 10263
		[DispId(129)]
		Interior Interior { [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013E9 RID: 5097
		// (get) Token: 0x06002818 RID: 10264
		// (set) Token: 0x06002819 RID: 10265
		[DispId(845)]
		int LargeChange { [DispId(845)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(845)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013EA RID: 5098
		// (get) Token: 0x0600281A RID: 10266
		// (set) Token: 0x0600281B RID: 10267
		[DispId(1058)]
		string LinkedCell { [DispId(1058)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1058)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600281C RID: 10268
		[TypeLibFunc(1089)]
		[DispId(65590)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy54();

		// Token: 0x0600281D RID: 10269
		[DispId(861)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object List([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600281E RID: 10270
		[DispId(65592)]
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy56();

		// Token: 0x170013EB RID: 5099
		// (get) Token: 0x0600281F RID: 10271
		// (set) Token: 0x06002820 RID: 10272
		[DispId(847)]
		string ListFillRange { [DispId(847)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(847)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170013EC RID: 5100
		// (get) Token: 0x06002821 RID: 10273
		// (set) Token: 0x06002822 RID: 10274
		[DispId(850)]
		int ListIndex { [DispId(850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(850)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013ED RID: 5101
		// (get) Token: 0x06002823 RID: 10275
		// (set) Token: 0x06002824 RID: 10276
		[DispId(616)]
		bool LockedText { [DispId(616)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(616)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013EE RID: 5102
		// (get) Token: 0x06002825 RID: 10277
		// (set) Token: 0x06002826 RID: 10278
		[DispId(842)]
		int Max { [DispId(842)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(842)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013EF RID: 5103
		// (get) Token: 0x06002827 RID: 10279
		// (set) Token: 0x06002828 RID: 10280
		[DispId(843)]
		int Min { [DispId(843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(843)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013F0 RID: 5104
		// (get) Token: 0x06002829 RID: 10281
		// (set) Token: 0x0600282A RID: 10282
		[DispId(855)]
		bool MultiLine { [DispId(855)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(855)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013F1 RID: 5105
		// (get) Token: 0x0600282B RID: 10283
		// (set) Token: 0x0600282C RID: 10284
		[DispId(32)]
		bool MultiSelect { [DispId(32)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(32)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013F2 RID: 5106
		// (get) Token: 0x0600282D RID: 10285
		// (set) Token: 0x0600282E RID: 10286
		[DispId(134)]
		object Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170013F3 RID: 5107
		// (get) Token: 0x0600282F RID: 10287
		// (set) Token: 0x06002830 RID: 10288
		[DispId(1121)]
		object PhoneticAccelerator { [DispId(1121)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1121)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06002831 RID: 10289
		[DispId(853)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object RemoveAllItems();

		// Token: 0x06002832 RID: 10290
		[DispId(852)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object RemoveItem([In] int Index, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Count);

		// Token: 0x06002833 RID: 10291
		[DispId(604)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Reshape([In] int Vertex, [MarshalAs(UnmanagedType.Struct)] [In] object Insert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Top);

		// Token: 0x170013F4 RID: 5108
		// (get) Token: 0x06002834 RID: 10292
		// (set) Token: 0x06002835 RID: 10293
		[DispId(619)]
		bool RoundedCorners { [DispId(619)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(619)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002836 RID: 10294
		[DispId(1123)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Selected([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170013F5 RID: 5109
		// (get) Token: 0x06002837 RID: 10295
		// (set) Token: 0x06002838 RID: 10296
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013F6 RID: 5110
		// (get) Token: 0x06002839 RID: 10297
		// (set) Token: 0x0600283A RID: 10298
		[DispId(844)]
		int SmallChange { [DispId(844)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(844)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013F7 RID: 5111
		// (get) Token: 0x0600283B RID: 10299
		// (set) Token: 0x0600283C RID: 10300
		[DispId(138)]
		string Text { [DispId(138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600283D RID: 10301
		[DispId(244)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Ungroup();

		// Token: 0x170013F8 RID: 5112
		// (get) Token: 0x0600283E RID: 10302
		// (set) Token: 0x0600283F RID: 10303
		[DispId(6)]
		int Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013F9 RID: 5113
		// (get) Token: 0x06002840 RID: 10304
		// (set) Token: 0x06002841 RID: 10305
		[DispId(137)]
		object VerticalAlignment { [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(137)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06002842 RID: 10306
		[DispId(621)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Vertices([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index2);

		// Token: 0x170013FA RID: 5114
		// (get) Token: 0x06002843 RID: 10307
		// (set) Token: 0x06002844 RID: 10308
		[DispId(975)]
		int ReadingOrder { [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(975)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170013FB RID: 5115
		// (get) Token: 0x06002845 RID: 10309
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002846 RID: 10310
		[DispId(170)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Item([MarshalAs(UnmanagedType.Struct)] [In] object Index);

		// Token: 0x06002847 RID: 10311
		[DispId(46)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		GroupObject Group();

		// Token: 0x06002848 RID: 10312
		[DispId(856)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object LinkCombo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link);

		// Token: 0x06002849 RID: 10313
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
