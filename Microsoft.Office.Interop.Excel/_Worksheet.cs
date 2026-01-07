using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200010B RID: 267
	[Guid("000208D8-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface _Worksheet
	{
		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060006B5 RID: 1717
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060006B6 RID: 1718
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060006B7 RID: 1719
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060006B8 RID: 1720
		[LCIDConversion(0)]
		[DispId(304)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x060006B9 RID: 1721
		[LCIDConversion(2)]
		[DispId(551)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x060006BA RID: 1722
		[LCIDConversion(0)]
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060006BB RID: 1723
		[DispId(1373)]
		string CodeName { [DispId(1373)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060006BC RID: 1724
		// (set) Token: 0x060006BD RID: 1725
		[DispId(-2147418112)]
		string _CodeName { [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(-2147418112)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060006BE RID: 1726
		[DispId(486)]
		int Index { [LCIDConversion(0)] [DispId(486)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060006BF RID: 1727
		[DispId(637)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060006C0 RID: 1728
		// (set) Token: 0x060006C1 RID: 1729
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060006C2 RID: 1730
		[DispId(502)]
		object Next { [DispId(502)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060006C3 RID: 1731
		// (set) Token: 0x060006C4 RID: 1732
		[DispId(628)]
		string OnDoubleClick { [LCIDConversion(0)] [DispId(628)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(628)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060006C5 RID: 1733
		// (set) Token: 0x060006C6 RID: 1734
		[DispId(1031)]
		string OnSheetActivate { [DispId(1031)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1031)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060006C7 RID: 1735
		// (set) Token: 0x060006C8 RID: 1736
		[DispId(1081)]
		string OnSheetDeactivate { [TypeLibFunc(64)] [DispId(1081)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1081)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060006C9 RID: 1737
		[DispId(998)]
		PageSetup PageSetup { [DispId(998)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060006CA RID: 1738
		[DispId(503)]
		object Previous { [DispId(503)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060006CB RID: 1739
		[TypeLibFunc(1088)]
		[DispId(905)]
		[LCIDConversion(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x060006CC RID: 1740
		[LCIDConversion(1)]
		[DispId(281)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x060006CD RID: 1741
		[LCIDConversion(5)]
		[DispId(282)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x060006CE RID: 1742
		[DispId(292)]
		bool ProtectContents { [LCIDConversion(0)] [DispId(292)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x060006CF RID: 1743
		[DispId(293)]
		bool ProtectDrawingObjects { [DispId(293)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x060006D0 RID: 1744
		[DispId(1159)]
		bool ProtectionMode { [LCIDConversion(0)] [DispId(1159)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060006D1 RID: 1745
		[DispId(294)]
		bool ProtectScenarios { [LCIDConversion(0)] [DispId(294)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060006D2 RID: 1746
		[LCIDConversion(9)]
		[TypeLibFunc(1088)]
		[DispId(284)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x060006D3 RID: 1747
		[LCIDConversion(1)]
		[DispId(235)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x060006D4 RID: 1748
		[LCIDConversion(1)]
		[DispId(285)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x060006D5 RID: 1749
		// (set) Token: 0x060006D6 RID: 1750
		[DispId(558)]
		XlSheetVisibility Visible { [LCIDConversion(0)] [DispId(558)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(558)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060006D7 RID: 1751
		[DispId(1377)]
		Shapes Shapes { [DispId(1377)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060006D8 RID: 1752
		// (set) Token: 0x060006D9 RID: 1753
		[DispId(401)]
		bool TransitionExpEval { [LCIDConversion(0)] [TypeLibFunc(1024)] [DispId(401)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(401)] [LCIDConversion(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060006DA RID: 1754
		[DispId(760)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Arcs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060006DB RID: 1755
		// (set) Token: 0x060006DC RID: 1756
		[DispId(792)]
		bool AutoFilterMode { [DispId(792)] [LCIDConversion(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(1024)] [DispId(792)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060006DD RID: 1757
		[DispId(1188)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBackgroundPicture([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x060006DE RID: 1758
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(557)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Buttons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060006DF RID: 1759
		[DispId(279)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Calculate();

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060006E0 RID: 1760
		// (set) Token: 0x060006E1 RID: 1761
		[DispId(1424)]
		bool EnableCalculation { [DispId(1424)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1424)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060006E2 RID: 1762
		[DispId(238)]
		Range Cells { [DispId(238)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060006E3 RID: 1763
		[LCIDConversion(1)]
		[DispId(1060)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ChartObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060006E4 RID: 1764
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(824)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object CheckBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060006E5 RID: 1765
		[DispId(505)]
		[LCIDConversion(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060006E6 RID: 1766
		[DispId(1069)]
		Range CircularReference { [DispId(1069)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060006E7 RID: 1767
		[DispId(970)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearArrows();

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060006E8 RID: 1768
		[DispId(241)]
		Range Columns { [TypeLibFunc(1024)] [DispId(241)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060006E9 RID: 1769
		[DispId(789)]
		XlConsolidationFunction ConsolidationFunction { [LCIDConversion(0)] [DispId(789)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x060006EA RID: 1770
		[DispId(790)]
		object ConsolidationOptions { [DispId(790)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x060006EB RID: 1771
		[DispId(791)]
		object ConsolidationSources { [DispId(791)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060006EC RID: 1772
		// (set) Token: 0x060006ED RID: 1773
		[DispId(643)]
		bool DisplayAutomaticPageBreaks { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(643)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(643)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060006EE RID: 1774
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(772)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Drawings([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060006EF RID: 1775
		[TypeLibFunc(64)]
		[DispId(88)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DrawingObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060006F0 RID: 1776
		[DispId(836)]
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DropDowns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060006F1 RID: 1777
		// (set) Token: 0x060006F2 RID: 1778
		[DispId(1156)]
		bool EnableAutoFilter { [DispId(1156)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1156)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x060006F3 RID: 1779
		// (set) Token: 0x060006F4 RID: 1780
		[DispId(1425)]
		XlEnableSelection EnableSelection { [DispId(1425)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1425)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060006F5 RID: 1781
		// (set) Token: 0x060006F6 RID: 1782
		[DispId(1157)]
		bool EnableOutlining { [LCIDConversion(0)] [DispId(1157)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1157)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x060006F7 RID: 1783
		// (set) Token: 0x060006F8 RID: 1784
		[DispId(1158)]
		bool EnablePivotTable { [DispId(1158)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1158)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060006F9 RID: 1785
		[LCIDConversion(1)]
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x060006FA RID: 1786
		[TypeLibFunc(1024)]
		[DispId(-5)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x060006FB RID: 1787
		[DispId(800)]
		bool FilterMode { [DispId(800)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060006FC RID: 1788
		[DispId(1426)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetAllPageBreaks();

		// Token: 0x060006FD RID: 1789
		[TypeLibFunc(64)]
		[DispId(834)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object GroupBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060006FE RID: 1790
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(1113)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object GroupObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060006FF RID: 1791
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[DispId(841)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Labels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000700 RID: 1792
		[LCIDConversion(1)]
		[DispId(767)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Lines([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000701 RID: 1793
		[LCIDConversion(1)]
		[DispId(832)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ListBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000702 RID: 1794
		[DispId(442)]
		Names Names { [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000703 RID: 1795
		[LCIDConversion(1)]
		[DispId(799)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object OLEObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000704 RID: 1796
		// (set) Token: 0x06000705 RID: 1797
		[DispId(625)]
		string OnCalculate { [DispId(625)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [DispId(625)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000706 RID: 1798
		// (set) Token: 0x06000707 RID: 1799
		[DispId(629)]
		string OnData { [TypeLibFunc(64)] [DispId(629)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(629)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000708 RID: 1800
		// (set) Token: 0x06000709 RID: 1801
		[DispId(627)]
		string OnEntry { [DispId(627)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(627)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600070A RID: 1802
		[TypeLibFunc(64)]
		[DispId(826)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object OptionButtons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x0600070B RID: 1803
		[DispId(102)]
		Outline Outline { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600070C RID: 1804
		[DispId(801)]
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Ovals([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600070D RID: 1805
		[DispId(211)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link);

		// Token: 0x0600070E RID: 1806
		[DispId(1027)]
		[LCIDConversion(6)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconLabel);

		// Token: 0x0600070F RID: 1807
		[LCIDConversion(1)]
		[DispId(771)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Pictures([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000710 RID: 1808
		[DispId(690)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object PivotTables([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000711 RID: 1809
		[DispId(684)]
		[LCIDConversion(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		PivotTable PivotTableWizard([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceType, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SourceData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableDestination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TableName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RowGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ColumnGrand, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SaveData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasAutoFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AutoPage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reserved, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BackgroundQuery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OptimizeCache, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldOrder, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PageFieldWrapCount, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadData, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Connection);

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000712 RID: 1810
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000713 RID: 1811
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(774)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Rectangles([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000714 RID: 1812
		[DispId(258)]
		Range Rows { [DispId(258)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000715 RID: 1813
		[LCIDConversion(1)]
		[DispId(908)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Scenarios([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000716 RID: 1814
		// (set) Token: 0x06000717 RID: 1815
		[DispId(1433)]
		string ScrollArea { [DispId(1433)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1433)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000718 RID: 1816
		[LCIDConversion(1)]
		[DispId(830)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ScrollBars([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06000719 RID: 1817
		[DispId(794)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowAllData();

		// Token: 0x0600071A RID: 1818
		[LCIDConversion(0)]
		[DispId(409)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowDataForm();

		// Token: 0x0600071B RID: 1819
		[TypeLibFunc(64)]
		[DispId(838)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Spinners([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x0600071C RID: 1820
		[DispId(407)]
		double StandardHeight { [DispId(407)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x0600071D RID: 1821
		// (set) Token: 0x0600071E RID: 1822
		[DispId(408)]
		double StandardWidth { [LCIDConversion(0)] [DispId(408)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(408)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600071F RID: 1823
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(777)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object TextBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000720 RID: 1824
		// (set) Token: 0x06000721 RID: 1825
		[DispId(402)]
		bool TransitionFormEntry { [TypeLibFunc(1024)] [DispId(402)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(1024)] [DispId(402)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000722 RID: 1826
		[DispId(108)]
		XlSheetType Type { [DispId(108)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000723 RID: 1827
		[DispId(412)]
		Range UsedRange { [DispId(412)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000724 RID: 1828
		[DispId(1418)]
		HPageBreaks HPageBreaks { [DispId(1418)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000725 RID: 1829
		[DispId(1419)]
		VPageBreaks VPageBreaks { [DispId(1419)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000726 RID: 1830
		[DispId(1434)]
		QueryTables QueryTables { [DispId(1434)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000727 RID: 1831
		// (set) Token: 0x06000728 RID: 1832
		[DispId(1435)]
		bool DisplayPageBreaks { [DispId(1435)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1435)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000729 RID: 1833
		[DispId(575)]
		Comments Comments { [DispId(575)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x0600072A RID: 1834
		[DispId(1393)]
		Hyperlinks Hyperlinks { [DispId(1393)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600072B RID: 1835
		[DispId(1436)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearCircles();

		// Token: 0x0600072C RID: 1836
		[DispId(1437)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CircleInvalid();

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x0600072D RID: 1837
		// (set) Token: 0x0600072E RID: 1838
		[DispId(648)]
		int _DisplayRightToLeft { [DispId(648)] [LCIDConversion(0)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(1088)] [DispId(648)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x0600072F RID: 1839
		[DispId(793)]
		AutoFilter AutoFilter { [DispId(793)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000730 RID: 1840
		// (set) Token: 0x06000731 RID: 1841
		[DispId(1774)]
		bool DisplayRightToLeft { [LCIDConversion(0)] [DispId(1774)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1774)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000732 RID: 1842
		[DispId(1816)]
		Scripts Scripts { [DispId(1816)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000733 RID: 1843
		[TypeLibFunc(1088)]
		[LCIDConversion(8)]
		[DispId(1772)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x06000734 RID: 1844
		[LCIDConversion(6)]
		[DispId(1817)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreFinalYaa, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellScript);

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000735 RID: 1845
		[DispId(1041)]
		Tab Tab { [DispId(1041)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000736 RID: 1846
		[DispId(2021)]
		MsoEnvelope MailEnvelope { [DispId(2021)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000737 RID: 1847
		[DispId(1925)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local);

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000738 RID: 1848
		[DispId(2030)]
		CustomProperties CustomProperties { [DispId(2030)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000739 RID: 1849
		[DispId(2016)]
		SmartTags SmartTags { [DispId(2016)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600073A RID: 1850
		[DispId(176)]
		Protection Protection { [DispId(176)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600073B RID: 1851
		[DispId(1928)]
		[LCIDConversion(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NoHTMLFormatting);

		// Token: 0x0600073C RID: 1852
		[DispId(2029)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingCells, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingHyperlinks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowDeletingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowDeletingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowSorting, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFiltering, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowUsingPivotTables);

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x0600073D RID: 1853
		[DispId(2259)]
		ListObjects ListObjects { [DispId(2259)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600073E RID: 1854
		[DispId(2260)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range XmlDataQuery([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SelectionNamespaces, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Map);

		// Token: 0x0600073F RID: 1855
		[DispId(2263)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range XmlMapQuery([MarshalAs(UnmanagedType.BStr)] [In] string XPath, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SelectionNamespaces, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Map);

		// Token: 0x06000740 RID: 1856
		[DispId(2361)]
		[LCIDConversion(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOutEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnorePrintAreas);

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000741 RID: 1857
		// (set) Token: 0x06000742 RID: 1858
		[DispId(2511)]
		bool EnableFormatConditionsCalculation { [DispId(2511)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2511)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000743 RID: 1859
		[DispId(880)]
		Sort Sort { [DispId(880)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000744 RID: 1860
		[DispId(2493)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExportAsFixedFormat([In] XlFixedFormatType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Quality, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeDocProperties, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnorePrintAreas, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OpenAfterPublish, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FixedFormatExtClassPtr);
	}
}
