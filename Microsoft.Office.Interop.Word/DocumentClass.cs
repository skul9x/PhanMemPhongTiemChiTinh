using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;
using Microsoft.Vbe.Interop;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001CE RID: 462
	[Guid("00020906-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[ComSourceInterfaces("Microsoft.Office.Interop.Word.DocumentEvents2\0Microsoft.Office.Interop.Word.DocumentEvents\0\0")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class DocumentClass : _Document, Document, DocumentEvents2_Event, DocumentEvents_Event
	{
		// Token: 0x0600182E RID: 6190
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern DocumentClass();

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x0600182F RID: 6191
		[DispId(0)]
		[IndexerName("Name")]
		public virtual extern string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x06001830 RID: 6192
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x06001831 RID: 6193
		[DispId(1001)]
		public virtual extern int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x06001832 RID: 6194
		[DispId(1002)]
		public virtual extern object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x06001833 RID: 6195
		[DispId(1000)]
		public virtual extern object BuiltInDocumentProperties { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06001834 RID: 6196
		[DispId(2)]
		public virtual extern object CustomDocumentProperties { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06001835 RID: 6197
		[DispId(3)]
		public virtual extern string Path { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06001836 RID: 6198
		[DispId(4)]
		public virtual extern Bookmarks Bookmarks { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06001837 RID: 6199
		[DispId(6)]
		public virtual extern Tables Tables { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06001838 RID: 6200
		[DispId(7)]
		public virtual extern Footnotes Footnotes { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x06001839 RID: 6201
		[DispId(8)]
		public virtual extern Endnotes Endnotes { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x0600183A RID: 6202
		[DispId(9)]
		public virtual extern Comments Comments { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x0600183B RID: 6203
		[DispId(10)]
		public virtual extern WdDocumentType Type { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x0600183C RID: 6204
		// (set) Token: 0x0600183D RID: 6205
		[DispId(11)]
		public virtual extern bool AutoHyphenation { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x0600183E RID: 6206
		// (set) Token: 0x0600183F RID: 6207
		[DispId(12)]
		public virtual extern bool HyphenateCaps { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x06001840 RID: 6208
		// (set) Token: 0x06001841 RID: 6209
		[DispId(13)]
		public virtual extern int HyphenationZone { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x06001842 RID: 6210
		// (set) Token: 0x06001843 RID: 6211
		[DispId(14)]
		public virtual extern int ConsecutiveHyphensLimit { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06001844 RID: 6212
		[DispId(15)]
		public virtual extern Sections Sections { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x06001845 RID: 6213
		[DispId(16)]
		public virtual extern Paragraphs Paragraphs { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x06001846 RID: 6214
		[DispId(17)]
		public virtual extern Words Words { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06001847 RID: 6215
		[DispId(18)]
		public virtual extern Sentences Sentences { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06001848 RID: 6216
		[DispId(19)]
		public virtual extern Characters Characters { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C5C RID: 3164
		// (get) Token: 0x06001849 RID: 6217
		[DispId(20)]
		public virtual extern Fields Fields { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C5D RID: 3165
		// (get) Token: 0x0600184A RID: 6218
		[DispId(21)]
		public virtual extern FormFields FormFields { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C5E RID: 3166
		// (get) Token: 0x0600184B RID: 6219
		[DispId(22)]
		public virtual extern Styles Styles { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x0600184C RID: 6220
		[DispId(23)]
		public virtual extern Frames Frames { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x0600184D RID: 6221
		[DispId(25)]
		public virtual extern TablesOfFigures TablesOfFigures { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x0600184E RID: 6222
		[DispId(26)]
		public virtual extern Variables Variables { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x0600184F RID: 6223
		[DispId(27)]
		public virtual extern MailMerge MailMerge { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06001850 RID: 6224
		[DispId(28)]
		public virtual extern Envelope Envelope { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06001851 RID: 6225
		[DispId(29)]
		public virtual extern string FullName { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x06001852 RID: 6226
		[DispId(30)]
		public virtual extern Revisions Revisions { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x06001853 RID: 6227
		[DispId(31)]
		public virtual extern TablesOfContents TablesOfContents { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x06001854 RID: 6228
		[DispId(32)]
		public virtual extern TablesOfAuthorities TablesOfAuthorities { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x06001855 RID: 6229
		// (set) Token: 0x06001856 RID: 6230
		[DispId(1101)]
		public virtual extern PageSetup PageSetup { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x06001857 RID: 6231
		[DispId(34)]
		public virtual extern Windows Windows { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x06001858 RID: 6232
		// (set) Token: 0x06001859 RID: 6233
		[DispId(35)]
		public virtual extern bool HasRoutingSlip { [TypeLibFunc(64)] [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x0600185A RID: 6234
		[DispId(36)]
		public virtual extern RoutingSlip RoutingSlip { [TypeLibFunc(64)] [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x0600185B RID: 6235
		[DispId(37)]
		public virtual extern bool Routed { [TypeLibFunc(64)] [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x0600185C RID: 6236
		[DispId(38)]
		public virtual extern TablesOfAuthoritiesCategories TablesOfAuthoritiesCategories { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x0600185D RID: 6237
		[DispId(39)]
		public virtual extern Indexes Indexes { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x0600185E RID: 6238
		// (set) Token: 0x0600185F RID: 6239
		[DispId(40)]
		public virtual extern bool Saved { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06001860 RID: 6240
		[DispId(41)]
		public virtual extern Range Content { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06001861 RID: 6241
		[DispId(42)]
		public virtual extern Window ActiveWindow { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06001862 RID: 6242
		// (set) Token: 0x06001863 RID: 6243
		[DispId(43)]
		public virtual extern WdDocumentKind Kind { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06001864 RID: 6244
		[DispId(44)]
		public virtual extern bool ReadOnly { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06001865 RID: 6245
		[DispId(45)]
		public virtual extern Subdocuments Subdocuments { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06001866 RID: 6246
		[DispId(46)]
		public virtual extern bool IsMasterDocument { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x06001867 RID: 6247
		// (set) Token: 0x06001868 RID: 6248
		[DispId(48)]
		public virtual extern float DefaultTabStop { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x06001869 RID: 6249
		// (set) Token: 0x0600186A RID: 6250
		[DispId(50)]
		public virtual extern bool EmbedTrueTypeFonts { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x0600186B RID: 6251
		// (set) Token: 0x0600186C RID: 6252
		[DispId(51)]
		public virtual extern bool SaveFormsData { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x0600186D RID: 6253
		// (set) Token: 0x0600186E RID: 6254
		[DispId(52)]
		public virtual extern bool ReadOnlyRecommended { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x0600186F RID: 6255
		// (set) Token: 0x06001870 RID: 6256
		[DispId(53)]
		public virtual extern bool SaveSubsetFonts { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x06001871 RID: 6257
		// (set) Token: 0x06001872 RID: 6258
		[DispId(55)]
		public virtual extern bool Compatibility { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x06001873 RID: 6259
		[DispId(56)]
		public virtual extern StoryRanges StoryRanges { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06001874 RID: 6260
		[DispId(57)]
		public virtual extern CommandBars CommandBars { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x06001875 RID: 6261
		[DispId(58)]
		public virtual extern bool IsSubdocument { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x06001876 RID: 6262
		[DispId(59)]
		public virtual extern int SaveFormat { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x06001877 RID: 6263
		[DispId(60)]
		public virtual extern WdProtectionType ProtectionType { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x06001878 RID: 6264
		[DispId(61)]
		public virtual extern Hyperlinks Hyperlinks { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x06001879 RID: 6265
		[DispId(62)]
		public virtual extern Shapes Shapes { [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x0600187A RID: 6266
		[DispId(63)]
		public virtual extern ListTemplates ListTemplates { [DispId(63)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x0600187B RID: 6267
		[DispId(64)]
		public virtual extern Lists Lists { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x0600187C RID: 6268
		// (set) Token: 0x0600187D RID: 6269
		[DispId(66)]
		public virtual extern bool UpdateStylesOnOpen { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x0600187E RID: 6270
		// (set) Token: 0x0600187F RID: 6271
		[DispId(67)]
		public virtual extern object AttachedTemplate { [TypeLibFunc(1024)] [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(67)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06001880 RID: 6272
		[DispId(68)]
		public virtual extern InlineShapes InlineShapes { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06001881 RID: 6273
		// (set) Token: 0x06001882 RID: 6274
		[DispId(69)]
		public virtual extern Shape Background { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06001883 RID: 6275
		// (set) Token: 0x06001884 RID: 6276
		[DispId(70)]
		public virtual extern bool GrammarChecked { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x06001885 RID: 6277
		// (set) Token: 0x06001886 RID: 6278
		[DispId(71)]
		public virtual extern bool SpellingChecked { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06001887 RID: 6279
		// (set) Token: 0x06001888 RID: 6280
		[DispId(72)]
		public virtual extern bool ShowGrammaticalErrors { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06001889 RID: 6281
		// (set) Token: 0x0600188A RID: 6282
		[DispId(73)]
		public virtual extern bool ShowSpellingErrors { [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x0600188B RID: 6283
		[DispId(75)]
		public virtual extern Versions Versions { [DispId(75)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x0600188C RID: 6284
		// (set) Token: 0x0600188D RID: 6285
		[DispId(76)]
		public virtual extern bool ShowSummary { [TypeLibFunc(64)] [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x0600188E RID: 6286
		// (set) Token: 0x0600188F RID: 6287
		[DispId(77)]
		public virtual extern WdSummaryMode SummaryViewMode { [DispId(77)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(77)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x06001890 RID: 6288
		// (set) Token: 0x06001891 RID: 6289
		[DispId(78)]
		public virtual extern int SummaryLength { [DispId(78)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(78)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x06001892 RID: 6290
		// (set) Token: 0x06001893 RID: 6291
		[DispId(79)]
		public virtual extern bool PrintFractionalWidths { [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x06001894 RID: 6292
		// (set) Token: 0x06001895 RID: 6293
		[DispId(80)]
		public virtual extern bool PrintPostScriptOverText { [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x06001896 RID: 6294
		[DispId(82)]
		public virtual extern object Container { [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x06001897 RID: 6295
		// (set) Token: 0x06001898 RID: 6296
		[DispId(83)]
		public virtual extern bool PrintFormsData { [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06001899 RID: 6297
		[DispId(84)]
		public virtual extern ListParagraphs ListParagraphs { [DispId(84)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C96 RID: 3222
		// (set) Token: 0x0600189A RID: 6298
		[DispId(85)]
		public virtual extern string Password { [DispId(85)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C97 RID: 3223
		// (set) Token: 0x0600189B RID: 6299
		[DispId(86)]
		public virtual extern string WritePassword { [DispId(86)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x0600189C RID: 6300
		[DispId(87)]
		public virtual extern bool HasPassword { [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x0600189D RID: 6301
		[DispId(88)]
		public virtual extern bool WriteReserved { [DispId(88)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x0600189E RID: 6302
		// (set) Token: 0x0600189F RID: 6303
		[DispId(90)]
		public virtual extern string ActiveWritingStyle { [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x060018A0 RID: 6304
		// (set) Token: 0x060018A1 RID: 6305
		[DispId(92)]
		public virtual extern bool UserControl { [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x060018A2 RID: 6306
		// (set) Token: 0x060018A3 RID: 6307
		[DispId(93)]
		public virtual extern bool HasMailer { [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x060018A4 RID: 6308
		[DispId(94)]
		public virtual extern Mailer Mailer { [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x060018A5 RID: 6309
		[DispId(96)]
		public virtual extern ReadabilityStatistics ReadabilityStatistics { [DispId(96)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x060018A6 RID: 6310
		[DispId(97)]
		public virtual extern ProofreadingErrors GrammaticalErrors { [DispId(97)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x060018A7 RID: 6311
		[DispId(98)]
		public virtual extern ProofreadingErrors SpellingErrors { [DispId(98)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x060018A8 RID: 6312
		[DispId(99)]
		public virtual extern VBProject VBProject { [DispId(99)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x060018A9 RID: 6313
		[DispId(100)]
		public virtual extern bool FormsDesign { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x060018AA RID: 6314
		// (set) Token: 0x060018AB RID: 6315
		[DispId(-2147418112)]
		public virtual extern string _CodeName { [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x060018AC RID: 6316
		[DispId(262)]
		public virtual extern string CodeName { [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x060018AD RID: 6317
		// (set) Token: 0x060018AE RID: 6318
		[DispId(300)]
		public virtual extern bool SnapToGrid { [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x060018AF RID: 6319
		// (set) Token: 0x060018B0 RID: 6320
		[DispId(301)]
		public virtual extern bool SnapToShapes { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x060018B1 RID: 6321
		// (set) Token: 0x060018B2 RID: 6322
		[DispId(302)]
		public virtual extern float GridDistanceHorizontal { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x060018B3 RID: 6323
		// (set) Token: 0x060018B4 RID: 6324
		[DispId(303)]
		public virtual extern float GridDistanceVertical { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x060018B5 RID: 6325
		// (set) Token: 0x060018B6 RID: 6326
		[DispId(304)]
		public virtual extern float GridOriginHorizontal { [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x060018B7 RID: 6327
		// (set) Token: 0x060018B8 RID: 6328
		[DispId(305)]
		public virtual extern float GridOriginVertical { [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x060018B9 RID: 6329
		// (set) Token: 0x060018BA RID: 6330
		[DispId(306)]
		public virtual extern int GridSpaceBetweenHorizontalLines { [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x060018BB RID: 6331
		// (set) Token: 0x060018BC RID: 6332
		[DispId(307)]
		public virtual extern int GridSpaceBetweenVerticalLines { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x060018BD RID: 6333
		// (set) Token: 0x060018BE RID: 6334
		[DispId(308)]
		public virtual extern bool GridOriginFromMargin { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x060018BF RID: 6335
		// (set) Token: 0x060018C0 RID: 6336
		[DispId(309)]
		public virtual extern bool KerningByAlgorithm { [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x060018C1 RID: 6337
		// (set) Token: 0x060018C2 RID: 6338
		[DispId(310)]
		public virtual extern WdJustificationMode JustificationMode { [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x060018C3 RID: 6339
		// (set) Token: 0x060018C4 RID: 6340
		[DispId(311)]
		public virtual extern WdFarEastLineBreakLevel FarEastLineBreakLevel { [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x060018C5 RID: 6341
		// (set) Token: 0x060018C6 RID: 6342
		[DispId(312)]
		public virtual extern string NoLineBreakBefore { [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x060018C7 RID: 6343
		// (set) Token: 0x060018C8 RID: 6344
		[DispId(313)]
		public virtual extern string NoLineBreakAfter { [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x060018C9 RID: 6345
		// (set) Token: 0x060018CA RID: 6346
		[DispId(314)]
		public virtual extern bool TrackRevisions { [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x060018CB RID: 6347
		// (set) Token: 0x060018CC RID: 6348
		[DispId(315)]
		public virtual extern bool PrintRevisions { [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x060018CD RID: 6349
		// (set) Token: 0x060018CE RID: 6350
		[DispId(316)]
		public virtual extern bool ShowRevisions { [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060018CF RID: 6351
		[DispId(1105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OriginalFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RouteDocument);

		// Token: 0x060018D0 RID: 6352
		[TypeLibFunc(64)]
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveAs2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LockComments, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EmbedTrueTypeFonts, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveNativePictureFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveFormsData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveAsAOCELetter);

		// Token: 0x060018D1 RID: 6353
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Repaginate();

		// Token: 0x060018D2 RID: 6354
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FitToPages();

		// Token: 0x060018D3 RID: 6355
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ManualHyphenation();

		// Token: 0x060018D4 RID: 6356
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Select();

		// Token: 0x060018D5 RID: 6357
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DataForm();

		// Token: 0x060018D6 RID: 6358
		[TypeLibFunc(64)]
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Route();

		// Token: 0x060018D7 RID: 6359
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Save();

		// Token: 0x060018D8 RID: 6360
		[TypeLibFunc(64)]
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOutOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint);

		// Token: 0x060018D9 RID: 6361
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendMail();

		// Token: 0x060018DA RID: 6362
		[DispId(2000)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range Range([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object End);

		// Token: 0x060018DB RID: 6363
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RunAutoMacro([In] WdAutoMacros Which);

		// Token: 0x060018DC RID: 6364
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Activate();

		// Token: 0x060018DD RID: 6365
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintPreview();

		// Token: 0x060018DE RID: 6366
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range GoTo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object What, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Which, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name);

		// Token: 0x060018DF RID: 6367
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Undo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x060018E0 RID: 6368
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Redo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x060018E1 RID: 6369
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int ComputeStatistics([In] WdStatistic Statistic, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeFootnotesAndEndnotes);

		// Token: 0x060018E2 RID: 6370
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void MakeCompatibilityDefault();

		// Token: 0x060018E3 RID: 6371
		[TypeLibFunc(64)]
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Protect2002([In] WdProtectionType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NoReset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password);

		// Token: 0x060018E4 RID: 6372
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password);

		// Token: 0x060018E5 RID: 6373
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void EditionOptions([In] WdEditionType Type, [In] WdEditionOption Option, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format);

		// Token: 0x060018E6 RID: 6374
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RunLetterWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LetterContent, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WizardMode);

		// Token: 0x060018E7 RID: 6375
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern LetterContent GetLetterContent();

		// Token: 0x060018E8 RID: 6376
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetLetterContent([MarshalAs(UnmanagedType.Struct)] [In] ref object LetterContent);

		// Token: 0x060018E9 RID: 6377
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CopyStylesFromTemplate([MarshalAs(UnmanagedType.BStr)] [In] string Template);

		// Token: 0x060018EA RID: 6378
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateStyles();

		// Token: 0x060018EB RID: 6379
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckGrammar();

		// Token: 0x060018EC RID: 6380
		[DispId(132)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x060018ED RID: 6381
		[DispId(135)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FollowHyperlink([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SubAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NewWindow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddHistory, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtraInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Method, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeaderInfo);

		// Token: 0x060018EE RID: 6382
		[DispId(136)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddToFavorites();

		// Token: 0x060018EF RID: 6383
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reload();

		// Token: 0x060018F0 RID: 6384
		[DispId(138)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range AutoSummarize([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Length, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Mode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpdateProperties);

		// Token: 0x060018F1 RID: 6385
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveNumbers([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x060018F2 RID: 6386
		[DispId(141)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ConvertNumbersToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x060018F3 RID: 6387
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int CountNumberedItems([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);

		// Token: 0x060018F4 RID: 6388
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Post();

		// Token: 0x060018F5 RID: 6389
		[DispId(144)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ToggleFormsDesign();

		// Token: 0x060018F6 RID: 6390
		[TypeLibFunc(64)]
		[DispId(145)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Compare2000([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x060018F7 RID: 6391
		[DispId(146)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateSummaryProperties();

		// Token: 0x060018F8 RID: 6392
		[DispId(147)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object GetCrossReferenceItems([MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceType);

		// Token: 0x060018F9 RID: 6393
		[DispId(148)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AutoFormat();

		// Token: 0x060018FA RID: 6394
		[DispId(149)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ViewCode();

		// Token: 0x060018FB RID: 6395
		[DispId(150)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ViewPropertyBrowser();

		// Token: 0x060018FC RID: 6396
		[DispId(250)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ForwardMailer();

		// Token: 0x060018FD RID: 6397
		[DispId(251)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reply();

		// Token: 0x060018FE RID: 6398
		[DispId(252)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReplyAll();

		// Token: 0x060018FF RID: 6399
		[DispId(253)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendMailer([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Priority);

		// Token: 0x06001900 RID: 6400
		[DispId(254)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UndoClear();

		// Token: 0x06001901 RID: 6401
		[DispId(255)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PresentIt();

		// Token: 0x06001902 RID: 6402
		[DispId(256)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendFax([MarshalAs(UnmanagedType.BStr)] [In] string Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Subject);

		// Token: 0x06001903 RID: 6403
		[TypeLibFunc(64)]
		[DispId(257)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Merge2000([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x06001904 RID: 6404
		[DispId(258)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ClosePrintPreview();

		// Token: 0x06001905 RID: 6405
		[DispId(259)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckConsistency();

		// Token: 0x06001906 RID: 6406
		[DispId(260)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern LetterContent CreateLetterContent([MarshalAs(UnmanagedType.BStr)] [In] string DateFormat, [In] bool IncludeHeaderFooter, [MarshalAs(UnmanagedType.BStr)] [In] string PageDesign, [In] WdLetterStyle LetterStyle, [In] bool Letterhead, [In] WdLetterheadLocation LetterheadLocation, [In] float LetterheadSize, [MarshalAs(UnmanagedType.BStr)] [In] string RecipientName, [MarshalAs(UnmanagedType.BStr)] [In] string RecipientAddress, [MarshalAs(UnmanagedType.BStr)] [In] string Salutation, [In] WdSalutationType SalutationType, [MarshalAs(UnmanagedType.BStr)] [In] string RecipientReference, [MarshalAs(UnmanagedType.BStr)] [In] string MailingInstructions, [MarshalAs(UnmanagedType.BStr)] [In] string AttentionLine, [MarshalAs(UnmanagedType.BStr)] [In] string Subject, [MarshalAs(UnmanagedType.BStr)] [In] string CCList, [MarshalAs(UnmanagedType.BStr)] [In] string ReturnAddress, [MarshalAs(UnmanagedType.BStr)] [In] string SenderName, [MarshalAs(UnmanagedType.BStr)] [In] string Closing, [MarshalAs(UnmanagedType.BStr)] [In] string SenderCompany, [MarshalAs(UnmanagedType.BStr)] [In] string SenderJobTitle, [MarshalAs(UnmanagedType.BStr)] [In] string SenderInitials, [In] int EnclosureNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InfoBlock, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientGender, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressShortForm, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderCity, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderGender, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderReference);

		// Token: 0x06001907 RID: 6407
		[DispId(317)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AcceptAllRevisions();

		// Token: 0x06001908 RID: 6408
		[DispId(318)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RejectAllRevisions();

		// Token: 0x06001909 RID: 6409
		[DispId(151)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DetectLanguage();

		// Token: 0x0600190A RID: 6410
		[DispId(322)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ApplyTheme([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x0600190B RID: 6411
		[DispId(323)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveTheme();

		// Token: 0x0600190C RID: 6412
		[DispId(325)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void WebPagePreview();

		// Token: 0x0600190D RID: 6413
		[DispId(331)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReloadAs([In] MsoEncoding Encoding);

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x0600190E RID: 6414
		[DispId(540)]
		public virtual extern string ActiveTheme { [DispId(540)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x0600190F RID: 6415
		[DispId(541)]
		public virtual extern string ActiveThemeDisplayName { [DispId(541)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x06001910 RID: 6416
		[DispId(319)]
		public virtual extern Email Email { [DispId(319)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x06001911 RID: 6417
		[DispId(320)]
		public virtual extern Scripts Scripts { [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x06001912 RID: 6418
		// (set) Token: 0x06001913 RID: 6419
		[DispId(321)]
		public virtual extern bool LanguageDetected { [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x06001914 RID: 6420
		// (set) Token: 0x06001915 RID: 6421
		[DispId(326)]
		public virtual extern WdFarEastLineBreakLanguageID FarEastLineBreakLanguage { [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06001916 RID: 6422
		[DispId(327)]
		public virtual extern Frameset Frameset { [DispId(327)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x06001917 RID: 6423
		// (set) Token: 0x06001918 RID: 6424
		[DispId(328)]
		public virtual extern object ClickAndTypeParagraphStyle { [TypeLibFunc(1024)] [DispId(328)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(328)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x06001919 RID: 6425
		[DispId(329)]
		public virtual extern HTMLProject HTMLProject { [TypeLibFunc(64)] [DispId(329)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x0600191A RID: 6426
		[DispId(330)]
		public virtual extern WebOptions WebOptions { [DispId(330)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x0600191B RID: 6427
		[DispId(332)]
		public virtual extern MsoEncoding OpenEncoding { [DispId(332)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x0600191C RID: 6428
		// (set) Token: 0x0600191D RID: 6429
		[DispId(333)]
		public virtual extern MsoEncoding SaveEncoding { [DispId(333)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(333)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x0600191E RID: 6430
		// (set) Token: 0x0600191F RID: 6431
		[DispId(334)]
		public virtual extern bool OptimizeForWord97 { [DispId(334)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(334)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x06001920 RID: 6432
		[DispId(335)]
		public virtual extern bool VBASigned { [DispId(335)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001921 RID: 6433
		[DispId(444)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOut2000([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x06001922 RID: 6434
		[TypeLibFunc(64)]
		[DispId(445)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void sblt([MarshalAs(UnmanagedType.BStr)] [In] string s);

		// Token: 0x06001923 RID: 6435
		[DispId(447)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ConvertVietDoc([In] int CodePageOrigin);

		// Token: 0x06001924 RID: 6436
		[DispId(446)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x06001925 RID: 6437
		[DispId(336)]
		public virtual extern MsoEnvelope MailEnvelope { [DispId(336)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x06001926 RID: 6438
		// (set) Token: 0x06001927 RID: 6439
		[DispId(337)]
		public virtual extern bool DisableFeatures { [DispId(337)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(337)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x06001928 RID: 6440
		// (set) Token: 0x06001929 RID: 6441
		[DispId(338)]
		public virtual extern bool DoNotEmbedSystemFonts { [DispId(338)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(338)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x0600192A RID: 6442
		[DispId(339)]
		public virtual extern SignatureSet Signatures { [DispId(339)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x0600192B RID: 6443
		// (set) Token: 0x0600192C RID: 6444
		[DispId(340)]
		public virtual extern string DefaultTargetFrame { [DispId(340)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(340)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x0600192D RID: 6445
		[DispId(342)]
		public virtual extern HTMLDivisions HTMLDivisions { [DispId(342)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x0600192E RID: 6446
		// (set) Token: 0x0600192F RID: 6447
		[DispId(343)]
		public virtual extern WdDisableFeaturesIntroducedAfter DisableFeaturesIntroducedAfter { [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x06001930 RID: 6448
		// (set) Token: 0x06001931 RID: 6449
		[DispId(344)]
		public virtual extern bool RemovePersonalInformation { [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x06001932 RID: 6450
		[DispId(346)]
		public virtual extern SmartTags SmartTags { [DispId(346)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001933 RID: 6451
		[DispId(345)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Compare2002([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AuthorName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CompareTarget, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DetectFormatChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreAllComparisonWarnings, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles);

		// Token: 0x06001934 RID: 6452
		[DispId(349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckIn([In] bool SaveChanges = true, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Comments, [In] bool MakePublic = false);

		// Token: 0x06001935 RID: 6453
		[DispId(351)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool CanCheckin();

		// Token: 0x06001936 RID: 6454
		[DispId(362)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Merge([MarshalAs(UnmanagedType.BStr)] [In] string FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MergeTarget, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DetectFormatChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseFormattingFrom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles);

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x06001937 RID: 6455
		// (set) Token: 0x06001938 RID: 6456
		[DispId(347)]
		public virtual extern bool EmbedSmartTags { [TypeLibFunc(64)] [DispId(347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(347)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x06001939 RID: 6457
		// (set) Token: 0x0600193A RID: 6458
		[DispId(348)]
		public virtual extern bool SmartTagsAsXMLProps { [TypeLibFunc(64)] [DispId(348)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(348)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x0600193B RID: 6459
		// (set) Token: 0x0600193C RID: 6460
		[DispId(357)]
		public virtual extern MsoEncoding TextEncoding { [DispId(357)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(357)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x0600193D RID: 6461
		// (set) Token: 0x0600193E RID: 6462
		[DispId(358)]
		public virtual extern WdLineEndingType TextLineEnding { [DispId(358)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(358)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600193F RID: 6463
		[DispId(353)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendForReview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowMessage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeAttachment);

		// Token: 0x06001940 RID: 6464
		[DispId(354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReplyWithChanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowMessage);

		// Token: 0x06001941 RID: 6465
		[DispId(356)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void EndReview();

		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x06001942 RID: 6466
		[DispId(360)]
		public virtual extern StyleSheets StyleSheets { [DispId(360)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CD2 RID: 3282
		// (get) Token: 0x06001943 RID: 6467
		[DispId(365)]
		public virtual extern object DefaultTableStyle { [DispId(365)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x06001944 RID: 6468
		[DispId(367)]
		public virtual extern string PasswordEncryptionProvider { [DispId(367)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x06001945 RID: 6469
		[DispId(368)]
		public virtual extern string PasswordEncryptionAlgorithm { [DispId(368)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x06001946 RID: 6470
		[DispId(369)]
		public virtual extern int PasswordEncryptionKeyLength { [DispId(369)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x06001947 RID: 6471
		[DispId(370)]
		public virtual extern bool PasswordEncryptionFileProperties { [DispId(370)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001948 RID: 6472
		[DispId(361)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetPasswordEncryptionOptions([MarshalAs(UnmanagedType.BStr)] [In] string PasswordEncryptionProvider, [MarshalAs(UnmanagedType.BStr)] [In] string PasswordEncryptionAlgorithm, [In] int PasswordEncryptionKeyLength, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordEncryptionFileProperties);

		// Token: 0x06001949 RID: 6473
		[TypeLibFunc(64)]
		[DispId(363)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RecheckSmartTags();

		// Token: 0x0600194A RID: 6474
		[TypeLibFunc(64)]
		[DispId(364)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveSmartTags();

		// Token: 0x0600194B RID: 6475
		[DispId(366)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetDefaultTableStyle([MarshalAs(UnmanagedType.Struct)] [In] ref object Style, [In] bool SetInTemplate);

		// Token: 0x0600194C RID: 6476
		[DispId(371)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DeleteAllComments();

		// Token: 0x0600194D RID: 6477
		[DispId(372)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AcceptAllRevisionsShown();

		// Token: 0x0600194E RID: 6478
		[DispId(373)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RejectAllRevisionsShown();

		// Token: 0x0600194F RID: 6479
		[DispId(374)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DeleteAllCommentsShown();

		// Token: 0x06001950 RID: 6480
		[DispId(375)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ResetFormFields();

		// Token: 0x06001951 RID: 6481
		[DispId(376)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LockComments, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EmbedTrueTypeFonts, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveNativePictureFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveFormsData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveAsAOCELetter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Encoding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertLineBreaks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AllowSubstitutions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LineEnding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddBiDiMarks);

		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x06001952 RID: 6482
		// (set) Token: 0x06001953 RID: 6483
		[DispId(377)]
		public virtual extern bool EmbedLinguisticData { [DispId(377)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(377)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x06001954 RID: 6484
		// (set) Token: 0x06001955 RID: 6485
		[DispId(448)]
		public virtual extern bool FormattingShowFont { [DispId(448)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(448)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x06001956 RID: 6486
		// (set) Token: 0x06001957 RID: 6487
		[DispId(449)]
		public virtual extern bool FormattingShowClear { [DispId(449)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(449)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x06001958 RID: 6488
		// (set) Token: 0x06001959 RID: 6489
		[DispId(450)]
		public virtual extern bool FormattingShowParagraph { [DispId(450)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(450)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x0600195A RID: 6490
		// (set) Token: 0x0600195B RID: 6491
		[DispId(451)]
		public virtual extern bool FormattingShowNumbering { [DispId(451)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(451)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x0600195C RID: 6492
		// (set) Token: 0x0600195D RID: 6493
		[DispId(452)]
		public virtual extern WdShowFilter FormattingShowFilter { [DispId(452)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(452)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600195E RID: 6494
		[TypeLibFunc(64)]
		[DispId(378)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckNewSmartTags();

		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x0600195F RID: 6495
		[DispId(453)]
		public virtual extern Permission Permission { [DispId(453)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x06001960 RID: 6496
		[DispId(460)]
		public virtual extern XMLNodes XMLNodes { [DispId(460)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x06001961 RID: 6497
		[DispId(461)]
		public virtual extern XMLSchemaReferences XMLSchemaReferences { [DispId(461)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x06001962 RID: 6498
		[DispId(462)]
		public virtual extern SmartDocument SmartDocument { [DispId(462)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x06001963 RID: 6499
		[DispId(463)]
		public virtual extern SharedWorkspace SharedWorkspace { [TypeLibFunc(64)] [DispId(463)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x06001964 RID: 6500
		[DispId(466)]
		public virtual extern Sync Sync { [DispId(466)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x06001965 RID: 6501
		// (set) Token: 0x06001966 RID: 6502
		[DispId(471)]
		public virtual extern bool EnforceStyle { [DispId(471)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(471)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x06001967 RID: 6503
		// (set) Token: 0x06001968 RID: 6504
		[DispId(472)]
		public virtual extern bool AutoFormatOverride { [DispId(472)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(472)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x06001969 RID: 6505
		// (set) Token: 0x0600196A RID: 6506
		[DispId(473)]
		public virtual extern bool XMLSaveDataOnly { [DispId(473)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(473)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x0600196B RID: 6507
		// (set) Token: 0x0600196C RID: 6508
		[DispId(477)]
		public virtual extern bool XMLHideNamespaces { [DispId(477)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(477)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x0600196D RID: 6509
		// (set) Token: 0x0600196E RID: 6510
		[DispId(478)]
		public virtual extern bool XMLShowAdvancedErrors { [DispId(478)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(478)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x0600196F RID: 6511
		// (set) Token: 0x06001970 RID: 6512
		[DispId(474)]
		public virtual extern bool XMLUseXSLTWhenSaving { [DispId(474)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(474)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x06001971 RID: 6513
		// (set) Token: 0x06001972 RID: 6514
		[DispId(475)]
		public virtual extern string XMLSaveThroughXSLT { [DispId(475)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(475)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x06001973 RID: 6515
		[DispId(476)]
		public virtual extern DocumentLibraryVersions DocumentLibraryVersions { [DispId(476)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x06001974 RID: 6516
		// (set) Token: 0x06001975 RID: 6517
		[DispId(481)]
		public virtual extern bool ReadingModeLayoutFrozen { [DispId(481)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(481)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x06001976 RID: 6518
		// (set) Token: 0x06001977 RID: 6519
		[DispId(484)]
		public virtual extern bool RemoveDateAndTime { [DispId(484)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(484)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001978 RID: 6520
		[DispId(464)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendFaxOverInternet([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ShowMessage);

		// Token: 0x06001979 RID: 6521
		[DispId(500)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void TransformDocument([MarshalAs(UnmanagedType.BStr)] [In] string Path, [In] bool DataOnly = true);

		// Token: 0x0600197A RID: 6522
		[DispId(467)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Protect([In] WdProtectionType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NoReset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UseIRM, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EnforceStyleLock);

		// Token: 0x0600197B RID: 6523
		[DispId(468)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SelectAllEditableRanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EditorID);

		// Token: 0x0600197C RID: 6524
		[DispId(469)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DeleteAllEditableRanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EditorID);

		// Token: 0x0600197D RID: 6525
		[DispId(479)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DeleteAllInkAnnotations();

		// Token: 0x0600197E RID: 6526
		[DispId(482)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddDocumentWorkspaceHeader([In] bool RichFormat, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [MarshalAs(UnmanagedType.BStr)] [In] string Title, [MarshalAs(UnmanagedType.BStr)] [In] string Description, [MarshalAs(UnmanagedType.BStr)] [In] string ID);

		// Token: 0x0600197F RID: 6527
		[DispId(483)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveDocumentWorkspaceHeader([MarshalAs(UnmanagedType.BStr)] [In] string ID);

		// Token: 0x06001980 RID: 6528
		[DispId(485)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Compare([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AuthorName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CompareTarget, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object DetectFormatChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreAllComparisonWarnings, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RemovePersonalInformation, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RemoveDateAndTime);

		// Token: 0x06001981 RID: 6529
		[DispId(487)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveLockedStyles();

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x06001982 RID: 6530
		[DispId(486)]
		public virtual extern XMLChildNodeSuggestions ChildNodeSuggestions { [DispId(486)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001983 RID: 6531
		[DispId(488)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern XMLNode SelectSingleNode([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.BStr)] [In] string PrefixMapping = "", [In] bool FastSearchSkippingTextNodes = true);

		// Token: 0x06001984 RID: 6532
		[DispId(489)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern XMLNodes SelectNodes([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.BStr)] [In] string PrefixMapping = "", [In] bool FastSearchSkippingTextNodes = true);

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x06001985 RID: 6533
		[DispId(490)]
		public virtual extern XMLNodes XMLSchemaViolations { [DispId(490)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x06001986 RID: 6534
		// (set) Token: 0x06001987 RID: 6535
		[DispId(491)]
		public virtual extern int ReadingLayoutSizeX { [DispId(491)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(491)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x06001988 RID: 6536
		// (set) Token: 0x06001989 RID: 6537
		[DispId(492)]
		public virtual extern int ReadingLayoutSizeY { [DispId(492)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(492)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x0600198A RID: 6538
		// (set) Token: 0x0600198B RID: 6539
		[DispId(493)]
		public virtual extern WdStyleSort StyleSortMethod { [DispId(493)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(493)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x0600198C RID: 6540
		[DispId(496)]
		public virtual extern MetaProperties ContentTypeProperties { [DispId(496)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x0600198D RID: 6541
		// (set) Token: 0x0600198E RID: 6542
		[DispId(499)]
		public virtual extern bool TrackMoves { [DispId(499)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(499)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x0600198F RID: 6543
		// (set) Token: 0x06001990 RID: 6544
		[DispId(502)]
		public virtual extern bool TrackFormatting { [DispId(502)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(502)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001991 RID: 6545
		[TypeLibFunc(64)]
		[DispId(503)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Dummy1();

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x06001992 RID: 6546
		[DispId(504)]
		public virtual extern OMaths OMaths { [DispId(504)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001993 RID: 6547
		[DispId(495)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveDocumentInformation([In] WdRemoveDocInfoType RemoveDocInfoType);

		// Token: 0x06001994 RID: 6548
		[DispId(501)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckInWithVersion([In] bool SaveChanges = true, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Comments, [In] bool MakePublic = false, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object VersionType);

		// Token: 0x06001995 RID: 6549
		[TypeLibFunc(64)]
		[DispId(505)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Dummy2();

		// Token: 0x06001996 RID: 6550
		[TypeLibFunc(64)]
		[DispId(506)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Dummy3();

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x06001997 RID: 6551
		[DispId(507)]
		public virtual extern ServerPolicy ServerPolicy { [DispId(507)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x06001998 RID: 6552
		[DispId(508)]
		public virtual extern ContentControls ContentControls { [DispId(508)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x06001999 RID: 6553
		[DispId(510)]
		public virtual extern DocumentInspectors DocumentInspectors { [DispId(510)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600199A RID: 6554
		[DispId(509)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void LockServerFile();

		// Token: 0x0600199B RID: 6555
		[DispId(511)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern WorkflowTasks GetWorkflowTasks();

		// Token: 0x0600199C RID: 6556
		[DispId(512)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern WorkflowTemplates GetWorkflowTemplates();

		// Token: 0x0600199D RID: 6557
		[TypeLibFunc(64)]
		[DispId(514)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Dummy4();

		// Token: 0x0600199E RID: 6558
		[DispId(515)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddMeetingWorkspaceHeader([In] bool SkipIfAbsent, [MarshalAs(UnmanagedType.BStr)] [In] string Url, [MarshalAs(UnmanagedType.BStr)] [In] string Title, [MarshalAs(UnmanagedType.BStr)] [In] string Description, [MarshalAs(UnmanagedType.BStr)] [In] string ID);

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x0600199F RID: 6559
		[DispId(516)]
		public virtual extern Bibliography Bibliography { [DispId(516)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x060019A0 RID: 6560
		// (set) Token: 0x060019A1 RID: 6561
		[DispId(517)]
		public virtual extern bool LockTheme { [DispId(517)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(517)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x060019A2 RID: 6562
		// (set) Token: 0x060019A3 RID: 6563
		[DispId(518)]
		public virtual extern bool LockQuickStyleSet { [DispId(518)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(518)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x060019A4 RID: 6564
		[DispId(519)]
		public virtual extern string OriginalDocumentTitle { [DispId(519)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x060019A5 RID: 6565
		[DispId(520)]
		public virtual extern string RevisedDocumentTitle { [DispId(520)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x060019A6 RID: 6566
		[DispId(521)]
		public virtual extern CustomXMLParts CustomXMLParts { [DispId(521)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x060019A7 RID: 6567
		// (set) Token: 0x060019A8 RID: 6568
		[DispId(522)]
		public virtual extern bool FormattingShowNextLevel { [DispId(522)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(522)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x060019A9 RID: 6569
		// (set) Token: 0x060019AA RID: 6570
		[DispId(523)]
		public virtual extern bool FormattingShowUserStyleName { [DispId(523)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(523)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060019AB RID: 6571
		[DispId(524)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveAsQuickStyleSet([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x060019AC RID: 6572
		[DispId(525)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ApplyQuickStyleSet([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x060019AD RID: 6573
		[DispId(526)]
		public virtual extern Research Research { [DispId(526)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x060019AE RID: 6574
		// (set) Token: 0x060019AF RID: 6575
		[DispId(527)]
		public virtual extern bool Final { [DispId(527)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(527)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x060019B0 RID: 6576
		// (set) Token: 0x060019B1 RID: 6577
		[DispId(528)]
		public virtual extern WdOMathBreakBin OMathBreakBin { [DispId(528)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(528)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x060019B2 RID: 6578
		// (set) Token: 0x060019B3 RID: 6579
		[DispId(529)]
		public virtual extern WdOMathBreakSub OMathBreakSub { [DispId(529)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(529)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x060019B4 RID: 6580
		// (set) Token: 0x060019B5 RID: 6581
		[DispId(530)]
		public virtual extern WdOMathJc OMathJc { [DispId(530)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(530)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x060019B6 RID: 6582
		// (set) Token: 0x060019B7 RID: 6583
		[DispId(531)]
		public virtual extern float OMathLeftMargin { [DispId(531)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(531)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x060019B8 RID: 6584
		// (set) Token: 0x060019B9 RID: 6585
		[DispId(532)]
		public virtual extern float OMathRightMargin { [DispId(532)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(532)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x060019BA RID: 6586
		// (set) Token: 0x060019BB RID: 6587
		[DispId(535)]
		public virtual extern float OMathWrap { [DispId(535)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(535)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D09 RID: 3337
		// (get) Token: 0x060019BC RID: 6588
		// (set) Token: 0x060019BD RID: 6589
		[DispId(536)]
		public virtual extern bool OMathIntSubSupLim { [DispId(536)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(536)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x060019BE RID: 6590
		// (set) Token: 0x060019BF RID: 6591
		[DispId(537)]
		public virtual extern bool OMathNarySupSubLim { [DispId(537)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(537)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x060019C0 RID: 6592
		// (set) Token: 0x060019C1 RID: 6593
		[DispId(539)]
		public virtual extern bool OMathSmallFrac { [DispId(539)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(539)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x060019C2 RID: 6594
		[DispId(542)]
		public virtual extern string WordOpenXML { [DispId(542)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x060019C3 RID: 6595
		[DispId(545)]
		public virtual extern OfficeTheme DocumentTheme { [DispId(545)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060019C4 RID: 6596
		[DispId(546)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ApplyDocumentTheme([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x060019C5 RID: 6597
		[DispId(548)]
		public virtual extern bool HasVBProject { [DispId(548)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060019C6 RID: 6598
		[DispId(549)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern ContentControls SelectLinkedControls([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLNode Node);

		// Token: 0x060019C7 RID: 6599
		[DispId(550)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern ContentControls SelectUnlinkedControls([MarshalAs(UnmanagedType.Interface)] [In] CustomXMLPart Stream = null);

		// Token: 0x060019C8 RID: 6600
		[DispId(551)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern ContentControls SelectContentControlsByTitle([MarshalAs(UnmanagedType.BStr)] [In] string Title);

		// Token: 0x060019C9 RID: 6601
		[DispId(552)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ExportAsFixedFormat([MarshalAs(UnmanagedType.BStr)] [In] string OutputFileName, [In] WdExportFormat ExportFormat, [In] bool OpenAfterExport = false, [In] WdExportOptimizeFor OptimizeFor = WdExportOptimizeFor.wdExportOptimizeForPrint, [In] WdExportRange Range = WdExportRange.wdExportAllDocument, [In] int From = 1, [In] int To = 1, [In] WdExportItem Item = WdExportItem.wdExportDocumentContent, [In] bool IncludeDocProps = false, [In] bool KeepIRM = true, [In] WdExportCreateBookmarks CreateBookmarks = WdExportCreateBookmarks.wdExportCreateNoBookmarks, [In] bool DocStructureTags = true, [In] bool BitmapMissingFonts = true, [In] bool UseISO19005_1 = false, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FixedFormatExtClassPtr);

		// Token: 0x060019CA RID: 6602
		[DispId(553)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FreezeLayout();

		// Token: 0x060019CB RID: 6603
		[TypeLibFunc(64)]
		[DispId(554)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UnfreezeLayout();

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x060019CC RID: 6604
		// (set) Token: 0x060019CD RID: 6605
		[DispId(555)]
		public virtual extern string OMathFontName { [DispId(555)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(555)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060019CE RID: 6606
		[DispId(558)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DowngradeDocument();

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x060019CF RID: 6607
		// (set) Token: 0x060019D0 RID: 6608
		[DispId(559)]
		public virtual extern string EncryptionProvider { [DispId(559)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(559)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x060019D1 RID: 6609
		// (set) Token: 0x060019D2 RID: 6610
		[DispId(560)]
		public virtual extern bool UseMathDefaults { [DispId(560)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(560)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x060019D3 RID: 6611
		[DispId(563)]
		public virtual extern int CurrentRsid { [DispId(563)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060019D4 RID: 6612
		[DispId(561)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Convert();

		// Token: 0x060019D5 RID: 6613
		[DispId(562)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern ContentControls SelectContentControlsByTag([MarshalAs(UnmanagedType.BStr)] [In] string Tag);

		// Token: 0x060019D6 RID: 6614
		[DispId(650)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ConvertAutoHyphens();

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x060019D7 RID: 6615
		[DispId(564)]
		public virtual extern int DocID { [TypeLibFunc(64)] [DispId(564)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060019D8 RID: 6616
		[DispId(566)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ApplyQuickStyleSet2([MarshalAs(UnmanagedType.Struct)] [In] ref object Style);

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x060019D9 RID: 6617
		[DispId(567)]
		public virtual extern int CompatibilityMode { [DispId(567)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060019DA RID: 6618
		[DispId(568)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveAs2([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LockComments, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EmbedTrueTypeFonts, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveNativePictureFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveFormsData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveAsAOCELetter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Encoding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InsertLineBreaks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AllowSubstitutions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LineEnding, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddBiDiMarks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CompatibilityMode);

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x060019DB RID: 6619
		[DispId(600)]
		public virtual extern CoAuthoring CoAuthoring { [DispId(600)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060019DC RID: 6620
		[DispId(571)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetCompatibilityMode([In] int Mode);

		// Token: 0x14000091 RID: 145
		// (add) Token: 0x060019DD RID: 6621
		// (remove) Token: 0x060019DE RID: 6622
		public virtual extern event DocumentEvents2_NewEventHandler New;

		// Token: 0x14000092 RID: 146
		// (add) Token: 0x060019DF RID: 6623
		// (remove) Token: 0x060019E0 RID: 6624
		public virtual extern event DocumentEvents2_OpenEventHandler Open;

		// Token: 0x14000093 RID: 147
		// (add) Token: 0x060019E1 RID: 6625
		// (remove) Token: 0x060019E2 RID: 6626
		public virtual extern event DocumentEvents2_CloseEventHandler DocumentEvents2_Event_Close;

		// Token: 0x14000094 RID: 148
		// (add) Token: 0x060019E3 RID: 6627
		// (remove) Token: 0x060019E4 RID: 6628
		public virtual extern event DocumentEvents2_SyncEventHandler DocumentEvents2_Event_Sync;

		// Token: 0x14000095 RID: 149
		// (add) Token: 0x060019E5 RID: 6629
		// (remove) Token: 0x060019E6 RID: 6630
		public virtual extern event DocumentEvents2_XMLAfterInsertEventHandler XMLAfterInsert;

		// Token: 0x14000096 RID: 150
		// (add) Token: 0x060019E7 RID: 6631
		// (remove) Token: 0x060019E8 RID: 6632
		public virtual extern event DocumentEvents2_XMLBeforeDeleteEventHandler XMLBeforeDelete;

		// Token: 0x14000097 RID: 151
		// (add) Token: 0x060019E9 RID: 6633
		// (remove) Token: 0x060019EA RID: 6634
		public virtual extern event DocumentEvents2_ContentControlAfterAddEventHandler ContentControlAfterAdd;

		// Token: 0x14000098 RID: 152
		// (add) Token: 0x060019EB RID: 6635
		// (remove) Token: 0x060019EC RID: 6636
		public virtual extern event DocumentEvents2_ContentControlBeforeDeleteEventHandler ContentControlBeforeDelete;

		// Token: 0x14000099 RID: 153
		// (add) Token: 0x060019ED RID: 6637
		// (remove) Token: 0x060019EE RID: 6638
		public virtual extern event DocumentEvents2_ContentControlOnExitEventHandler ContentControlOnExit;

		// Token: 0x1400009A RID: 154
		// (add) Token: 0x060019EF RID: 6639
		// (remove) Token: 0x060019F0 RID: 6640
		public virtual extern event DocumentEvents2_ContentControlOnEnterEventHandler ContentControlOnEnter;

		// Token: 0x1400009B RID: 155
		// (add) Token: 0x060019F1 RID: 6641
		// (remove) Token: 0x060019F2 RID: 6642
		public virtual extern event DocumentEvents2_ContentControlBeforeStoreUpdateEventHandler ContentControlBeforeStoreUpdate;

		// Token: 0x1400009C RID: 156
		// (add) Token: 0x060019F3 RID: 6643
		// (remove) Token: 0x060019F4 RID: 6644
		public virtual extern event DocumentEvents2_ContentControlBeforeContentUpdateEventHandler ContentControlBeforeContentUpdate;

		// Token: 0x1400009D RID: 157
		// (add) Token: 0x060019F5 RID: 6645
		// (remove) Token: 0x060019F6 RID: 6646
		public virtual extern event DocumentEvents2_BuildingBlockInsertEventHandler BuildingBlockInsert;

		// Token: 0x1400009E RID: 158
		// (add) Token: 0x060019F7 RID: 6647
		// (remove) Token: 0x060019F8 RID: 6648
		public virtual extern event DocumentEvents_NewEventHandler DocumentEvents_Event_New;

		// Token: 0x1400009F RID: 159
		// (add) Token: 0x060019F9 RID: 6649
		// (remove) Token: 0x060019FA RID: 6650
		public virtual extern event DocumentEvents_OpenEventHandler DocumentEvents_Event_Open;

		// Token: 0x140000A0 RID: 160
		// (add) Token: 0x060019FB RID: 6651
		// (remove) Token: 0x060019FC RID: 6652
		public virtual extern event DocumentEvents_CloseEventHandler DocumentEvents_Event_Close;
	}
}
