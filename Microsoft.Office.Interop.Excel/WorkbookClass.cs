using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;
using Microsoft.Vbe.Interop;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200037A RID: 890
	[ClassInterface(0)]
	[Guid("00020819-0000-0000-C000-000000000046")]
	[ComSourceInterfaces("Microsoft.Office.Interop.Excel.WorkbookEvents\0\0")]
	[TypeLibType(2)]
	[ComImport]
	public class WorkbookClass : _Workbook, Workbook, WorkbookEvents_Event
	{
		// Token: 0x0600461B RID: 17947
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern WorkbookClass();

		// Token: 0x1700232B RID: 9003
		// (get) Token: 0x0600461C RID: 17948
		[DispId(148)]
		public virtual extern Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700232C RID: 9004
		// (get) Token: 0x0600461D RID: 17949
		[DispId(149)]
		public virtual extern XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700232D RID: 9005
		// (get) Token: 0x0600461E RID: 17950
		[DispId(150)]
		public virtual extern object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700232E RID: 9006
		// (get) Token: 0x0600461F RID: 17951
		// (set) Token: 0x06004620 RID: 17952
		[DispId(1441)]
		public virtual extern bool AcceptLabelsInFormulas { [TypeLibFunc(64)] [DispId(1441)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1441)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004621 RID: 17953
		[DispId(304)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Activate();

		// Token: 0x1700232F RID: 9007
		// (get) Token: 0x06004622 RID: 17954
		[DispId(183)]
		public virtual extern Chart ActiveChart { [DispId(183)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002330 RID: 9008
		// (get) Token: 0x06004623 RID: 17955
		[DispId(307)]
		public virtual extern object ActiveSheet { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002331 RID: 9009
		// (get) Token: 0x06004624 RID: 17956
		// (set) Token: 0x06004625 RID: 17957
		[DispId(574)]
		public virtual extern string Author { [LCIDConversion(0)] [DispId(574)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(574)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002332 RID: 9010
		// (get) Token: 0x06004626 RID: 17958
		// (set) Token: 0x06004627 RID: 17959
		[DispId(1442)]
		public virtual extern int AutoUpdateFrequency { [DispId(1442)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1442)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002333 RID: 9011
		// (get) Token: 0x06004628 RID: 17960
		// (set) Token: 0x06004629 RID: 17961
		[DispId(1443)]
		public virtual extern bool AutoUpdateSaveChanges { [DispId(1443)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1443)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002334 RID: 9012
		// (get) Token: 0x0600462A RID: 17962
		// (set) Token: 0x0600462B RID: 17963
		[DispId(1444)]
		public virtual extern int ChangeHistoryDuration { [DispId(1444)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1444)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002335 RID: 9013
		// (get) Token: 0x0600462C RID: 17964
		[DispId(1176)]
		public virtual extern object BuiltinDocumentProperties { [DispId(1176)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600462D RID: 17965
		[LCIDConversion(3)]
		[DispId(989)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ChangeFileAccess([In] XlFileAccess Mode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WritePassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Notify);

		// Token: 0x0600462E RID: 17966
		[DispId(802)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ChangeLink([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.BStr)] [In] string NewName, [In] XlLinkType Type = XlLinkType.xlLinkTypeExcelLinks);

		// Token: 0x17002336 RID: 9014
		// (get) Token: 0x0600462F RID: 17967
		[DispId(121)]
		public virtual extern Sheets Charts { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004630 RID: 17968
		[LCIDConversion(3)]
		[DispId(277)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Close([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RouteWorkbook);

		// Token: 0x17002337 RID: 9015
		// (get) Token: 0x06004631 RID: 17969
		[DispId(1373)]
		public virtual extern string CodeName { [DispId(1373)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17002338 RID: 9016
		// (get) Token: 0x06004632 RID: 17970
		// (set) Token: 0x06004633 RID: 17971
		[DispId(-2147418112)]
		public virtual extern string _CodeName { [TypeLibFunc(1024)] [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002339 RID: 9017
		// (get) Token: 0x06004634 RID: 17972
		// (set) Token: 0x06004635 RID: 17973
		[DispId(286)]
		public virtual extern object Colors { [LCIDConversion(1)] [DispId(286)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(286)] [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] [param: Optional] set; }

		// Token: 0x1700233A RID: 9018
		// (get) Token: 0x06004636 RID: 17974
		[DispId(1439)]
		public virtual extern CommandBars CommandBars { [DispId(1439)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700233B RID: 9019
		// (get) Token: 0x06004637 RID: 17975
		// (set) Token: 0x06004638 RID: 17976
		[DispId(575)]
		public virtual extern string Comments { [TypeLibFunc(64)] [DispId(575)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(575)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700233C RID: 9020
		// (get) Token: 0x06004639 RID: 17977
		// (set) Token: 0x0600463A RID: 17978
		[DispId(1175)]
		public virtual extern XlSaveConflictResolution ConflictResolution { [DispId(1175)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1175)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700233D RID: 9021
		// (get) Token: 0x0600463B RID: 17979
		[DispId(1190)]
		public virtual extern object Container { [DispId(1190)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700233E RID: 9022
		// (get) Token: 0x0600463C RID: 17980
		[DispId(287)]
		public virtual extern bool CreateBackup { [DispId(287)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700233F RID: 9023
		// (get) Token: 0x0600463D RID: 17981
		[DispId(1177)]
		public virtual extern object CustomDocumentProperties { [DispId(1177)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002340 RID: 9024
		// (get) Token: 0x0600463E RID: 17982
		// (set) Token: 0x0600463F RID: 17983
		[DispId(403)]
		public virtual extern bool Date1904 { [LCIDConversion(0)] [DispId(403)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(403)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004640 RID: 17984
		[LCIDConversion(1)]
		[DispId(397)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DeleteNumberFormat([MarshalAs(UnmanagedType.BStr)] [In] string NumberFormat);

		// Token: 0x17002341 RID: 9025
		// (get) Token: 0x06004641 RID: 17985
		[DispId(764)]
		public virtual extern Sheets DialogSheets { [DispId(764)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002342 RID: 9026
		// (get) Token: 0x06004642 RID: 17986
		// (set) Token: 0x06004643 RID: 17987
		[DispId(404)]
		public virtual extern XlDisplayDrawingObjects DisplayDrawingObjects { [LCIDConversion(0)] [DispId(404)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(404)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004644 RID: 17988
		[LCIDConversion(0)]
		[DispId(1168)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool ExclusiveAccess();

		// Token: 0x17002343 RID: 9027
		// (get) Token: 0x06004645 RID: 17989
		[DispId(288)]
		public virtual extern XlFileFormat FileFormat { [DispId(288)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06004646 RID: 17990
		[DispId(973)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ForwardMailer();

		// Token: 0x17002344 RID: 9028
		// (get) Token: 0x06004647 RID: 17991
		[DispId(289)]
		public virtual extern string FullName { [LCIDConversion(0)] [DispId(289)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17002345 RID: 9029
		// (get) Token: 0x06004648 RID: 17992
		// (set) Token: 0x06004649 RID: 17993
		[DispId(976)]
		public virtual extern bool HasMailer { [LCIDConversion(0)] [DispId(976)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(976)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002346 RID: 9030
		// (get) Token: 0x0600464A RID: 17994
		[DispId(290)]
		public virtual extern bool HasPassword { [DispId(290)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002347 RID: 9031
		// (get) Token: 0x0600464B RID: 17995
		// (set) Token: 0x0600464C RID: 17996
		[DispId(950)]
		public virtual extern bool HasRoutingSlip { [LCIDConversion(0)] [DispId(950)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(950)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002348 RID: 9032
		// (get) Token: 0x0600464D RID: 17997
		// (set) Token: 0x0600464E RID: 17998
		[DispId(1445)]
		public virtual extern bool IsAddin { [DispId(1445)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1445)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002349 RID: 9033
		// (get) Token: 0x0600464F RID: 17999
		// (set) Token: 0x06004650 RID: 18000
		[DispId(577)]
		public virtual extern string Keywords { [TypeLibFunc(64)] [DispId(577)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(577)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06004651 RID: 18001
		[DispId(807)]
		[LCIDConversion(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object LinkInfo([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] XlLinkInfo LinkInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EditionRef);

		// Token: 0x06004652 RID: 18002
		[LCIDConversion(1)]
		[DispId(808)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object LinkSources([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x1700234A RID: 9034
		// (get) Token: 0x06004653 RID: 18003
		[DispId(979)]
		public virtual extern Mailer Mailer { [DispId(979)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004654 RID: 18004
		[DispId(1446)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void MergeWorkbook([MarshalAs(UnmanagedType.Struct)] [In] object Filename);

		// Token: 0x1700234B RID: 9035
		// (get) Token: 0x06004655 RID: 18005
		[DispId(582)]
		public virtual extern Sheets Modules { [DispId(582)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700234C RID: 9036
		// (get) Token: 0x06004656 RID: 18006
		[DispId(1169)]
		public virtual extern bool MultiUserEditing { [LCIDConversion(0)] [DispId(1169)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700234D RID: 9037
		// (get) Token: 0x06004657 RID: 18007
		[DispId(110)]
		public virtual extern string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700234E RID: 9038
		// (get) Token: 0x06004658 RID: 18008
		[DispId(442)]
		public virtual extern Names Names { [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004659 RID: 18009
		[LCIDConversion(0)]
		[DispId(280)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Window NewWindow();

		// Token: 0x1700234F RID: 9039
		// (get) Token: 0x0600465A RID: 18010
		// (set) Token: 0x0600465B RID: 18011
		[DispId(1178)]
		public virtual extern string OnSave { [DispId(1178)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(1178)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002350 RID: 9040
		// (get) Token: 0x0600465C RID: 18012
		// (set) Token: 0x0600465D RID: 18013
		[DispId(1031)]
		public virtual extern string OnSheetActivate { [LCIDConversion(0)] [DispId(1031)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1031)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002351 RID: 9041
		// (get) Token: 0x0600465E RID: 18014
		// (set) Token: 0x0600465F RID: 18015
		[DispId(1081)]
		public virtual extern string OnSheetDeactivate { [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(1081)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(1081)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06004660 RID: 18016
		[DispId(803)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OpenLinks([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x17002352 RID: 9042
		// (get) Token: 0x06004661 RID: 18017
		[DispId(291)]
		public virtual extern string Path { [DispId(291)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17002353 RID: 9043
		// (get) Token: 0x06004662 RID: 18018
		// (set) Token: 0x06004663 RID: 18019
		[DispId(1447)]
		public virtual extern bool PersonalViewListSettings { [DispId(1447)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1447)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002354 RID: 9044
		// (get) Token: 0x06004664 RID: 18020
		// (set) Token: 0x06004665 RID: 18021
		[DispId(1448)]
		public virtual extern bool PersonalViewPrintSettings { [DispId(1448)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1448)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004666 RID: 18022
		[DispId(1449)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern PivotCaches PivotCaches();

		// Token: 0x06004667 RID: 18023
		[DispId(1166)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Post([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DestName);

		// Token: 0x17002355 RID: 9045
		// (get) Token: 0x06004668 RID: 18024
		// (set) Token: 0x06004669 RID: 18025
		[DispId(405)]
		public virtual extern bool PrecisionAsDisplayed { [LCIDConversion(0)] [DispId(405)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(405)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600466A RID: 18026
		[LCIDConversion(7)]
		[DispId(905)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x0600466B RID: 18027
		[LCIDConversion(1)]
		[DispId(281)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x0600466C RID: 18028
		[DispId(282)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Structure, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Windows);

		// Token: 0x0600466D RID: 18029
		[DispId(1450)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ProtectSharing([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SharingPassword);

		// Token: 0x17002356 RID: 9046
		// (get) Token: 0x0600466E RID: 18030
		[DispId(588)]
		public virtual extern bool ProtectStructure { [DispId(588)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002357 RID: 9047
		// (get) Token: 0x0600466F RID: 18031
		[DispId(295)]
		public virtual extern bool ProtectWindows { [DispId(295)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002358 RID: 9048
		// (get) Token: 0x06004670 RID: 18032
		[DispId(296)]
		public virtual extern bool ReadOnly { [DispId(296)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002359 RID: 9049
		// (get) Token: 0x06004671 RID: 18033
		[DispId(297)]
		public virtual extern bool _ReadOnlyRecommended { [LCIDConversion(0)] [DispId(297)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06004672 RID: 18034
		[DispId(1452)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RefreshAll();

		// Token: 0x06004673 RID: 18035
		[LCIDConversion(0)]
		[DispId(977)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Reply();

		// Token: 0x06004674 RID: 18036
		[DispId(978)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReplyAll();

		// Token: 0x06004675 RID: 18037
		[DispId(1453)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveUser([In] int Index);

		// Token: 0x1700235A RID: 9050
		// (get) Token: 0x06004676 RID: 18038
		[DispId(1172)]
		public virtual extern int RevisionNumber { [DispId(1172)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06004677 RID: 18039
		[LCIDConversion(0)]
		[TypeLibFunc(64)]
		[DispId(946)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Route();

		// Token: 0x1700235B RID: 9051
		// (get) Token: 0x06004678 RID: 18040
		[DispId(951)]
		public virtual extern bool Routed { [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(951)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700235C RID: 9052
		// (get) Token: 0x06004679 RID: 18041
		[DispId(949)]
		public virtual extern RoutingSlip RoutingSlip { [DispId(949)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600467A RID: 18042
		[DispId(634)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RunAutoMacros([In] XlRunAutoMacro Which);

		// Token: 0x0600467B RID: 18043
		[DispId(283)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Save();

		// Token: 0x0600467C RID: 18044
		[LCIDConversion(11)]
		[TypeLibFunc(1088)]
		[DispId(284)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SaveAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [In] XlSaveAsAccessMode AccessMode = XlSaveAsAccessMode.xlNoChange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ConflictResolution, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x0600467D RID: 18045
		[DispId(175)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveCopyAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename);

		// Token: 0x1700235D RID: 9053
		// (get) Token: 0x0600467E RID: 18046
		// (set) Token: 0x0600467F RID: 18047
		[DispId(298)]
		public virtual extern bool Saved { [LCIDConversion(0)] [DispId(298)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(298)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700235E RID: 9054
		// (get) Token: 0x06004680 RID: 18048
		// (set) Token: 0x06004681 RID: 18049
		[DispId(406)]
		public virtual extern bool SaveLinkValues { [LCIDConversion(0)] [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(406)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004682 RID: 18050
		[DispId(947)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendMail([MarshalAs(UnmanagedType.Struct)] [In] object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReturnReceipt);

		// Token: 0x06004683 RID: 18051
		[DispId(980)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendMailer([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [In] XlPriority Priority = XlPriority.xlPriorityNormal);

		// Token: 0x06004684 RID: 18052
		[DispId(809)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetLinkOnData([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Procedure);

		// Token: 0x1700235F RID: 9055
		// (get) Token: 0x06004685 RID: 18053
		[DispId(485)]
		public virtual extern Sheets Sheets { [DispId(485)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002360 RID: 9056
		// (get) Token: 0x06004686 RID: 18054
		// (set) Token: 0x06004687 RID: 18055
		[DispId(1171)]
		public virtual extern bool ShowConflictHistory { [DispId(1171)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1171)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002361 RID: 9057
		// (get) Token: 0x06004688 RID: 18056
		[DispId(493)]
		public virtual extern Styles Styles { [DispId(493)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002362 RID: 9058
		// (get) Token: 0x06004689 RID: 18057
		// (set) Token: 0x0600468A RID: 18058
		[DispId(953)]
		public virtual extern string Subject { [LCIDConversion(0)] [DispId(953)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(953)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002363 RID: 9059
		// (get) Token: 0x0600468B RID: 18059
		// (set) Token: 0x0600468C RID: 18060
		[DispId(199)]
		public virtual extern string Title { [TypeLibFunc(64)] [DispId(199)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(199)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600468D RID: 18061
		[DispId(285)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x0600468E RID: 18062
		[DispId(1455)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UnprotectSharing([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SharingPassword);

		// Token: 0x0600468F RID: 18063
		[LCIDConversion(0)]
		[DispId(995)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateFromFile();

		// Token: 0x06004690 RID: 18064
		[DispId(804)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void UpdateLink([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x17002364 RID: 9060
		// (get) Token: 0x06004691 RID: 18065
		// (set) Token: 0x06004692 RID: 18066
		[DispId(411)]
		public virtual extern bool UpdateRemoteReferences { [DispId(411)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(411)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002365 RID: 9061
		// (get) Token: 0x06004693 RID: 18067
		// (set) Token: 0x06004694 RID: 18068
		[DispId(1210)]
		public virtual extern bool UserControl { [TypeLibFunc(64)] [DispId(1210)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1210)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002366 RID: 9062
		// (get) Token: 0x06004695 RID: 18069
		[DispId(1173)]
		public virtual extern object UserStatus { [DispId(1173)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17002367 RID: 9063
		// (get) Token: 0x06004696 RID: 18070
		[DispId(1456)]
		public virtual extern CustomViews CustomViews { [DispId(1456)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002368 RID: 9064
		// (get) Token: 0x06004697 RID: 18071
		[DispId(430)]
		public virtual extern Windows Windows { [DispId(430)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002369 RID: 9065
		// (get) Token: 0x06004698 RID: 18072
		[DispId(494)]
		public virtual extern Sheets Worksheets { [DispId(494)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700236A RID: 9066
		// (get) Token: 0x06004699 RID: 18073
		[DispId(299)]
		public virtual extern bool WriteReserved { [LCIDConversion(0)] [DispId(299)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700236B RID: 9067
		// (get) Token: 0x0600469A RID: 18074
		[DispId(300)]
		public virtual extern string WriteReservedBy { [LCIDConversion(0)] [DispId(300)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700236C RID: 9068
		// (get) Token: 0x0600469B RID: 18075
		[DispId(581)]
		public virtual extern Sheets Excel4IntlMacroSheets { [DispId(581)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700236D RID: 9069
		// (get) Token: 0x0600469C RID: 18076
		[DispId(579)]
		public virtual extern Sheets Excel4MacroSheets { [DispId(579)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700236E RID: 9070
		// (get) Token: 0x0600469D RID: 18077
		// (set) Token: 0x0600469E RID: 18078
		[DispId(1457)]
		public virtual extern bool TemplateRemoveExtData { [DispId(1457)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1457)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600469F RID: 18079
		[DispId(1458)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void HighlightChangesOptions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object When, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Where);

		// Token: 0x1700236F RID: 9071
		// (get) Token: 0x060046A0 RID: 18080
		// (set) Token: 0x060046A1 RID: 18081
		[DispId(1461)]
		public virtual extern bool HighlightChangesOnScreen { [DispId(1461)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1461)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002370 RID: 9072
		// (get) Token: 0x060046A2 RID: 18082
		// (set) Token: 0x060046A3 RID: 18083
		[DispId(1462)]
		public virtual extern bool KeepChangeHistory { [DispId(1462)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1462)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002371 RID: 9073
		// (get) Token: 0x060046A4 RID: 18084
		// (set) Token: 0x060046A5 RID: 18085
		[DispId(1463)]
		public virtual extern bool ListChangesOnNewSheet { [DispId(1463)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1463)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060046A6 RID: 18086
		[DispId(1464)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PurgeChangeHistoryNow([In] int Days, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SharingPassword);

		// Token: 0x060046A7 RID: 18087
		[DispId(1466)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AcceptAllChanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object When, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Where);

		// Token: 0x060046A8 RID: 18088
		[DispId(1467)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RejectAllChanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object When, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Who, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Where);

		// Token: 0x060046A9 RID: 18089
		[DispId(684)]
		[LCIDConversion(16)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PivotTableWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasAutoFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoPage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reserved, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OptimizeCache, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldWrapCount, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Connection);

		// Token: 0x060046AA RID: 18090
		[DispId(1468)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ResetColors();

		// Token: 0x17002372 RID: 9074
		// (get) Token: 0x060046AB RID: 18091
		[DispId(1469)]
		public virtual extern VBProject VBProject { [DispId(1469)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060046AC RID: 18092
		[DispId(1470)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void FollowHyperlink([MarshalAs(UnmanagedType.BStr)] [In] string Address, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SubAddress, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewWindow, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddHistory, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ExtraInfo, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Method, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HeaderInfo);

		// Token: 0x060046AD RID: 18093
		[DispId(1476)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddToFavorites();

		// Token: 0x17002373 RID: 9075
		// (get) Token: 0x060046AE RID: 18094
		[DispId(1769)]
		public virtual extern bool IsInplace { [DispId(1769)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060046AF RID: 18095
		[TypeLibFunc(1088)]
		[DispId(1772)]
		[LCIDConversion(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x060046B0 RID: 18096
		[DispId(1818)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void WebPagePreview();

		// Token: 0x17002374 RID: 9076
		// (get) Token: 0x060046B1 RID: 18097
		[DispId(1819)]
		public virtual extern PublishObjects PublishObjects { [DispId(1819)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002375 RID: 9077
		// (get) Token: 0x060046B2 RID: 18098
		[DispId(1820)]
		public virtual extern WebOptions WebOptions { [DispId(1820)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060046B3 RID: 18099
		[DispId(1821)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReloadAs([In] MsoEncoding Encoding);

		// Token: 0x17002376 RID: 9078
		// (get) Token: 0x060046B4 RID: 18100
		[DispId(1823)]
		public virtual extern HTMLProject HTMLProject { [TypeLibFunc(64)] [DispId(1823)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002377 RID: 9079
		// (get) Token: 0x060046B5 RID: 18101
		// (set) Token: 0x060046B6 RID: 18102
		[DispId(1824)]
		public virtual extern bool EnvelopeVisible { [DispId(1824)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1824)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002378 RID: 9080
		// (get) Token: 0x060046B7 RID: 18103
		[DispId(1806)]
		public virtual extern int CalculationVersion { [DispId(1806)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060046B8 RID: 18104
		[DispId(2044)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Dummy17([In] int calcid);

		// Token: 0x060046B9 RID: 18105
		[DispId(1826)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void sblt([MarshalAs(UnmanagedType.BStr)] [In] string s);

		// Token: 0x17002379 RID: 9081
		// (get) Token: 0x060046BA RID: 18106
		[DispId(1828)]
		public virtual extern bool VBASigned { [DispId(1828)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700237A RID: 9082
		// (get) Token: 0x060046BB RID: 18107
		// (set) Token: 0x060046BC RID: 18108
		[DispId(2046)]
		public virtual extern bool ShowPivotTableFieldList { [DispId(2046)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2046)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700237B RID: 9083
		// (get) Token: 0x060046BD RID: 18109
		// (set) Token: 0x060046BE RID: 18110
		[DispId(864)]
		public virtual extern XlUpdateLinks UpdateLinks { [DispId(864)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(864)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060046BF RID: 18111
		[DispId(2047)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BreakLink([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] XlLinkType Type);

		// Token: 0x060046C0 RID: 18112
		[DispId(2048)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Dummy16();

		// Token: 0x060046C1 RID: 18113
		[LCIDConversion(12)]
		[DispId(1925)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveAs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [In] XlSaveAsAccessMode AccessMode = XlSaveAsAccessMode.xlNoChange, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ConflictResolution, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local);

		// Token: 0x1700237C RID: 9084
		// (get) Token: 0x060046C2 RID: 18114
		// (set) Token: 0x060046C3 RID: 18115
		[DispId(2049)]
		public virtual extern bool EnableAutoRecover { [DispId(2049)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2049)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700237D RID: 9085
		// (get) Token: 0x060046C4 RID: 18116
		// (set) Token: 0x060046C5 RID: 18117
		[DispId(2050)]
		public virtual extern bool RemovePersonalInformation { [DispId(2050)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2050)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700237E RID: 9086
		// (get) Token: 0x060046C6 RID: 18118
		[DispId(1927)]
		public virtual extern string FullNameURLEncoded { [DispId(1927)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060046C7 RID: 18119
		[DispId(2051)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckIn([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Comments, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MakePublic);

		// Token: 0x060046C8 RID: 18120
		[DispId(2053)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool CanCheckIn();

		// Token: 0x060046C9 RID: 18121
		[DispId(2054)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendForReview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowMessage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeAttachment);

		// Token: 0x060046CA RID: 18122
		[DispId(2057)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ReplyWithChanges([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowMessage);

		// Token: 0x060046CB RID: 18123
		[DispId(2058)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void EndReview();

		// Token: 0x1700237F RID: 9087
		// (get) Token: 0x060046CC RID: 18124
		// (set) Token: 0x060046CD RID: 18125
		[DispId(429)]
		public virtual extern string Password { [DispId(429)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(429)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002380 RID: 9088
		// (get) Token: 0x060046CE RID: 18126
		// (set) Token: 0x060046CF RID: 18127
		[DispId(1128)]
		public virtual extern string WritePassword { [DispId(1128)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1128)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002381 RID: 9089
		// (get) Token: 0x060046D0 RID: 18128
		[DispId(2059)]
		public virtual extern string PasswordEncryptionProvider { [DispId(2059)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17002382 RID: 9090
		// (get) Token: 0x060046D1 RID: 18129
		[DispId(2060)]
		public virtual extern string PasswordEncryptionAlgorithm { [DispId(2060)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17002383 RID: 9091
		// (get) Token: 0x060046D2 RID: 18130
		[DispId(2061)]
		public virtual extern int PasswordEncryptionKeyLength { [DispId(2061)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060046D3 RID: 18131
		[DispId(2062)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetPasswordEncryptionOptions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PasswordEncryptionProvider, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PasswordEncryptionAlgorithm, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PasswordEncryptionKeyLength, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PasswordEncryptionFileProperties);

		// Token: 0x17002384 RID: 9092
		// (get) Token: 0x060046D4 RID: 18132
		[DispId(2063)]
		public virtual extern bool PasswordEncryptionFileProperties { [DispId(2063)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002385 RID: 9093
		// (get) Token: 0x060046D5 RID: 18133
		// (set) Token: 0x060046D6 RID: 18134
		[DispId(2005)]
		public virtual extern bool ReadOnlyRecommended { [DispId(2005)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2005)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060046D7 RID: 18135
		[DispId(2029)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Structure, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Windows);

		// Token: 0x17002386 RID: 9094
		// (get) Token: 0x060046D8 RID: 18136
		[DispId(2064)]
		public virtual extern SmartTagOptions SmartTagOptions { [DispId(2064)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060046D9 RID: 18137
		[DispId(2065)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RecheckSmartTags();

		// Token: 0x17002387 RID: 9095
		// (get) Token: 0x060046DA RID: 18138
		[DispId(2264)]
		public virtual extern Permission Permission { [DispId(2264)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002388 RID: 9096
		// (get) Token: 0x060046DB RID: 18139
		[DispId(2265)]
		public virtual extern SharedWorkspace SharedWorkspace { [DispId(2265)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002389 RID: 9097
		// (get) Token: 0x060046DC RID: 18140
		[DispId(2266)]
		public virtual extern Sync Sync { [DispId(2266)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060046DD RID: 18141
		[DispId(2267)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendFaxOverInternet([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Recipients, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Subject, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShowMessage);

		// Token: 0x1700238A RID: 9098
		// (get) Token: 0x060046DE RID: 18142
		[DispId(2268)]
		public virtual extern XmlNamespaces XmlNamespaces { [DispId(2268)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700238B RID: 9099
		// (get) Token: 0x060046DF RID: 18143
		[DispId(2269)]
		public virtual extern XmlMaps XmlMaps { [DispId(2269)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060046E0 RID: 18144
		[DispId(2270)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern XlXmlImportResult XmlImport([MarshalAs(UnmanagedType.BStr)] [In] string Url, [MarshalAs(UnmanagedType.Interface)] out XmlMap ImportMap, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x1700238C RID: 9100
		// (get) Token: 0x060046E1 RID: 18145
		[DispId(2273)]
		public virtual extern SmartDocument SmartDocument { [DispId(2273)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700238D RID: 9101
		// (get) Token: 0x060046E2 RID: 18146
		[DispId(2274)]
		public virtual extern DocumentLibraryVersions DocumentLibraryVersions { [DispId(2274)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700238E RID: 9102
		// (get) Token: 0x060046E3 RID: 18147
		// (set) Token: 0x060046E4 RID: 18148
		[DispId(2275)]
		public virtual extern bool InactiveListBorderVisible { [DispId(2275)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2275)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700238F RID: 9103
		// (get) Token: 0x060046E5 RID: 18149
		// (set) Token: 0x060046E6 RID: 18150
		[DispId(2276)]
		public virtual extern bool DisplayInkComments { [DispId(2276)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2276)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060046E7 RID: 18151
		[DispId(2277)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern XlXmlImportResult XmlImportXml([MarshalAs(UnmanagedType.BStr)] [In] string Data, [MarshalAs(UnmanagedType.Interface)] out XmlMap ImportMap, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Overwrite, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination);

		// Token: 0x060046E8 RID: 18152
		[DispId(2278)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveAsXMLData([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Interface)] [In] XmlMap Map);

		// Token: 0x060046E9 RID: 18153
		[DispId(2279)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ToggleFormsDesign();

		// Token: 0x17002390 RID: 9104
		// (get) Token: 0x060046EA RID: 18154
		[DispId(2512)]
		public virtual extern MetaProperties ContentTypeProperties { [DispId(2512)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002391 RID: 9105
		// (get) Token: 0x060046EB RID: 18155
		[DispId(2513)]
		public virtual extern Connections Connections { [DispId(2513)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060046EC RID: 18156
		[DispId(2514)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RemoveDocumentInformation([In] XlRemoveDocInfoType RemoveDocInfoType);

		// Token: 0x17002392 RID: 9106
		// (get) Token: 0x060046ED RID: 18157
		[DispId(2516)]
		public virtual extern SignatureSet Signatures { [DispId(2516)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060046EE RID: 18158
		[DispId(2517)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckInWithVersion([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveChanges, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Comments, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MakePublic, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object VersionType);

		// Token: 0x17002393 RID: 9107
		// (get) Token: 0x060046EF RID: 18159
		[DispId(2519)]
		public virtual extern ServerPolicy ServerPolicy { [DispId(2519)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060046F0 RID: 18160
		[DispId(2520)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void LockServerFile();

		// Token: 0x17002394 RID: 9108
		// (get) Token: 0x060046F1 RID: 18161
		[DispId(2521)]
		public virtual extern DocumentInspectors DocumentInspectors { [DispId(2521)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060046F2 RID: 18162
		[DispId(2522)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern WorkflowTasks GetWorkflowTasks();

		// Token: 0x060046F3 RID: 18163
		[DispId(2523)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern WorkflowTemplates GetWorkflowTemplates();

		// Token: 0x060046F4 RID: 18164
		[DispId(2361)]
		[LCIDConversion(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOutEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnorePrintAreas);

		// Token: 0x17002395 RID: 9109
		// (get) Token: 0x060046F5 RID: 18165
		[DispId(2524)]
		public virtual extern ServerViewableItems ServerViewableItems { [DispId(2524)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002396 RID: 9110
		// (get) Token: 0x060046F6 RID: 18166
		[DispId(2525)]
		public virtual extern TableStyles TableStyles { [DispId(2525)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002397 RID: 9111
		// (get) Token: 0x060046F7 RID: 18167
		// (set) Token: 0x060046F8 RID: 18168
		[DispId(2526)]
		public virtual extern object DefaultTableStyle { [TypeLibFunc(1024)] [DispId(2526)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2526)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17002398 RID: 9112
		// (get) Token: 0x060046F9 RID: 18169
		// (set) Token: 0x060046FA RID: 18170
		[DispId(2527)]
		public virtual extern object DefaultPivotTableStyle { [TypeLibFunc(1024)] [DispId(2527)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [TypeLibFunc(1024)] [DispId(2527)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17002399 RID: 9113
		// (get) Token: 0x060046FB RID: 18171
		// (set) Token: 0x060046FC RID: 18172
		[DispId(2528)]
		public virtual extern bool CheckCompatibility { [DispId(2528)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2528)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700239A RID: 9114
		// (get) Token: 0x060046FD RID: 18173
		[DispId(2529)]
		public virtual extern bool HasVBProject { [DispId(2529)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700239B RID: 9115
		// (get) Token: 0x060046FE RID: 18174
		[DispId(2530)]
		public virtual extern CustomXMLParts CustomXMLParts { [DispId(2530)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700239C RID: 9116
		// (get) Token: 0x060046FF RID: 18175
		// (set) Token: 0x06004700 RID: 18176
		[DispId(2531)]
		public virtual extern bool Final { [DispId(2531)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2531)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700239D RID: 9117
		// (get) Token: 0x06004701 RID: 18177
		[DispId(2532)]
		public virtual extern Research Research { [DispId(2532)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700239E RID: 9118
		// (get) Token: 0x06004702 RID: 18178
		[DispId(2533)]
		public virtual extern OfficeTheme Theme { [DispId(2533)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004703 RID: 18179
		[DispId(2534)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ApplyTheme([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x1700239F RID: 9119
		// (get) Token: 0x06004704 RID: 18180
		[DispId(2535)]
		public virtual extern bool Excel8CompatibilityMode { [DispId(2535)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170023A0 RID: 9120
		// (get) Token: 0x06004705 RID: 18181
		[DispId(2536)]
		public virtual extern bool ConnectionsDisabled { [DispId(2536)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06004706 RID: 18182
		[DispId(2537)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void EnableConnections();

		// Token: 0x170023A1 RID: 9121
		// (get) Token: 0x06004707 RID: 18183
		// (set) Token: 0x06004708 RID: 18184
		[DispId(2538)]
		public virtual extern bool ShowPivotChartActiveFields { [DispId(2538)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2538)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004709 RID: 18185
		[DispId(2493)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ExportAsFixedFormat([In] XlFixedFormatType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Quality, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeDocProperties, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnorePrintAreas, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OpenAfterPublish, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FixedFormatExtClassPtr);

		// Token: 0x170023A2 RID: 9122
		// (get) Token: 0x0600470A RID: 18186
		[DispId(2539)]
		public virtual extern IconSets IconSets { [DispId(2539)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170023A3 RID: 9123
		// (get) Token: 0x0600470B RID: 18187
		// (set) Token: 0x0600470C RID: 18188
		[DispId(2540)]
		public virtual extern string EncryptionProvider { [DispId(2540)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(2540)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170023A4 RID: 9124
		// (get) Token: 0x0600470D RID: 18189
		// (set) Token: 0x0600470E RID: 18190
		[DispId(2541)]
		public virtual extern bool DoNotPromptForConvert { [DispId(2541)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2541)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170023A5 RID: 9125
		// (get) Token: 0x0600470F RID: 18191
		// (set) Token: 0x06004710 RID: 18192
		[DispId(2542)]
		public virtual extern bool ForceFullCalculation { [DispId(2542)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2542)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004711 RID: 18193
		[DispId(2543)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ProtectSharingEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SharingPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat);

		// Token: 0x1400006F RID: 111
		// (add) Token: 0x06004712 RID: 18194
		// (remove) Token: 0x06004713 RID: 18195
		public virtual extern event WorkbookEvents_OpenEventHandler Open;

		// Token: 0x14000070 RID: 112
		// (add) Token: 0x06004714 RID: 18196
		// (remove) Token: 0x06004715 RID: 18197
		public virtual extern event WorkbookEvents_ActivateEventHandler WorkbookEvents_Event_Activate;

		// Token: 0x14000071 RID: 113
		// (add) Token: 0x06004716 RID: 18198
		// (remove) Token: 0x06004717 RID: 18199
		public virtual extern event WorkbookEvents_DeactivateEventHandler Deactivate;

		// Token: 0x14000072 RID: 114
		// (add) Token: 0x06004718 RID: 18200
		// (remove) Token: 0x06004719 RID: 18201
		public virtual extern event WorkbookEvents_BeforeCloseEventHandler BeforeClose;

		// Token: 0x14000073 RID: 115
		// (add) Token: 0x0600471A RID: 18202
		// (remove) Token: 0x0600471B RID: 18203
		public virtual extern event WorkbookEvents_BeforeSaveEventHandler BeforeSave;

		// Token: 0x14000074 RID: 116
		// (add) Token: 0x0600471C RID: 18204
		// (remove) Token: 0x0600471D RID: 18205
		public virtual extern event WorkbookEvents_BeforePrintEventHandler BeforePrint;

		// Token: 0x14000075 RID: 117
		// (add) Token: 0x0600471E RID: 18206
		// (remove) Token: 0x0600471F RID: 18207
		public virtual extern event WorkbookEvents_NewSheetEventHandler NewSheet;

		// Token: 0x14000076 RID: 118
		// (add) Token: 0x06004720 RID: 18208
		// (remove) Token: 0x06004721 RID: 18209
		public virtual extern event WorkbookEvents_AddinInstallEventHandler AddinInstall;

		// Token: 0x14000077 RID: 119
		// (add) Token: 0x06004722 RID: 18210
		// (remove) Token: 0x06004723 RID: 18211
		public virtual extern event WorkbookEvents_AddinUninstallEventHandler AddinUninstall;

		// Token: 0x14000078 RID: 120
		// (add) Token: 0x06004724 RID: 18212
		// (remove) Token: 0x06004725 RID: 18213
		public virtual extern event WorkbookEvents_WindowResizeEventHandler WindowResize;

		// Token: 0x14000079 RID: 121
		// (add) Token: 0x06004726 RID: 18214
		// (remove) Token: 0x06004727 RID: 18215
		public virtual extern event WorkbookEvents_WindowActivateEventHandler WindowActivate;

		// Token: 0x1400007A RID: 122
		// (add) Token: 0x06004728 RID: 18216
		// (remove) Token: 0x06004729 RID: 18217
		public virtual extern event WorkbookEvents_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x1400007B RID: 123
		// (add) Token: 0x0600472A RID: 18218
		// (remove) Token: 0x0600472B RID: 18219
		public virtual extern event WorkbookEvents_SheetSelectionChangeEventHandler SheetSelectionChange;

		// Token: 0x1400007C RID: 124
		// (add) Token: 0x0600472C RID: 18220
		// (remove) Token: 0x0600472D RID: 18221
		public virtual extern event WorkbookEvents_SheetBeforeDoubleClickEventHandler SheetBeforeDoubleClick;

		// Token: 0x1400007D RID: 125
		// (add) Token: 0x0600472E RID: 18222
		// (remove) Token: 0x0600472F RID: 18223
		public virtual extern event WorkbookEvents_SheetBeforeRightClickEventHandler SheetBeforeRightClick;

		// Token: 0x1400007E RID: 126
		// (add) Token: 0x06004730 RID: 18224
		// (remove) Token: 0x06004731 RID: 18225
		public virtual extern event WorkbookEvents_SheetActivateEventHandler SheetActivate;

		// Token: 0x1400007F RID: 127
		// (add) Token: 0x06004732 RID: 18226
		// (remove) Token: 0x06004733 RID: 18227
		public virtual extern event WorkbookEvents_SheetDeactivateEventHandler SheetDeactivate;

		// Token: 0x14000080 RID: 128
		// (add) Token: 0x06004734 RID: 18228
		// (remove) Token: 0x06004735 RID: 18229
		public virtual extern event WorkbookEvents_SheetCalculateEventHandler SheetCalculate;

		// Token: 0x14000081 RID: 129
		// (add) Token: 0x06004736 RID: 18230
		// (remove) Token: 0x06004737 RID: 18231
		public virtual extern event WorkbookEvents_SheetChangeEventHandler SheetChange;

		// Token: 0x14000082 RID: 130
		// (add) Token: 0x06004738 RID: 18232
		// (remove) Token: 0x06004739 RID: 18233
		public virtual extern event WorkbookEvents_SheetFollowHyperlinkEventHandler SheetFollowHyperlink;

		// Token: 0x14000083 RID: 131
		// (add) Token: 0x0600473A RID: 18234
		// (remove) Token: 0x0600473B RID: 18235
		public virtual extern event WorkbookEvents_SheetPivotTableUpdateEventHandler SheetPivotTableUpdate;

		// Token: 0x14000084 RID: 132
		// (add) Token: 0x0600473C RID: 18236
		// (remove) Token: 0x0600473D RID: 18237
		public virtual extern event WorkbookEvents_PivotTableCloseConnectionEventHandler PivotTableCloseConnection;

		// Token: 0x14000085 RID: 133
		// (add) Token: 0x0600473E RID: 18238
		// (remove) Token: 0x0600473F RID: 18239
		public virtual extern event WorkbookEvents_PivotTableOpenConnectionEventHandler PivotTableOpenConnection;

		// Token: 0x14000086 RID: 134
		// (add) Token: 0x06004740 RID: 18240
		// (remove) Token: 0x06004741 RID: 18241
		public virtual extern event WorkbookEvents_SyncEventHandler WorkbookEvents_Event_Sync;

		// Token: 0x14000087 RID: 135
		// (add) Token: 0x06004742 RID: 18242
		// (remove) Token: 0x06004743 RID: 18243
		public virtual extern event WorkbookEvents_BeforeXmlImportEventHandler BeforeXmlImport;

		// Token: 0x14000088 RID: 136
		// (add) Token: 0x06004744 RID: 18244
		// (remove) Token: 0x06004745 RID: 18245
		public virtual extern event WorkbookEvents_AfterXmlImportEventHandler AfterXmlImport;

		// Token: 0x14000089 RID: 137
		// (add) Token: 0x06004746 RID: 18246
		// (remove) Token: 0x06004747 RID: 18247
		public virtual extern event WorkbookEvents_BeforeXmlExportEventHandler BeforeXmlExport;

		// Token: 0x1400008A RID: 138
		// (add) Token: 0x06004748 RID: 18248
		// (remove) Token: 0x06004749 RID: 18249
		public virtual extern event WorkbookEvents_AfterXmlExportEventHandler AfterXmlExport;

		// Token: 0x1400008B RID: 139
		// (add) Token: 0x0600474A RID: 18250
		// (remove) Token: 0x0600474B RID: 18251
		public virtual extern event WorkbookEvents_RowsetCompleteEventHandler RowsetComplete;
	}
}
