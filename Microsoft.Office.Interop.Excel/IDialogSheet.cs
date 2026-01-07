using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000162 RID: 354
	[TypeLibType(4112)]
	[Guid("000208AF-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IDialogSheet
	{
		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x06001656 RID: 5718
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x06001657 RID: 5719
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06001658 RID: 5720
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001659 RID: 5721
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x0600165A RID: 5722
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x0600165B RID: 5723
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x0600165C RID: 5724
		[DispId(1373)]
		string CodeName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x0600165D RID: 5725
		// (set) Token: 0x0600165E RID: 5726
		[DispId(-2147418112)]
		string _CodeName { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x0600165F RID: 5727
		[DispId(486)]
		int Index { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001660 RID: 5728
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Move([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Before, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object After);

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06001661 RID: 5729
		// (set) Token: 0x06001662 RID: 5730
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06001663 RID: 5731
		[DispId(502)]
		object Next { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06001664 RID: 5732
		// (set) Token: 0x06001665 RID: 5733
		[DispId(628)]
		string OnDoubleClick { [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06001666 RID: 5734
		// (set) Token: 0x06001667 RID: 5735
		[DispId(1031)]
		string OnSheetActivate { [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x06001668 RID: 5736
		// (set) Token: 0x06001669 RID: 5737
		[DispId(1081)]
		string OnSheetDeactivate { [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x0600166A RID: 5738
		[DispId(998)]
		PageSetup PageSetup { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x0600166B RID: 5739
		[DispId(503)]
		object Previous { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600166C RID: 5740
		[LCIDConversion(7)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate);

		// Token: 0x0600166D RID: 5741
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintPreview([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object EnableChanges);

		// Token: 0x0600166E RID: 5742
		[LCIDConversion(5)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly);

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x0600166F RID: 5743
		[DispId(292)]
		bool ProtectContents { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06001670 RID: 5744
		[DispId(293)]
		bool ProtectDrawingObjects { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06001671 RID: 5745
		[DispId(1159)]
		bool ProtectionMode { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06001672 RID: 5746
		[DispId(294)]
		bool ProtectScenarios { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001673 RID: 5747
		[LCIDConversion(9)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout);

		// Token: 0x06001674 RID: 5748
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Replace);

		// Token: 0x06001675 RID: 5749
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Unprotect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password);

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06001676 RID: 5750
		// (set) Token: 0x06001677 RID: 5751
		[DispId(558)]
		XlSheetVisibility Visible { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06001678 RID: 5752
		[DispId(1377)]
		Shapes Shapes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001679 RID: 5753
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy29();

		// Token: 0x0600167A RID: 5754
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Arcs([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600167B RID: 5755
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy31();

		// Token: 0x0600167C RID: 5756
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy32();

		// Token: 0x0600167D RID: 5757
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Buttons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600167E RID: 5758
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy34();

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x0600167F RID: 5759
		// (set) Token: 0x06001680 RID: 5760
		[DispId(1424)]
		bool EnableCalculation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001681 RID: 5761
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy36();

		// Token: 0x06001682 RID: 5762
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ChartObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001683 RID: 5763
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object CheckBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x06001684 RID: 5764
		[LCIDConversion(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang);

		// Token: 0x06001685 RID: 5765
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy40();

		// Token: 0x06001686 RID: 5766
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy41();

		// Token: 0x06001687 RID: 5767
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy42();

		// Token: 0x06001688 RID: 5768
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy43();

		// Token: 0x06001689 RID: 5769
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy44();

		// Token: 0x0600168A RID: 5770
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy45();

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x0600168B RID: 5771
		// (set) Token: 0x0600168C RID: 5772
		[DispId(643)]
		bool DisplayAutomaticPageBreaks { [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600168D RID: 5773
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Drawings([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600168E RID: 5774
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DrawingObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600168F RID: 5775
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object DropDowns([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x06001690 RID: 5776
		// (set) Token: 0x06001691 RID: 5777
		[DispId(1156)]
		bool EnableAutoFilter { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06001692 RID: 5778
		// (set) Token: 0x06001693 RID: 5779
		[DispId(1425)]
		XlEnableSelection EnableSelection { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06001694 RID: 5780
		// (set) Token: 0x06001695 RID: 5781
		[DispId(1157)]
		bool EnableOutlining { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06001696 RID: 5782
		// (set) Token: 0x06001697 RID: 5783
		[DispId(1158)]
		bool EnablePivotTable { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001698 RID: 5784
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x06001699 RID: 5785
		[LCIDConversion(1)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x0600169A RID: 5786
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy56();

		// Token: 0x0600169B RID: 5787
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetAllPageBreaks();

		// Token: 0x0600169C RID: 5788
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object GroupBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600169D RID: 5789
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object GroupObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600169E RID: 5790
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Labels([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x0600169F RID: 5791
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Lines([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060016A0 RID: 5792
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ListBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x060016A1 RID: 5793
		[DispId(442)]
		Names Names { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060016A2 RID: 5794
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object OLEObjects([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060016A3 RID: 5795
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy65();

		// Token: 0x060016A4 RID: 5796
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy66();

		// Token: 0x060016A5 RID: 5797
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy67();

		// Token: 0x060016A6 RID: 5798
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object OptionButtons([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060016A7 RID: 5799
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy69();

		// Token: 0x060016A8 RID: 5800
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Ovals([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060016A9 RID: 5801
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Paste([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Destination, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link);

		// Token: 0x060016AA RID: 5802
		[TypeLibFunc(1088)]
		[LCIDConversion(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconLabel);

		// Token: 0x060016AB RID: 5803
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Pictures([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060016AC RID: 5804
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy74();

		// Token: 0x060016AD RID: 5805
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy75();

		// Token: 0x060016AE RID: 5806
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy76();

		// Token: 0x060016AF RID: 5807
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Rectangles([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060016B0 RID: 5808
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy78();

		// Token: 0x060016B1 RID: 5809
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy79();

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x060016B2 RID: 5810
		// (set) Token: 0x060016B3 RID: 5811
		[DispId(1433)]
		string ScrollArea { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060016B4 RID: 5812
		[LCIDConversion(1)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object ScrollBars([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060016B5 RID: 5813
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy82();

		// Token: 0x060016B6 RID: 5814
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy83();

		// Token: 0x060016B7 RID: 5815
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object Spinners([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060016B8 RID: 5816
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy85();

		// Token: 0x060016B9 RID: 5817
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy86();

		// Token: 0x060016BA RID: 5818
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object TextBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x060016BB RID: 5819
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy88();

		// Token: 0x060016BC RID: 5820
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy89();

		// Token: 0x060016BD RID: 5821
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy90();

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x060016BE RID: 5822
		[DispId(1418)]
		HPageBreaks HPageBreaks { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x060016BF RID: 5823
		[DispId(1419)]
		VPageBreaks VPageBreaks { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x060016C0 RID: 5824
		[DispId(1434)]
		QueryTables QueryTables { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x060016C1 RID: 5825
		// (set) Token: 0x060016C2 RID: 5826
		[DispId(1435)]
		bool DisplayPageBreaks { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x060016C3 RID: 5827
		[DispId(575)]
		Comments Comments { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x060016C4 RID: 5828
		[DispId(1393)]
		Hyperlinks Hyperlinks { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060016C5 RID: 5829
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearCircles();

		// Token: 0x060016C6 RID: 5830
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CircleInvalid();

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x060016C7 RID: 5831
		// (set) Token: 0x060016C8 RID: 5832
		[DispId(648)]
		int _DisplayRightToLeft { [TypeLibFunc(1088)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x060016C9 RID: 5833
		[DispId(793)]
		AutoFilter AutoFilter { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x060016CA RID: 5834
		// (set) Token: 0x060016CB RID: 5835
		[DispId(1774)]
		bool DisplayRightToLeft { [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x060016CC RID: 5836
		[DispId(1816)]
		Scripts Scripts { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060016CD RID: 5837
		[LCIDConversion(8)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOut([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x060016CE RID: 5838
		[TypeLibFunc(1088)]
		[LCIDConversion(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _CheckSpelling([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlwaysSuggest, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellLang, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreFinalYaa, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SpellScript);

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x060016CF RID: 5839
		[DispId(1041)]
		Tab Tab { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x060016D0 RID: 5840
		[DispId(2021)]
		MsoEnvelope MailEnvelope { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060016D1 RID: 5841
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SaveAs([MarshalAs(UnmanagedType.BStr)] [In] string Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFormat, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object WriteResPassword, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ReadOnlyRecommended, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CreateBackup, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AddToMru, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextCodepage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object TextVisualLayout, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Local);

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x060016D2 RID: 5842
		[DispId(2030)]
		CustomProperties CustomProperties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x060016D3 RID: 5843
		[DispId(2016)]
		SmartTags SmartTags { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x060016D4 RID: 5844
		[DispId(176)]
		Protection Protection { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060016D5 RID: 5845
		[LCIDConversion(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PasteSpecial([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Link, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DisplayAsIcon, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconFileName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IconLabel, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NoHTMLFormatting);

		// Token: 0x060016D6 RID: 5846
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Protect([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DrawingObjects, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Contents, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scenarios, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UserInterfaceOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingCells, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFormattingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowInsertingHyperlinks, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowDeletingColumns, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowDeletingRows, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowSorting, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowFiltering, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AllowUsingPivotTables);

		// Token: 0x060016D7 RID: 5847
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy113();

		// Token: 0x060016D8 RID: 5848
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy114();

		// Token: 0x060016D9 RID: 5849
		[TypeLibFunc(1089)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void _Dummy115();

		// Token: 0x060016DA RID: 5850
		[MethodImpl(MethodImplOptions.InternalCall)]
		void PrintOutEx([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Copies, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Preview, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ActivePrinter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrintToFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Collate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object PrToFileName);

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x060016DB RID: 5851
		// (set) Token: 0x060016DC RID: 5852
		[DispId(2511)]
		bool EnableFormatConditionsCalculation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x060016DD RID: 5853
		[DispId(880)]
		Sort Sort { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060016DE RID: 5854
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ExportAsFixedFormat([In] XlFixedFormatType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Quality, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IncludeDocProperties, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnorePrintAreas, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object From, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object To, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object OpenAfterPublish, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FixedFormatExtClassPtr);

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x060016DF RID: 5855
		// (set) Token: 0x060016E0 RID: 5856
		[DispId(857)]
		object DefaultButton { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x060016E1 RID: 5857
		[DispId(839)]
		DialogFrame DialogFrame { [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060016E2 RID: 5858
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object EditBoxes([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x060016E3 RID: 5859
		// (set) Token: 0x060016E4 RID: 5860
		[DispId(814)]
		object Focus { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x060016E5 RID: 5861
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Hide([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Cancel);

		// Token: 0x060016E6 RID: 5862
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool Show();
	}
}
