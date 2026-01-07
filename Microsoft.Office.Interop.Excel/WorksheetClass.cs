using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200036C RID: 876
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComSourceInterfaces("Microsoft.Office.Interop.Excel.DocEvents\0\0")]
	[Guid("00020820-0000-0000-C000-000000000046")]
	[ComImport]
	public class WorksheetClass : _Worksheet, Worksheet, DocEvents_Event
	{
		// Token: 0x06004521 RID: 17697
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern WorksheetClass();

		// Token: 0x170022C7 RID: 8903
		// (get) Token: 0x06004522 RID: 17698
		[DispId(148)]
		public virtual extern Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170022C8 RID: 8904
		// (get) Token: 0x06004523 RID: 17699
		[DispId(149)]
		public virtual extern XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170022C9 RID: 8905
		// (get) Token: 0x06004524 RID: 17700
		[DispId(150)]
		public virtual extern object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06004525 RID: 17701
		[DispId(304)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Activate();

		// Token: 0x06004526 RID: 17702
		[DispId(551)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x06004527 RID: 17703
		[DispId(117)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Delete();

		// Token: 0x170022CA RID: 8906
		// (get) Token: 0x06004528 RID: 17704
		[DispId(1373)]
		public virtual extern string CodeName { [DispId(1373)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170022CB RID: 8907
		// (get) Token: 0x06004529 RID: 17705
		// (set) Token: 0x0600452A RID: 17706
		[DispId(-2147418112)]
		public virtual extern string _CodeName { [TypeLibFunc(1024)] [DispId(-2147418112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170022CC RID: 8908
		// (get) Token: 0x0600452B RID: 17707
		[DispId(486)]
		public virtual extern int Index { [LCIDConversion(0)] [DispId(486)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600452C RID: 17708
		[LCIDConversion(2)]
		[DispId(637)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x170022CD RID: 8909
		// (get) Token: 0x0600452D RID: 17709
		// (set) Token: 0x0600452E RID: 17710
		[DispId(110)]
		public virtual extern string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170022CE RID: 8910
		// (get) Token: 0x0600452F RID: 17711
		[DispId(502)]
		public virtual extern object Next { [DispId(502)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170022CF RID: 8911
		// (get) Token: 0x06004530 RID: 17712
		// (set) Token: 0x06004531 RID: 17713
		[DispId(628)]
		public virtual extern string OnDoubleClick { [DispId(628)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(628)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170022D0 RID: 8912
		// (get) Token: 0x06004532 RID: 17714
		// (set) Token: 0x06004533 RID: 17715
		[DispId(1031)]
		public virtual extern string OnSheetActivate { [LCIDConversion(0)] [DispId(1031)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1031)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170022D1 RID: 8913
		// (get) Token: 0x06004534 RID: 17716
		// (set) Token: 0x06004535 RID: 17717
		[DispId(1081)]
		public virtual extern string OnSheetDeactivate { [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(1081)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(1081)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170022D2 RID: 8914
		// (get) Token: 0x06004536 RID: 17718
		[DispId(998)]
		public virtual extern PageSetup PageSetup { [DispId(998)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170022D3 RID: 8915
		// (get) Token: 0x06004537 RID: 17719
		[DispId(503)]
		public virtual extern object Previous { [DispId(503)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06004538 RID: 17720
		[TypeLibFunc(1088)]
		[DispId(905)]
		[LCIDConversion(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x06004539 RID: 17721
		[DispId(281)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x0600453A RID: 17722
		[DispId(282)]
		[LCIDConversion(5)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);

		// Token: 0x170022D4 RID: 8916
		// (get) Token: 0x0600453B RID: 17723
		[DispId(292)]
		public virtual extern bool ProtectContents { [LCIDConversion(0)] [DispId(292)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170022D5 RID: 8917
		// (get) Token: 0x0600453C RID: 17724
		[DispId(293)]
		public virtual extern bool ProtectDrawingObjects { [DispId(293)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170022D6 RID: 8918
		// (get) Token: 0x0600453D RID: 17725
		[DispId(1159)]
		public virtual extern bool ProtectionMode { [DispId(1159)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170022D7 RID: 8919
		// (get) Token: 0x0600453E RID: 17726
		[DispId(294)]
		public virtual extern bool ProtectScenarios { [LCIDConversion(0)] [DispId(294)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600453F RID: 17727
		[LCIDConversion(9)]
		[TypeLibFunc(1088)]
		[DispId(284)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x06004540 RID: 17728
		[LCIDConversion(1)]
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06004541 RID: 17729
		[DispId(285)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x170022D8 RID: 8920
		// (get) Token: 0x06004542 RID: 17730
		// (set) Token: 0x06004543 RID: 17731
		[DispId(558)]
		public virtual extern XlSheetVisibility Visible { [DispId(558)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(558)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022D9 RID: 8921
		// (get) Token: 0x06004544 RID: 17732
		[DispId(1377)]
		public virtual extern Shapes Shapes { [DispId(1377)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170022DA RID: 8922
		// (get) Token: 0x06004545 RID: 17733
		// (set) Token: 0x06004546 RID: 17734
		[DispId(401)]
		public virtual extern bool TransitionExpEval { [LCIDConversion(0)] [TypeLibFunc(1024)] [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(401)] [TypeLibFunc(1024)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004547 RID: 17735
		[DispId(760)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Arcs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022DB RID: 8923
		// (get) Token: 0x06004548 RID: 17736
		// (set) Token: 0x06004549 RID: 17737
		[DispId(792)]
		public virtual extern bool AutoFilterMode { [DispId(792)] [LCIDConversion(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(792)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600454A RID: 17738
		[DispId(1188)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetBackgroundPicture([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x0600454B RID: 17739
		[TypeLibFunc(64)]
		[DispId(557)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Buttons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600454C RID: 17740
		[DispId(279)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Calculate();

		// Token: 0x170022DC RID: 8924
		// (get) Token: 0x0600454D RID: 17741
		// (set) Token: 0x0600454E RID: 17742
		[DispId(1424)]
		public virtual extern bool EnableCalculation { [DispId(1424)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1424)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022DD RID: 8925
		// (get) Token: 0x0600454F RID: 17743
		[DispId(238)]
		public virtual extern Range Cells { [DispId(238)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004550 RID: 17744
		[DispId(1060)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object ChartObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004551 RID: 17745
		[TypeLibFunc(64)]
		[DispId(824)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object CheckBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004552 RID: 17746
		[LCIDConversion(4)]
		[DispId(505)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x170022DE RID: 8926
		// (get) Token: 0x06004553 RID: 17747
		[DispId(1069)]
		public virtual extern Range CircularReference { [LCIDConversion(0)] [DispId(1069)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004554 RID: 17748
		[DispId(970)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ClearArrows();

		// Token: 0x170022DF RID: 8927
		// (get) Token: 0x06004555 RID: 17749
		[DispId(241)]
		public virtual extern Range Columns { [DispId(241)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170022E0 RID: 8928
		// (get) Token: 0x06004556 RID: 17750
		[DispId(789)]
		public virtual extern XlConsolidationFunction ConsolidationFunction { [DispId(789)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170022E1 RID: 8929
		// (get) Token: 0x06004557 RID: 17751
		[DispId(790)]
		public virtual extern object ConsolidationOptions { [LCIDConversion(0)] [DispId(790)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170022E2 RID: 8930
		// (get) Token: 0x06004558 RID: 17752
		[DispId(791)]
		public virtual extern object ConsolidationSources { [DispId(791)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170022E3 RID: 8931
		// (get) Token: 0x06004559 RID: 17753
		// (set) Token: 0x0600455A RID: 17754
		[DispId(643)]
		public virtual extern bool DisplayAutomaticPageBreaks { [TypeLibFunc(64)] [DispId(643)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(643)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600455B RID: 17755
		[TypeLibFunc(64)]
		[DispId(772)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Drawings([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600455C RID: 17756
		[DispId(88)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object DrawingObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600455D RID: 17757
		[TypeLibFunc(64)]
		[DispId(836)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object DropDowns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022E4 RID: 8932
		// (get) Token: 0x0600455E RID: 17758
		// (set) Token: 0x0600455F RID: 17759
		[DispId(1156)]
		public virtual extern bool EnableAutoFilter { [DispId(1156)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1156)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022E5 RID: 8933
		// (get) Token: 0x06004560 RID: 17760
		// (set) Token: 0x06004561 RID: 17761
		[DispId(1425)]
		public virtual extern XlEnableSelection EnableSelection { [DispId(1425)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1425)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022E6 RID: 8934
		// (get) Token: 0x06004562 RID: 17762
		// (set) Token: 0x06004563 RID: 17763
		[DispId(1157)]
		public virtual extern bool EnableOutlining { [LCIDConversion(0)] [DispId(1157)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1157)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022E7 RID: 8935
		// (get) Token: 0x06004564 RID: 17764
		// (set) Token: 0x06004565 RID: 17765
		[DispId(1158)]
		public virtual extern bool EnablePivotTable { [DispId(1158)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1158)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004566 RID: 17766
		[LCIDConversion(1)]
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x06004567 RID: 17767
		[DispId(-5)]
		[TypeLibFunc(1024)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x170022E8 RID: 8936
		// (get) Token: 0x06004568 RID: 17768
		[DispId(800)]
		public virtual extern bool FilterMode { [LCIDConversion(0)] [DispId(800)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06004569 RID: 17769
		[DispId(1426)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ResetAllPageBreaks();

		// Token: 0x0600456A RID: 17770
		[TypeLibFunc(64)]
		[DispId(834)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object GroupBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600456B RID: 17771
		[TypeLibFunc(64)]
		[DispId(1113)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object GroupObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600456C RID: 17772
		[DispId(841)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Labels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600456D RID: 17773
		[TypeLibFunc(64)]
		[DispId(767)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Lines([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600456E RID: 17774
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(832)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object ListBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022E9 RID: 8937
		// (get) Token: 0x0600456F RID: 17775
		[DispId(442)]
		public virtual extern Names Names { [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004570 RID: 17776
		[LCIDConversion(1)]
		[DispId(799)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object OLEObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022EA RID: 8938
		// (get) Token: 0x06004571 RID: 17777
		// (set) Token: 0x06004572 RID: 17778
		[DispId(625)]
		public virtual extern string OnCalculate { [DispId(625)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(625)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170022EB RID: 8939
		// (get) Token: 0x06004573 RID: 17779
		// (set) Token: 0x06004574 RID: 17780
		[DispId(629)]
		public virtual extern string OnData { [TypeLibFunc(64)] [DispId(629)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(629)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170022EC RID: 8940
		// (get) Token: 0x06004575 RID: 17781
		// (set) Token: 0x06004576 RID: 17782
		[DispId(627)]
		public virtual extern string OnEntry { [TypeLibFunc(64)] [DispId(627)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(627)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06004577 RID: 17783
		[TypeLibFunc(64)]
		[DispId(826)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object OptionButtons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022ED RID: 8941
		// (get) Token: 0x06004578 RID: 17784
		[DispId(102)]
		public virtual extern Outline Outline { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004579 RID: 17785
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(801)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Ovals([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600457A RID: 17786
		[LCIDConversion(2)]
		[DispId(211)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Paste([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link);

		// Token: 0x0600457B RID: 17787
		[TypeLibFunc(1088)]
		[LCIDConversion(6)]
		[DispId(1027)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconLabel);

		// Token: 0x0600457C RID: 17788
		[DispId(771)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Pictures([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600457D RID: 17789
		[LCIDConversion(1)]
		[DispId(690)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object PivotTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600457E RID: 17790
		[DispId(684)]
		[LCIDConversion(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern PivotTable PivotTableWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasAutoFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoPage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reserved, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OptimizeCache, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldWrapCount, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Connection);

		// Token: 0x170022EE RID: 8942
		// (get) Token: 0x0600457F RID: 17791
		[DispId(197)]
		public virtual extern Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004580 RID: 17792
		[LCIDConversion(1)]
		[DispId(774)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Rectangles([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022EF RID: 8943
		// (get) Token: 0x06004581 RID: 17793
		[DispId(258)]
		public virtual extern Range Rows { [DispId(258)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004582 RID: 17794
		[DispId(908)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Scenarios([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022F0 RID: 8944
		// (get) Token: 0x06004583 RID: 17795
		// (set) Token: 0x06004584 RID: 17796
		[DispId(1433)]
		public virtual extern string ScrollArea { [DispId(1433)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1433)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06004585 RID: 17797
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(830)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object ScrollBars([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06004586 RID: 17798
		[LCIDConversion(0)]
		[DispId(794)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ShowAllData();

		// Token: 0x06004587 RID: 17799
		[LCIDConversion(0)]
		[DispId(409)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ShowDataForm();

		// Token: 0x06004588 RID: 17800
		[LCIDConversion(1)]
		[DispId(838)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object Spinners([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022F1 RID: 8945
		// (get) Token: 0x06004589 RID: 17801
		[DispId(407)]
		public virtual extern double StandardHeight { [LCIDConversion(0)] [DispId(407)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170022F2 RID: 8946
		// (get) Token: 0x0600458A RID: 17802
		// (set) Token: 0x0600458B RID: 17803
		[DispId(408)]
		public virtual extern double StandardWidth { [DispId(408)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(408)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600458C RID: 17804
		[DispId(777)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		public virtual extern object TextBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170022F3 RID: 8947
		// (get) Token: 0x0600458D RID: 17805
		// (set) Token: 0x0600458E RID: 17806
		[DispId(402)]
		public virtual extern bool TransitionFormEntry { [TypeLibFunc(1024)] [DispId(402)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(402)] [TypeLibFunc(1024)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022F4 RID: 8948
		// (get) Token: 0x0600458F RID: 17807
		[DispId(108)]
		public virtual extern XlSheetType Type { [DispId(108)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170022F5 RID: 8949
		// (get) Token: 0x06004590 RID: 17808
		[DispId(412)]
		public virtual extern Range UsedRange { [DispId(412)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170022F6 RID: 8950
		// (get) Token: 0x06004591 RID: 17809
		[DispId(1418)]
		public virtual extern HPageBreaks HPageBreaks { [DispId(1418)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170022F7 RID: 8951
		// (get) Token: 0x06004592 RID: 17810
		[DispId(1419)]
		public virtual extern VPageBreaks VPageBreaks { [DispId(1419)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170022F8 RID: 8952
		// (get) Token: 0x06004593 RID: 17811
		[DispId(1434)]
		public virtual extern QueryTables QueryTables { [DispId(1434)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170022F9 RID: 8953
		// (get) Token: 0x06004594 RID: 17812
		// (set) Token: 0x06004595 RID: 17813
		[DispId(1435)]
		public virtual extern bool DisplayPageBreaks { [DispId(1435)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1435)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022FA RID: 8954
		// (get) Token: 0x06004596 RID: 17814
		[DispId(575)]
		public virtual extern Comments Comments { [DispId(575)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170022FB RID: 8955
		// (get) Token: 0x06004597 RID: 17815
		[DispId(1393)]
		public virtual extern Hyperlinks Hyperlinks { [DispId(1393)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004598 RID: 17816
		[DispId(1436)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ClearCircles();

		// Token: 0x06004599 RID: 17817
		[DispId(1437)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CircleInvalid();

		// Token: 0x170022FC RID: 8956
		// (get) Token: 0x0600459A RID: 17818
		// (set) Token: 0x0600459B RID: 17819
		[DispId(648)]
		public virtual extern int _DisplayRightToLeft { [LCIDConversion(0)] [DispId(648)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(648)] [LCIDConversion(0)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022FD RID: 8957
		// (get) Token: 0x0600459C RID: 17820
		[DispId(793)]
		public virtual extern AutoFilter AutoFilter { [DispId(793)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170022FE RID: 8958
		// (get) Token: 0x0600459D RID: 17821
		// (set) Token: 0x0600459E RID: 17822
		[DispId(1774)]
		public virtual extern bool DisplayRightToLeft { [DispId(1774)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1774)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170022FF RID: 8959
		// (get) Token: 0x0600459F RID: 17823
		[DispId(1816)]
		public virtual extern Scripts Scripts { [TypeLibFunc(64)] [DispId(1816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060045A0 RID: 17824
		[DispId(1772)]
		[TypeLibFunc(1088)]
		[LCIDConversion(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x060045A1 RID: 17825
		[DispId(1817)]
		[LCIDConversion(6)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreFinalYaa, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellScript);

		// Token: 0x17002300 RID: 8960
		// (get) Token: 0x060045A2 RID: 17826
		[DispId(1041)]
		public virtual extern Tab Tab { [DispId(1041)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002301 RID: 8961
		// (get) Token: 0x060045A3 RID: 17827
		[DispId(2021)]
		public virtual extern MsoEnvelope MailEnvelope { [DispId(2021)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060045A4 RID: 17828
		[DispId(1925)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local);

		// Token: 0x17002302 RID: 8962
		// (get) Token: 0x060045A5 RID: 17829
		[DispId(2030)]
		public virtual extern CustomProperties CustomProperties { [DispId(2030)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002303 RID: 8963
		// (get) Token: 0x060045A6 RID: 17830
		[DispId(2016)]
		public virtual extern SmartTags SmartTags { [DispId(2016)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002304 RID: 8964
		// (get) Token: 0x060045A7 RID: 17831
		[DispId(176)]
		public virtual extern Protection Protection { [DispId(176)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060045A8 RID: 17832
		[DispId(1928)]
		[LCIDConversion(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NoHTMLFormatting);

		// Token: 0x060045A9 RID: 17833
		[DispId(2029)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingCells, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingHyperlinks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowDeletingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowDeletingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowSorting, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFiltering, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowUsingPivotTables);

		// Token: 0x17002305 RID: 8965
		// (get) Token: 0x060045AA RID: 17834
		[DispId(2259)]
		public virtual extern ListObjects ListObjects { [DispId(2259)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060045AB RID: 17835
		[DispId(2260)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range XmlDataQuery([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SelectionNamespaces, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Map);

		// Token: 0x060045AC RID: 17836
		[DispId(2263)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range XmlMapQuery([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SelectionNamespaces, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Map);

		// Token: 0x060045AD RID: 17837
		[LCIDConversion(9)]
		[DispId(2361)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void PrintOutEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnorePrintAreas);

		// Token: 0x17002306 RID: 8966
		// (get) Token: 0x060045AE RID: 17838
		// (set) Token: 0x060045AF RID: 17839
		[DispId(2511)]
		public virtual extern bool EnableFormatConditionsCalculation { [DispId(2511)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2511)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002307 RID: 8967
		// (get) Token: 0x060045B0 RID: 17840
		[DispId(880)]
		public virtual extern Sort Sort { [DispId(880)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060045B1 RID: 17841
		[DispId(2493)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ExportAsFixedFormat([In] XlFixedFormatType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Quality, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeDocProperties, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnorePrintAreas, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OpenAfterPublish, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FixedFormatExtClassPtr);

		// Token: 0x1400005D RID: 93
		// (add) Token: 0x060045B2 RID: 17842
		// (remove) Token: 0x060045B3 RID: 17843
		public virtual extern event DocEvents_SelectionChangeEventHandler SelectionChange;

		// Token: 0x1400005E RID: 94
		// (add) Token: 0x060045B4 RID: 17844
		// (remove) Token: 0x060045B5 RID: 17845
		public virtual extern event DocEvents_BeforeDoubleClickEventHandler BeforeDoubleClick;

		// Token: 0x1400005F RID: 95
		// (add) Token: 0x060045B6 RID: 17846
		// (remove) Token: 0x060045B7 RID: 17847
		public virtual extern event DocEvents_BeforeRightClickEventHandler BeforeRightClick;

		// Token: 0x14000060 RID: 96
		// (add) Token: 0x060045B8 RID: 17848
		// (remove) Token: 0x060045B9 RID: 17849
		public virtual extern event DocEvents_ActivateEventHandler DocEvents_Event_Activate;

		// Token: 0x14000061 RID: 97
		// (add) Token: 0x060045BA RID: 17850
		// (remove) Token: 0x060045BB RID: 17851
		public virtual extern event DocEvents_DeactivateEventHandler Deactivate;

		// Token: 0x14000062 RID: 98
		// (add) Token: 0x060045BC RID: 17852
		// (remove) Token: 0x060045BD RID: 17853
		public virtual extern event DocEvents_CalculateEventHandler DocEvents_Event_Calculate;

		// Token: 0x14000063 RID: 99
		// (add) Token: 0x060045BE RID: 17854
		// (remove) Token: 0x060045BF RID: 17855
		public virtual extern event DocEvents_ChangeEventHandler Change;

		// Token: 0x14000064 RID: 100
		// (add) Token: 0x060045C0 RID: 17856
		// (remove) Token: 0x060045C1 RID: 17857
		public virtual extern event DocEvents_FollowHyperlinkEventHandler FollowHyperlink;

		// Token: 0x14000065 RID: 101
		// (add) Token: 0x060045C2 RID: 17858
		// (remove) Token: 0x060045C3 RID: 17859
		public virtual extern event DocEvents_PivotTableUpdateEventHandler PivotTableUpdate;
	}
}
