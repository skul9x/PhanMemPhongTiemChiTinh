using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000100 RID: 256
	[Guid("00020846-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IRange : IEnumerable
	{
		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060004D1 RID: 1233
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060004D2 RID: 1234
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060004D3 RID: 1235
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060004D4 RID: 1236
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Activate();

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060004D5 RID: 1237
		// (set) Token: 0x060004D6 RID: 1238
		[DispId(1063)]
		object AddIndent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060004D7 RID: 1239
		[DispId(236)]
		string Address { [LCIDConversion(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060004D8 RID: 1240
		[DispId(437)]
		string AddressLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060004D9 RID: 1241
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AdvancedFilter([In] XlFilterAction Action, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CriteriaRange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CopyToRange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Unique);

		// Token: 0x060004DA RID: 1242
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyNames([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Names, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreRelativeAbsolute, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UseRowColumnNames, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OmitColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OmitRow, [In] XlApplyNamesOrder Order = XlApplyNamesOrder.xlRowThenColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AppendLast);

		// Token: 0x060004DB RID: 1243
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ApplyOutlineStyles();

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060004DC RID: 1244
		[DispId(568)]
		Areas Areas { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004DD RID: 1245
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string AutoComplete([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x060004DE RID: 1246
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoFill([MarshalAs(UnmanagedType.Interface)] [In] Range Destination, [In] XlAutoFillType Type = XlAutoFillType.xlFillDefault);

		// Token: 0x060004DF RID: 1247
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoFilter([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Field, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Criteria1, [In] XlAutoFilterOperator Operator = XlAutoFilterOperator.xlAnd, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Criteria2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object VisibleDropDown);

		// Token: 0x060004E0 RID: 1248
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoFit();

		// Token: 0x060004E1 RID: 1249
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoFormat([In] XlRangeAutoFormat Format = XlRangeAutoFormat.xlRangeAutoFormatClassic1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Number, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Font, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Alignment, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Border, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Pattern, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Width);

		// Token: 0x060004E2 RID: 1250
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object AutoOutline();

		// Token: 0x060004E3 RID: 1251
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object BorderAround([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LineStyle, [In] XlBorderWeight Weight = XlBorderWeight.xlThin, [In] XlColorIndex ColorIndex = XlColorIndex.xlColorIndexAutomatic, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Color);

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060004E4 RID: 1252
		[DispId(435)]
		Borders Borders { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004E5 RID: 1253
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Calculate();

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060004E6 RID: 1254
		[DispId(238)]
		Range Cells { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060004E7 RID: 1255
		[DispId(603)]
		Characters Characters { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004E8 RID: 1256
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x060004E9 RID: 1257
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Clear();

		// Token: 0x060004EA RID: 1258
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearContents();

		// Token: 0x060004EB RID: 1259
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearFormats();

		// Token: 0x060004EC RID: 1260
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearNotes();

		// Token: 0x060004ED RID: 1261
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ClearOutline();

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060004EE RID: 1262
		[DispId(240)]
		int Column { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060004EF RID: 1263
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range ColumnDifferences([MarshalAs(UnmanagedType.Struct)] [In] object Comparison);

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060004F0 RID: 1264
		[DispId(241)]
		Range Columns { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060004F1 RID: 1265
		// (set) Token: 0x060004F2 RID: 1266
		[DispId(242)]
		object ColumnWidth { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060004F3 RID: 1267
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Consolidate([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Sources, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Function, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TopRow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LeftColumn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateLinks);

		// Token: 0x060004F4 RID: 1268
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x060004F5 RID: 1269
		[MethodImpl(MethodImplOptions.InternalCall)]
		int CopyFromRecordset([MarshalAs(UnmanagedType.IUnknown)] [In] object Data, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MaxRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MaxColumns);

		// Token: 0x060004F6 RID: 1270
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CopyPicture([In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [In] XlCopyPictureFormat Format = XlCopyPictureFormat.xlPicture);

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060004F7 RID: 1271
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060004F8 RID: 1272
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CreateNames([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Bottom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Right);

		// Token: 0x060004F9 RID: 1273
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CreatePublisher([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Edition, [In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsPICT, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsBIFF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsRTF, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ContainsVALU);

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060004FA RID: 1274
		[DispId(501)]
		Range CurrentArray { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060004FB RID: 1275
		[DispId(243)]
		Range CurrentRegion { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060004FC RID: 1276
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Cut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x060004FD RID: 1277
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object DataSeries([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Rowcol, [In] XlDataSeriesType Type = XlDataSeriesType.xlDataSeriesLinear, [In] XlDataSeriesDate Date = XlDataSeriesDate.xlDay, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Step, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Stop, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Trend);

		// Token: 0x170001FA RID: 506
		[DispId(0)]
		[IndexerName("_Default")]
		object this[[MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnIndex]
		{
			[TypeLibFunc(1024)]
			[LCIDConversion(2)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Struct)]
			get;
			[TypeLibFunc(1024)]
			[LCIDConversion(2)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[param: MarshalAs(UnmanagedType.Struct)]
			[param: In]
			[param: Optional]
			set;
		}

		// Token: 0x06000500 RID: 1280
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Shift);

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000501 RID: 1281
		[DispId(543)]
		Range Dependents { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000502 RID: 1282
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object DialogBox();

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000503 RID: 1283
		[DispId(545)]
		Range DirectDependents { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000504 RID: 1284
		[DispId(546)]
		Range DirectPrecedents { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000505 RID: 1285
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object EditionOptions([In] XlEditionType Type, [In] XlEditionOptionsOption Option, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reference, [In] XlPictureAppearance Appearance = XlPictureAppearance.xlScreen, [In] XlPictureAppearance ChartSize = XlPictureAppearance.xlScreen, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format);

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000506 RID: 1286
		[DispId(500)]
		Range End { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000507 RID: 1287
		[DispId(246)]
		Range EntireColumn { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000508 RID: 1288
		[DispId(247)]
		Range EntireRow { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000509 RID: 1289
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FillDown();

		// Token: 0x0600050A RID: 1290
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FillLeft();

		// Token: 0x0600050B RID: 1291
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FillRight();

		// Token: 0x0600050C RID: 1292
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FillUp();

		// Token: 0x0600050D RID: 1293
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Find([MarshalAs(UnmanagedType.Struct)] [In] object What, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LookIn, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LookAt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SearchOrder, [In] XlSearchDirection SearchDirection = XlSearchDirection.xlNext, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchCase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchByte, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SearchFormat);

		// Token: 0x0600050E RID: 1294
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range FindNext([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x0600050F RID: 1295
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range FindPrevious([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000510 RID: 1296
		[DispId(146)]
		Font Font { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000511 RID: 1297
		// (set) Token: 0x06000512 RID: 1298
		[DispId(261)]
		object Formula { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000513 RID: 1299
		// (set) Token: 0x06000514 RID: 1300
		[DispId(586)]
		object FormulaArray { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000515 RID: 1301
		// (set) Token: 0x06000516 RID: 1302
		[DispId(1380)]
		XlFormulaLabel FormulaLabel { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000517 RID: 1303
		// (set) Token: 0x06000518 RID: 1304
		[DispId(262)]
		object FormulaHidden { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000519 RID: 1305
		// (set) Token: 0x0600051A RID: 1306
		[DispId(263)]
		object FormulaLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x0600051B RID: 1307
		// (set) Token: 0x0600051C RID: 1308
		[DispId(264)]
		object FormulaR1C1 { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x0600051D RID: 1309
		// (set) Token: 0x0600051E RID: 1310
		[DispId(265)]
		object FormulaR1C1Local { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x0600051F RID: 1311
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object FunctionWizard();

		// Token: 0x06000520 RID: 1312
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool GoalSeek([MarshalAs(UnmanagedType.Struct)] [In] object Goal, [MarshalAs(UnmanagedType.Interface)] [In] Range ChangingCell);

		// Token: 0x06000521 RID: 1313
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Group([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object End, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object By, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Periods);

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000522 RID: 1314
		[DispId(266)]
		object HasArray { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000523 RID: 1315
		[DispId(267)]
		object HasFormula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000524 RID: 1316
		[DispId(123)]
		object Height { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000525 RID: 1317
		// (set) Token: 0x06000526 RID: 1318
		[DispId(268)]
		object Hidden { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000527 RID: 1319
		// (set) Token: 0x06000528 RID: 1320
		[DispId(136)]
		object HorizontalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000529 RID: 1321
		// (set) Token: 0x0600052A RID: 1322
		[DispId(201)]
		object IndentLevel { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x0600052B RID: 1323
		[MethodImpl(MethodImplOptions.InternalCall)]
		void InsertIndent([In] int InsertAmount);

		// Token: 0x0600052C RID: 1324
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Insert([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Shift, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CopyOrigin);

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x0600052D RID: 1325
		[DispId(129)]
		Interior Interior { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600052E RID: 1326
		// (set) Token: 0x0600052F RID: 1327
		[DispId(170)]
		object Item { [LCIDConversion(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x06000530 RID: 1328
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Justify();

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000531 RID: 1329
		[DispId(127)]
		object Left { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000532 RID: 1330
		[DispId(1187)]
		int ListHeaderRows { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000533 RID: 1331
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ListNames();

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000534 RID: 1332
		[DispId(691)]
		XlLocationInTable LocationInTable { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000535 RID: 1333
		// (set) Token: 0x06000536 RID: 1334
		[DispId(269)]
		object Locked { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000537 RID: 1335
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Merge([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Across);

		// Token: 0x06000538 RID: 1336
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UnMerge();

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000539 RID: 1337
		[DispId(1385)]
		Range MergeArea { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600053A RID: 1338
		// (set) Token: 0x0600053B RID: 1339
		[DispId(208)]
		object MergeCells { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600053C RID: 1340
		// (set) Token: 0x0600053D RID: 1341
		[DispId(110)]
		object Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x0600053E RID: 1342
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object NavigateArrow([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TowardPrecedent, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ArrowNumber, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LinkNumber);

		// Token: 0x0600053F RID: 1343
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000540 RID: 1344
		[DispId(502)]
		Range Next { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000541 RID: 1345
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string NoteText([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Text, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Start, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Length);

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000542 RID: 1346
		// (set) Token: 0x06000543 RID: 1347
		[DispId(193)]
		object NumberFormat { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000544 RID: 1348
		// (set) Token: 0x06000545 RID: 1349
		[DispId(1097)]
		object NumberFormatLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000546 RID: 1350
		[DispId(254)]
		Range Offset { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000547 RID: 1351
		// (set) Token: 0x06000548 RID: 1352
		[DispId(134)]
		object Orientation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000549 RID: 1353
		// (set) Token: 0x0600054A RID: 1354
		[DispId(271)]
		object OutlineLevel { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600054B RID: 1355
		// (set) Token: 0x0600054C RID: 1356
		[DispId(255)]
		int PageBreak { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600054D RID: 1357
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Parse([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ParseLine, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x0600054E RID: 1358
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _PasteSpecial([In] XlPasteType Paste = XlPasteType.xlPasteAll, [In] XlPasteSpecialOperation Operation = XlPasteSpecialOperation.xlPasteSpecialOperationNone, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SkipBlanks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Transpose);

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600054F RID: 1359
		[DispId(731)]
		PivotField PivotField { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000550 RID: 1360
		[DispId(740)]
		PivotItem PivotItem { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000551 RID: 1361
		[DispId(716)]
		PivotTable PivotTable { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000552 RID: 1362
		[DispId(544)]
		Range Precedents { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000553 RID: 1363
		[DispId(504)]
		object PrefixCharacter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000554 RID: 1364
		[DispId(503)]
		Range Previous { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000555 RID: 1365
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x06000556 RID: 1366
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000557 RID: 1367
		[DispId(1386)]
		QueryTable QueryTable { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000558 RID: 1368
		[DispId(197)]
		Range Range { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000559 RID: 1369
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object RemoveSubtotal();

		// Token: 0x0600055A RID: 1370
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Replace([MarshalAs(UnmanagedType.Struct)] [In] object What, [MarshalAs(UnmanagedType.Struct)] [In] object Replacement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LookAt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SearchOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchCase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchByte, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SearchFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReplaceFormat);

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600055B RID: 1371
		[DispId(256)]
		Range Resize { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600055C RID: 1372
		[DispId(257)]
		int Row { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600055D RID: 1373
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range RowDifferences([MarshalAs(UnmanagedType.Struct)] [In] object Comparison);

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600055E RID: 1374
		// (set) Token: 0x0600055F RID: 1375
		[DispId(272)]
		object RowHeight { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000560 RID: 1376
		[DispId(258)]
		Range Rows { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000561 RID: 1377
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Run([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x06000562 RID: 1378
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x06000563 RID: 1379
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Show();

		// Token: 0x06000564 RID: 1380
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowDependents([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Remove);

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000565 RID: 1381
		// (set) Token: 0x06000566 RID: 1382
		[DispId(585)]
		object ShowDetail { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000567 RID: 1383
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowErrors();

		// Token: 0x06000568 RID: 1384
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ShowPrecedents([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Remove);

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000569 RID: 1385
		// (set) Token: 0x0600056A RID: 1386
		[DispId(209)]
		object ShrinkToFit { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x0600056B RID: 1387
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Sort([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key1, [In] XlSortOrder Order1 = XlSortOrder.xlAscending, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [In] XlSortOrder Order2 = XlSortOrder.xlAscending, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key3, [In] XlSortOrder Order3 = XlSortOrder.xlAscending, [In] XlYesNoGuess Header = XlYesNoGuess.xlNo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OrderCustom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchCase, [In] XlSortOrientation Orientation = XlSortOrientation.xlSortRows, [In] XlSortMethod SortMethod = XlSortMethod.xlPinYin, [In] XlSortDataOption DataOption1 = XlSortDataOption.xlSortNormal, [In] XlSortDataOption DataOption2 = XlSortDataOption.xlSortNormal, [In] XlSortDataOption DataOption3 = XlSortDataOption.xlSortNormal);

		// Token: 0x0600056C RID: 1388
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SortSpecial([In] XlSortMethod SortMethod = XlSortMethod.xlPinYin, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key1, [In] XlSortOrder Order1 = XlSortOrder.xlAscending, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key2, [In] XlSortOrder Order2 = XlSortOrder.xlAscending, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Key3, [In] XlSortOrder Order3 = XlSortOrder.xlAscending, [In] XlYesNoGuess Header = XlYesNoGuess.xlNo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OrderCustom, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MatchCase, [In] XlSortOrientation Orientation = XlSortOrientation.xlSortRows, [In] XlSortDataOption DataOption1 = XlSortDataOption.xlSortNormal, [In] XlSortDataOption DataOption2 = XlSortDataOption.xlSortNormal, [In] XlSortDataOption DataOption3 = XlSortDataOption.xlSortNormal);

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x0600056D RID: 1389
		[DispId(916)]
		SoundNote SoundNote { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600056E RID: 1390
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range SpecialCells([In] XlCellType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Value);

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600056F RID: 1391
		// (set) Token: 0x06000570 RID: 1392
		[DispId(260)]
		object Style { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000571 RID: 1393
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SubscribeTo([MarshalAs(UnmanagedType.BStr)] [In] string Edition, [In] XlSubscribeToFormat Format = XlSubscribeToFormat.xlSubscribeToText);

		// Token: 0x06000572 RID: 1394
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Subtotal([In] int GroupBy, [In] XlConsolidationFunction Function, [MarshalAs(UnmanagedType.Struct)] [In] object TotalList, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageBreaks, [In] XlSummaryRow SummaryBelowData = XlSummaryRow.xlSummaryBelow);

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000573 RID: 1395
		[DispId(273)]
		object Summary { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06000574 RID: 1396
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Table([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowInput, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnInput);

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000575 RID: 1397
		[DispId(138)]
		object Text { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06000576 RID: 1398
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object TextToColumns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination, [In] XlTextParsingType DataType = XlTextParsingType.xlDelimited, [In] XlTextQualifier TextQualifier = XlTextQualifier.xlTextQualifierDoubleQuote, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ConsecutiveDelimiter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Tab, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Semicolon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Comma, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Space, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Other, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OtherChar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FieldInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DecimalSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ThousandsSeparator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TrailingMinusNumbers);

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000577 RID: 1399
		[DispId(126)]
		object Top { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06000578 RID: 1400
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Ungroup();

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000579 RID: 1401
		// (set) Token: 0x0600057A RID: 1402
		[DispId(274)]
		object UseStandardHeight { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x0600057B RID: 1403
		// (set) Token: 0x0600057C RID: 1404
		[DispId(275)]
		object UseStandardWidth { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x0600057D RID: 1405
		[DispId(1387)]
		Validation Validation { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600057E RID: 1406
		// (set) Token: 0x0600057F RID: 1407
		[DispId(6)]
		object Value { [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000580 RID: 1408
		// (set) Token: 0x06000581 RID: 1409
		[DispId(1388)]
		object Value2 { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000582 RID: 1410
		// (set) Token: 0x06000583 RID: 1411
		[DispId(137)]
		object VerticalAlignment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000584 RID: 1412
		[DispId(122)]
		object Width { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000585 RID: 1413
		[DispId(348)]
		Worksheet Worksheet { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000586 RID: 1414
		// (set) Token: 0x06000587 RID: 1415
		[DispId(276)]
		object WrapText { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x06000588 RID: 1416
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Comment AddComment([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Text);

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000589 RID: 1417
		[DispId(910)]
		Comment Comment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600058A RID: 1418
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearComments();

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x0600058B RID: 1419
		[DispId(1391)]
		Phonetic Phonetic { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x0600058C RID: 1420
		[DispId(1392)]
		FormatConditions FormatConditions { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x0600058D RID: 1421
		// (set) Token: 0x0600058E RID: 1422
		[DispId(975)]
		int ReadingOrder { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600058F RID: 1423
		[DispId(1393)]
		Hyperlinks Hyperlinks { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000590 RID: 1424
		[DispId(1811)]
		Phonetics Phonetics { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000591 RID: 1425
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPhonetic();

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000592 RID: 1426
		// (set) Token: 0x06000593 RID: 1427
		[DispId(1813)]
		string ID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000594 RID: 1428
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000595 RID: 1429
		[DispId(2013)]
		PivotCell PivotCell { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000596 RID: 1430
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Dirty();

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000597 RID: 1431
		[DispId(2015)]
		Errors Errors { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000598 RID: 1432
		[DispId(2016)]
		SmartTags SmartTags { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000599 RID: 1433
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Speak([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpeakDirection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpeakFormulas);

		// Token: 0x0600059A RID: 1434
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PasteSpecial([In] XlPasteType Paste = XlPasteType.xlPasteAll, [In] XlPasteSpecialOperation Operation = XlPasteSpecialOperation.xlPasteSpecialOperationNone, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SkipBlanks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Transpose);

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600059B RID: 1435
		[DispId(2020)]
		bool AllowEdit { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600059C RID: 1436
		[DispId(2257)]
		ListObject ListObject { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600059D RID: 1437
		[DispId(2258)]
		XPath XPath { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x0600059E RID: 1438
		[DispId(2491)]
		Actions ServerActions { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600059F RID: 1439
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RemoveDuplicates([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Columns, [In] XlYesNoGuess Header = XlYesNoGuess.xlNo);

		// Token: 0x060005A0 RID: 1440
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object PrintOutEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060005A1 RID: 1441
		[DispId(2123)]
		string MDX { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060005A2 RID: 1442
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExportAsFixedFormat([In] XlFixedFormatType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Quality, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeDocProperties, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnorePrintAreas, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OpenAfterPublish, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FixedFormatExtClassPtr);

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060005A3 RID: 1443
		[DispId(2499)]
		object CountLarge { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x060005A4 RID: 1444
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object CalculateRowMajorOrder();
	}
}
