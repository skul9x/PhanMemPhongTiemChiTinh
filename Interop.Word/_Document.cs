using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;
using VBIDE;

namespace Word
{
	// Token: 0x020000C8 RID: 200
	[DefaultMember("Name")]
	[Guid("0002096B-0000-0000-C000-000000000046")]
	[TypeLibType(4176)]
	[ComImport]
	public interface _Document
	{
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000130 RID: 304
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000131 RID: 305
		[DispId(1)]
		Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000132 RID: 306
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000133 RID: 307
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000134 RID: 308
		[DispId(1000)]
		object BuiltInDocumentProperties { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000135 RID: 309
		[DispId(2)]
		object CustomDocumentProperties { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000136 RID: 310
		[DispId(3)]
		string Path { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000137 RID: 311
		[DispId(4)]
		Bookmarks Bookmarks { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000138 RID: 312
		[DispId(6)]
		Tables Tables { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000139 RID: 313
		[DispId(7)]
		Footnotes Footnotes { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600013A RID: 314
		[DispId(8)]
		Endnotes Endnotes { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600013B RID: 315
		[DispId(9)]
		Comments Comments { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600013C RID: 316
		[DispId(10)]
		WdDocumentType Type { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600013D RID: 317
		// (set) Token: 0x0600013E RID: 318
		[DispId(11)]
		bool AutoHyphenation { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600013F RID: 319
		// (set) Token: 0x06000140 RID: 320
		[DispId(12)]
		bool HyphenateCaps { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000141 RID: 321
		// (set) Token: 0x06000142 RID: 322
		[DispId(13)]
		int HyphenationZone { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000143 RID: 323
		// (set) Token: 0x06000144 RID: 324
		[DispId(14)]
		int ConsecutiveHyphensLimit { [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(14)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000145 RID: 325
		[DispId(15)]
		Sections Sections { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000146 RID: 326
		[DispId(16)]
		Paragraphs Paragraphs { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000147 RID: 327
		[DispId(17)]
		Words Words { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000148 RID: 328
		[DispId(18)]
		Sentences Sentences { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000149 RID: 329
		[DispId(19)]
		Characters Characters { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600014A RID: 330
		[DispId(20)]
		Fields Fields { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600014B RID: 331
		[DispId(21)]
		FormFields FormFields { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600014C RID: 332
		[DispId(22)]
		Styles Styles { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600014D RID: 333
		[DispId(23)]
		Frames Frames { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600014E RID: 334
		[DispId(25)]
		TablesOfFigures TablesOfFigures { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600014F RID: 335
		[DispId(26)]
		Variables Variables { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000150 RID: 336
		[DispId(27)]
		MailMerge MailMerge { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000151 RID: 337
		[DispId(28)]
		Envelope Envelope { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000152 RID: 338
		[DispId(29)]
		string FullName { [DispId(29)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000153 RID: 339
		[DispId(30)]
		Revisions Revisions { [DispId(30)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000154 RID: 340
		[DispId(31)]
		TablesOfContents TablesOfContents { [DispId(31)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000155 RID: 341
		[DispId(32)]
		TablesOfAuthorities TablesOfAuthorities { [DispId(32)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x06000156 RID: 342
		// (set) Token: 0x06000157 RID: 343
		[DispId(1101)]
		PageSetup PageSetup { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000158 RID: 344
		[DispId(34)]
		Windows Windows { [DispId(34)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000159 RID: 345
		// (set) Token: 0x0600015A RID: 346
		[DispId(35)]
		bool HasRoutingSlip { [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(35)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600015B RID: 347
		[DispId(36)]
		RoutingSlip RoutingSlip { [DispId(36)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600015C RID: 348
		[DispId(37)]
		bool Routed { [DispId(37)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600015D RID: 349
		[DispId(38)]
		TablesOfAuthoritiesCategories TablesOfAuthoritiesCategories { [DispId(38)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600015E RID: 350
		[DispId(39)]
		Indexes Indexes { [DispId(39)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600015F RID: 351
		// (set) Token: 0x06000160 RID: 352
		[DispId(40)]
		bool Saved { [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(40)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000161 RID: 353
		[DispId(41)]
		Range Content { [DispId(41)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000162 RID: 354
		[DispId(42)]
		Window ActiveWindow { [DispId(42)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000163 RID: 355
		// (set) Token: 0x06000164 RID: 356
		[DispId(43)]
		WdDocumentKind Kind { [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(43)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000165 RID: 357
		[DispId(44)]
		bool ReadOnly { [DispId(44)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000166 RID: 358
		[DispId(45)]
		Subdocuments Subdocuments { [DispId(45)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000167 RID: 359
		[DispId(46)]
		bool IsMasterDocument { [DispId(46)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000168 RID: 360
		// (set) Token: 0x06000169 RID: 361
		[DispId(48)]
		float DefaultTabStop { [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(48)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600016A RID: 362
		// (set) Token: 0x0600016B RID: 363
		[DispId(50)]
		bool EmbedTrueTypeFonts { [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(50)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600016C RID: 364
		// (set) Token: 0x0600016D RID: 365
		[DispId(51)]
		bool SaveFormsData { [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(51)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x0600016E RID: 366
		// (set) Token: 0x0600016F RID: 367
		[DispId(52)]
		bool ReadOnlyRecommended { [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(52)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000170 RID: 368
		// (set) Token: 0x06000171 RID: 369
		[DispId(53)]
		bool SaveSubsetFonts { [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(53)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000172 RID: 370
		// (set) Token: 0x06000173 RID: 371
		[DispId(55)]
		bool Compatibility { [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(55)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000174 RID: 372
		[DispId(56)]
		StoryRanges StoryRanges { [DispId(56)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000175 RID: 373
		[DispId(57)]
		CommandBars CommandBars { [DispId(57)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000176 RID: 374
		[DispId(58)]
		bool IsSubdocument { [DispId(58)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000177 RID: 375
		[DispId(59)]
		int SaveFormat { [DispId(59)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000178 RID: 376
		[DispId(60)]
		WdProtectionType ProtectionType { [DispId(60)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000179 RID: 377
		[DispId(61)]
		Hyperlinks Hyperlinks { [DispId(61)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600017A RID: 378
		[DispId(62)]
		Shapes Shapes { [DispId(62)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600017B RID: 379
		[DispId(63)]
		ListTemplates ListTemplates { [DispId(63)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x0600017C RID: 380
		[DispId(64)]
		Lists Lists { [DispId(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x0600017D RID: 381
		// (set) Token: 0x0600017E RID: 382
		[DispId(66)]
		bool UpdateStylesOnOpen { [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(66)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600017F RID: 383
		// (set) Token: 0x06000180 RID: 384
		[DispId(67)]
		object AttachedTemplate { [TypeLibFunc(1024)] [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(1024)] [DispId(67)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000181 RID: 385
		[DispId(68)]
		InlineShapes InlineShapes { [DispId(68)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000182 RID: 386
		// (set) Token: 0x06000183 RID: 387
		[DispId(69)]
		Shape Background { [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(69)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000184 RID: 388
		// (set) Token: 0x06000185 RID: 389
		[DispId(70)]
		bool GrammarChecked { [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(70)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000186 RID: 390
		// (set) Token: 0x06000187 RID: 391
		[DispId(71)]
		bool SpellingChecked { [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(71)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000188 RID: 392
		// (set) Token: 0x06000189 RID: 393
		[DispId(72)]
		bool ShowGrammaticalErrors { [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(72)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600018A RID: 394
		// (set) Token: 0x0600018B RID: 395
		[DispId(73)]
		bool ShowSpellingErrors { [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(73)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600018C RID: 396
		[DispId(75)]
		Versions Versions { [DispId(75)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600018D RID: 397
		// (set) Token: 0x0600018E RID: 398
		[DispId(76)]
		bool ShowSummary { [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(76)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600018F RID: 399
		// (set) Token: 0x06000190 RID: 400
		[DispId(77)]
		WdSummaryMode SummaryViewMode { [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(77)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000191 RID: 401
		// (set) Token: 0x06000192 RID: 402
		[DispId(78)]
		int SummaryLength { [DispId(78)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(78)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000193 RID: 403
		// (set) Token: 0x06000194 RID: 404
		[DispId(79)]
		bool PrintFractionalWidths { [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(79)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000195 RID: 405
		// (set) Token: 0x06000196 RID: 406
		[DispId(80)]
		bool PrintPostScriptOverText { [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(80)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000197 RID: 407
		[DispId(82)]
		object Container { [DispId(82)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000198 RID: 408
		// (set) Token: 0x06000199 RID: 409
		[DispId(83)]
		bool PrintFormsData { [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(83)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600019A RID: 410
		[DispId(84)]
		ListParagraphs ListParagraphs { [DispId(84)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000F6 RID: 246
		// (set) Token: 0x0600019B RID: 411
		[DispId(85)]
		string Password { [DispId(85)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000F7 RID: 247
		// (set) Token: 0x0600019C RID: 412
		[DispId(86)]
		string WritePassword { [DispId(86)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600019D RID: 413
		[DispId(87)]
		bool HasPassword { [DispId(87)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600019E RID: 414
		[DispId(88)]
		bool WriteReserved { [DispId(88)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600019F RID: 415
		// (set) Token: 0x060001A0 RID: 416
		[DispId(90)]
		string ActiveWritingStyle { [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(90)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060001A1 RID: 417
		// (set) Token: 0x060001A2 RID: 418
		[DispId(92)]
		bool UserControl { [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(92)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060001A3 RID: 419
		// (set) Token: 0x060001A4 RID: 420
		[DispId(93)]
		bool HasMailer { [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(93)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060001A5 RID: 421
		[DispId(94)]
		Mailer Mailer { [DispId(94)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060001A6 RID: 422
		[DispId(96)]
		ReadabilityStatistics ReadabilityStatistics { [DispId(96)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060001A7 RID: 423
		[DispId(97)]
		ProofreadingErrors GrammaticalErrors { [DispId(97)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060001A8 RID: 424
		[DispId(98)]
		ProofreadingErrors SpellingErrors { [DispId(98)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060001A9 RID: 425
		[DispId(99)]
		VBProject VBProject { [DispId(99)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060001AA RID: 426
		[DispId(100)]
		bool FormsDesign { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060001AB RID: 427
		// (set) Token: 0x060001AC RID: 428
		[DispId(-2147418112)]
		string _CodeName { [TypeLibFunc(1024)] [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060001AD RID: 429
		[DispId(262)]
		string CodeName { [DispId(262)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060001AE RID: 430
		// (set) Token: 0x060001AF RID: 431
		[DispId(300)]
		bool SnapToGrid { [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060001B0 RID: 432
		// (set) Token: 0x060001B1 RID: 433
		[DispId(301)]
		bool SnapToShapes { [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(301)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060001B2 RID: 434
		// (set) Token: 0x060001B3 RID: 435
		[DispId(302)]
		float GridDistanceHorizontal { [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(302)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060001B4 RID: 436
		// (set) Token: 0x060001B5 RID: 437
		[DispId(303)]
		float GridDistanceVertical { [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(303)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060001B6 RID: 438
		// (set) Token: 0x060001B7 RID: 439
		[DispId(304)]
		float GridOriginHorizontal { [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(304)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060001B8 RID: 440
		// (set) Token: 0x060001B9 RID: 441
		[DispId(305)]
		float GridOriginVertical { [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060001BA RID: 442
		// (set) Token: 0x060001BB RID: 443
		[DispId(306)]
		int GridSpaceBetweenHorizontalLines { [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060001BC RID: 444
		// (set) Token: 0x060001BD RID: 445
		[DispId(307)]
		int GridSpaceBetweenVerticalLines { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060001BE RID: 446
		// (set) Token: 0x060001BF RID: 447
		[DispId(308)]
		bool GridOriginFromMargin { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060001C0 RID: 448
		// (set) Token: 0x060001C1 RID: 449
		[DispId(309)]
		bool KerningByAlgorithm { [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(309)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060001C2 RID: 450
		// (set) Token: 0x060001C3 RID: 451
		[DispId(310)]
		WdJustificationMode JustificationMode { [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060001C4 RID: 452
		// (set) Token: 0x060001C5 RID: 453
		[DispId(311)]
		WdFarEastLineBreakLevel FarEastLineBreakLevel { [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(311)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060001C6 RID: 454
		// (set) Token: 0x060001C7 RID: 455
		[DispId(312)]
		string NoLineBreakBefore { [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060001C8 RID: 456
		// (set) Token: 0x060001C9 RID: 457
		[DispId(313)]
		string NoLineBreakAfter { [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060001CA RID: 458
		// (set) Token: 0x060001CB RID: 459
		[DispId(314)]
		bool TrackRevisions { [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060001CC RID: 460
		// (set) Token: 0x060001CD RID: 461
		[DispId(315)]
		bool PrintRevisions { [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060001CE RID: 462
		// (set) Token: 0x060001CF RID: 463
		[DispId(316)]
		bool ShowRevisions { [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060001D0 RID: 464
		[DispId(1105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OriginalFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RouteDocument);

		// Token: 0x060001D1 RID: 465
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LockComments, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object EmbedTrueTypeFonts, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveNativePictureFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveFormsData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SaveAsAOCELetter);

		// Token: 0x060001D2 RID: 466
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Repaginate();

		// Token: 0x060001D3 RID: 467
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FitToPages();

		// Token: 0x060001D4 RID: 468
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ManualHyphenation();

		// Token: 0x060001D5 RID: 469
		[DispId(65535)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x060001D6 RID: 470
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DataForm();

		// Token: 0x060001D7 RID: 471
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Route();

		// Token: 0x060001D8 RID: 472
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Save();

		// Token: 0x060001D9 RID: 473
		[DispId(109)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOutOld([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint);

		// Token: 0x060001DA RID: 474
		[DispId(110)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendMail();

		// Token: 0x060001DB RID: 475
		[DispId(2000)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Range([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object End);

		// Token: 0x060001DC RID: 476
		[DispId(112)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RunAutoMacro([In] WdAutoMacros Which);

		// Token: 0x060001DD RID: 477
		[DispId(113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x060001DE RID: 478
		[DispId(114)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintPreview();

		// Token: 0x060001DF RID: 479
		[DispId(115)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range GoTo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object What, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Which, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Count, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name);

		// Token: 0x060001E0 RID: 480
		[DispId(116)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Undo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x060001E1 RID: 481
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Redo([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Times);

		// Token: 0x060001E2 RID: 482
		[DispId(118)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int ComputeStatistics([In] WdStatistic Statistic, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IncludeFootnotesAndEndnotes);

		// Token: 0x060001E3 RID: 483
		[DispId(119)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MakeCompatibilityDefault();

		// Token: 0x060001E4 RID: 484
		[DispId(120)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Protect([In] WdProtectionType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NoReset, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password);

		// Token: 0x060001E5 RID: 485
		[DispId(121)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Password);

		// Token: 0x060001E6 RID: 486
		[DispId(122)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EditionOptions([In] WdEditionType Type, [In] WdEditionOption Option, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format);

		// Token: 0x060001E7 RID: 487
		[DispId(123)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RunLetterWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LetterContent, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WizardMode);

		// Token: 0x060001E8 RID: 488
		[DispId(124)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		LetterContent GetLetterContent();

		// Token: 0x060001E9 RID: 489
		[DispId(125)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetLetterContent([MarshalAs(UnmanagedType.Struct)] [In] ref object LetterContent);

		// Token: 0x060001EA RID: 490
		[DispId(126)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CopyStylesFromTemplate([MarshalAs(UnmanagedType.BStr)] [In] string Template);

		// Token: 0x060001EB RID: 491
		[DispId(127)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateStyles();

		// Token: 0x060001EC RID: 492
		[DispId(131)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckGrammar();

		// Token: 0x060001ED RID: 493
		[DispId(132)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object CustomDictionary10);

		// Token: 0x060001EE RID: 494
		[DispId(135)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FollowHyperlink([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SubAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NewWindow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddHistory, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ExtraInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Method, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeaderInfo);

		// Token: 0x060001EF RID: 495
		[DispId(136)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddToFavorites();

		// Token: 0x060001F0 RID: 496
		[DispId(137)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reload();

		// Token: 0x060001F1 RID: 497
		[DispId(138)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range AutoSummarize([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Length, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Mode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object UpdateProperties);

		// Token: 0x060001F2 RID: 498
		[DispId(140)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveNumbers([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x060001F3 RID: 499
		[DispId(141)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertNumbersToText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType);

		// Token: 0x060001F4 RID: 500
		[DispId(142)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int CountNumberedItems([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object NumberType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Level);

		// Token: 0x060001F5 RID: 501
		[DispId(143)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Post();

		// Token: 0x060001F6 RID: 502
		[DispId(144)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ToggleFormsDesign();

		// Token: 0x060001F7 RID: 503
		[DispId(145)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Compare([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x060001F8 RID: 504
		[DispId(146)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UpdateSummaryProperties();

		// Token: 0x060001F9 RID: 505
		[DispId(147)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object GetCrossReferenceItems([MarshalAs(UnmanagedType.Struct)] [In] ref object ReferenceType);

		// Token: 0x060001FA RID: 506
		[DispId(148)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AutoFormat();

		// Token: 0x060001FB RID: 507
		[DispId(149)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ViewCode();

		// Token: 0x060001FC RID: 508
		[DispId(150)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ViewPropertyBrowser();

		// Token: 0x060001FD RID: 509
		[DispId(250)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ForwardMailer();

		// Token: 0x060001FE RID: 510
		[DispId(251)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reply();

		// Token: 0x060001FF RID: 511
		[DispId(252)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplyAll();

		// Token: 0x06000200 RID: 512
		[DispId(253)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendMailer([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Priority);

		// Token: 0x06000201 RID: 513
		[DispId(254)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UndoClear();

		// Token: 0x06000202 RID: 514
		[DispId(255)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PresentIt();

		// Token: 0x06000203 RID: 515
		[DispId(256)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SendFax([MarshalAs(UnmanagedType.BStr)] [In] string Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Subject);

		// Token: 0x06000204 RID: 516
		[DispId(257)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Merge([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x06000205 RID: 517
		[DispId(258)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClosePrintPreview();

		// Token: 0x06000206 RID: 518
		[DispId(259)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckConsistency();

		// Token: 0x06000207 RID: 519
		[DispId(260)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		LetterContent CreateLetterContent([MarshalAs(UnmanagedType.BStr)] [In] string DateFormat, [In] bool IncludeHeaderFooter, [MarshalAs(UnmanagedType.BStr)] [In] string PageDesign, [In] WdLetterStyle LetterStyle, [In] bool Letterhead, [In] WdLetterheadLocation LetterheadLocation, [In] float LetterheadSize, [MarshalAs(UnmanagedType.BStr)] [In] string RecipientName, [MarshalAs(UnmanagedType.BStr)] [In] string RecipientAddress, [MarshalAs(UnmanagedType.BStr)] [In] string Salutation, [In] WdSalutationType SalutationType, [MarshalAs(UnmanagedType.BStr)] [In] string RecipientReference, [MarshalAs(UnmanagedType.BStr)] [In] string MailingInstructions, [MarshalAs(UnmanagedType.BStr)] [In] string AttentionLine, [MarshalAs(UnmanagedType.BStr)] [In] string Subject, [MarshalAs(UnmanagedType.BStr)] [In] string CCList, [MarshalAs(UnmanagedType.BStr)] [In] string ReturnAddress, [MarshalAs(UnmanagedType.BStr)] [In] string SenderName, [MarshalAs(UnmanagedType.BStr)] [In] string Closing, [MarshalAs(UnmanagedType.BStr)] [In] string SenderCompany, [MarshalAs(UnmanagedType.BStr)] [In] string SenderJobTitle, [MarshalAs(UnmanagedType.BStr)] [In] string SenderInitials, [In] int EnclosureNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object InfoBlock, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object RecipientGender, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReturnAddressShortForm, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderCity, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderGender, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SenderReference);

		// Token: 0x06000208 RID: 520
		[DispId(317)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AcceptAllRevisions();

		// Token: 0x06000209 RID: 521
		[DispId(318)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RejectAllRevisions();

		// Token: 0x0600020A RID: 522
		[DispId(151)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DetectLanguage();

		// Token: 0x0600020B RID: 523
		[DispId(322)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ApplyTheme([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x0600020C RID: 524
		[DispId(323)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveTheme();

		// Token: 0x0600020D RID: 525
		[DispId(325)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WebPagePreview();

		// Token: 0x0600020E RID: 526
		[DispId(331)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReloadAs([In] MsoEncoding Encoding);

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600020F RID: 527
		[DispId(540)]
		string ActiveTheme { [DispId(540)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000210 RID: 528
		[DispId(541)]
		string ActiveThemeDisplayName { [DispId(541)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000211 RID: 529
		[DispId(319)]
		Email Email { [DispId(319)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000212 RID: 530
		[DispId(320)]
		Scripts Scripts { [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000213 RID: 531
		// (set) Token: 0x06000214 RID: 532
		[DispId(321)]
		bool LanguageDetected { [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000215 RID: 533
		// (set) Token: 0x06000216 RID: 534
		[DispId(326)]
		WdFarEastLineBreakLanguageID FarEastLineBreakLanguage { [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(326)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000217 RID: 535
		[DispId(327)]
		Frameset Frameset { [DispId(327)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000218 RID: 536
		// (set) Token: 0x06000219 RID: 537
		[DispId(328)]
		object ClickAndTypeParagraphStyle { [DispId(328)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(328)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600021A RID: 538
		[DispId(329)]
		HTMLProject HTMLProject { [DispId(329)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600021B RID: 539
		[DispId(330)]
		WebOptions WebOptions { [DispId(330)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600021C RID: 540
		[DispId(332)]
		MsoEncoding OpenEncoding { [DispId(332)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600021D RID: 541
		// (set) Token: 0x0600021E RID: 542
		[DispId(333)]
		MsoEncoding SaveEncoding { [DispId(333)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(333)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600021F RID: 543
		// (set) Token: 0x06000220 RID: 544
		[DispId(334)]
		bool OptimizeForWord97 { [DispId(334)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(334)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000221 RID: 545
		[DispId(335)]
		bool VBASigned { [DispId(335)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000222 RID: 546
		[DispId(444)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Background, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Append, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Range, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object OutputFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Item, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pages, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PageType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ActivePrinterMacGX, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ManualDuplexPrint, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperWidth, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PrintZoomPaperHeight);

		// Token: 0x06000223 RID: 547
		[DispId(445)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void sblt([MarshalAs(UnmanagedType.BStr)] [In] string s);
	}
}
