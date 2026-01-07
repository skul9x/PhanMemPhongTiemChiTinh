using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;
using Microsoft.Vbe.Interop;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200033A RID: 826
	[ComSourceInterfaces("Microsoft.Office.Interop.Excel.AppEvents\0\0")]
	[DefaultMember("_Default")]
	[Guid("00024500-0000-0000-C000-000000000046")]
	[TypeLibType(2)]
	[ClassInterface(0)]
	[ComImport]
	public class ApplicationClass : _Application, Application, AppEvents_Event
	{
		// Token: 0x060041D1 RID: 16849
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern ApplicationClass();

		// Token: 0x170021AB RID: 8619
		// (get) Token: 0x060041D2 RID: 16850
		[DispId(148)]
		public virtual extern Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021AC RID: 8620
		// (get) Token: 0x060041D3 RID: 16851
		[DispId(149)]
		public virtual extern XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170021AD RID: 8621
		// (get) Token: 0x060041D4 RID: 16852
		[DispId(150)]
		public virtual extern Application Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021AE RID: 8622
		// (get) Token: 0x060041D5 RID: 16853
		[DispId(305)]
		public virtual extern Range ActiveCell { [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021AF RID: 8623
		// (get) Token: 0x060041D6 RID: 16854
		[DispId(183)]
		public virtual extern Chart ActiveChart { [DispId(183)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021B0 RID: 8624
		// (get) Token: 0x060041D7 RID: 16855
		[DispId(815)]
		public virtual extern DialogSheet ActiveDialog { [DispId(815)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021B1 RID: 8625
		// (get) Token: 0x060041D8 RID: 16856
		[DispId(758)]
		public virtual extern MenuBar ActiveMenuBar { [TypeLibFunc(64)] [DispId(758)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021B2 RID: 8626
		// (get) Token: 0x060041D9 RID: 16857
		// (set) Token: 0x060041DA RID: 16858
		[DispId(306)]
		public virtual extern string ActivePrinter { [LCIDConversion(0)] [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170021B3 RID: 8627
		// (get) Token: 0x060041DB RID: 16859
		[DispId(307)]
		public virtual extern object ActiveSheet { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170021B4 RID: 8628
		// (get) Token: 0x060041DC RID: 16860
		[DispId(759)]
		public virtual extern Window ActiveWindow { [DispId(759)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021B5 RID: 8629
		// (get) Token: 0x060041DD RID: 16861
		[DispId(308)]
		public virtual extern Workbook ActiveWorkbook { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021B6 RID: 8630
		// (get) Token: 0x060041DE RID: 16862
		[DispId(549)]
		public virtual extern AddIns AddIns { [DispId(549)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021B7 RID: 8631
		// (get) Token: 0x060041DF RID: 16863
		[DispId(1438)]
		public virtual extern Assistant Assistant { [DispId(1438)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060041E0 RID: 16864
		[LCIDConversion(0)]
		[DispId(279)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Calculate();

		// Token: 0x170021B8 RID: 8632
		// (get) Token: 0x060041E1 RID: 16865
		[DispId(238)]
		public virtual extern Range Cells { [DispId(238)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021B9 RID: 8633
		// (get) Token: 0x060041E2 RID: 16866
		[DispId(121)]
		public virtual extern Sheets Charts { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021BA RID: 8634
		// (get) Token: 0x060041E3 RID: 16867
		[DispId(241)]
		public virtual extern Range Columns { [DispId(241)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021BB RID: 8635
		// (get) Token: 0x060041E4 RID: 16868
		[DispId(1439)]
		public virtual extern CommandBars CommandBars { [DispId(1439)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021BC RID: 8636
		// (get) Token: 0x060041E5 RID: 16869
		[DispId(332)]
		public virtual extern int DDEAppReturnCode { [LCIDConversion(0)] [DispId(332)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060041E6 RID: 16870
		[DispId(333)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEExecute([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x060041E7 RID: 16871
		[DispId(334)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int DDEInitiate([MarshalAs(UnmanagedType.BStr)] [In] string App, [MarshalAs(UnmanagedType.BStr)] [In] string Topic);

		// Token: 0x060041E8 RID: 16872
		[DispId(335)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEPoke([In] int Channel, [MarshalAs(UnmanagedType.Struct)] [In] object Item, [MarshalAs(UnmanagedType.Struct)] [In] object Data);

		// Token: 0x060041E9 RID: 16873
		[LCIDConversion(2)]
		[DispId(336)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object DDERequest([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item);

		// Token: 0x060041EA RID: 16874
		[LCIDConversion(1)]
		[DispId(337)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDETerminate([In] int Channel);

		// Token: 0x170021BD RID: 8637
		// (get) Token: 0x060041EB RID: 16875
		[DispId(764)]
		public virtual extern Sheets DialogSheets { [TypeLibFunc(64)] [DispId(764)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060041EC RID: 16876
		[DispId(1)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x060041ED RID: 16877
		[TypeLibFunc(1024)]
		[DispId(-5)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x060041EE RID: 16878
		[DispId(350)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object ExecuteExcel4Macro([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x060041EF RID: 16879
		[DispId(766)]
		[LCIDConversion(30)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range Intersect([MarshalAs(UnmanagedType.Interface)] [In] Range Arg1, [MarshalAs(UnmanagedType.Interface)] [In] Range Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x170021BE RID: 8638
		// (get) Token: 0x060041F0 RID: 16880
		[DispId(589)]
		public virtual extern MenuBars MenuBars { [TypeLibFunc(64)] [DispId(589)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021BF RID: 8639
		// (get) Token: 0x060041F1 RID: 16881
		[DispId(582)]
		public virtual extern Modules Modules { [DispId(582)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021C0 RID: 8640
		// (get) Token: 0x060041F2 RID: 16882
		[DispId(442)]
		public virtual extern Names Names { [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021C1 RID: 8641
		// (get) Token: 0x060041F3 RID: 16883
		[DispId(197)]
		public virtual extern Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021C2 RID: 8642
		// (get) Token: 0x060041F4 RID: 16884
		[DispId(258)]
		public virtual extern Range Rows { [DispId(258)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060041F5 RID: 16885
		[DispId(259)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Run([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Macro, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x060041F6 RID: 16886
		[TypeLibFunc(1024)]
		[DispId(806)]
		[LCIDConversion(31)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object _Run2([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Macro, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x170021C3 RID: 8643
		// (get) Token: 0x060041F7 RID: 16887
		[DispId(147)]
		public virtual extern object Selection { [LCIDConversion(0)] [DispId(147)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060041F8 RID: 16888
		[DispId(383)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendKeys([MarshalAs(UnmanagedType.Struct)] [In] object Keys, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Wait);

		// Token: 0x170021C4 RID: 8644
		// (get) Token: 0x060041F9 RID: 16889
		[DispId(485)]
		public virtual extern Sheets Sheets { [DispId(485)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021C5 RID: 8645
		// (get) Token: 0x060041FA RID: 16890
		[DispId(776)]
		public virtual extern Menu ShortcutMenus { [TypeLibFunc(64)] [DispId(776)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021C6 RID: 8646
		// (get) Token: 0x060041FB RID: 16891
		[DispId(778)]
		public virtual extern Workbook ThisWorkbook { [DispId(778)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021C7 RID: 8647
		// (get) Token: 0x060041FC RID: 16892
		[DispId(552)]
		public virtual extern Toolbars Toolbars { [TypeLibFunc(64)] [DispId(552)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060041FD RID: 16893
		[DispId(779)]
		[LCIDConversion(30)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range Union([MarshalAs(UnmanagedType.Interface)] [In] Range Arg1, [MarshalAs(UnmanagedType.Interface)] [In] Range Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x170021C8 RID: 8648
		// (get) Token: 0x060041FE RID: 16894
		[DispId(430)]
		public virtual extern Windows Windows { [DispId(430)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021C9 RID: 8649
		// (get) Token: 0x060041FF RID: 16895
		[DispId(572)]
		public virtual extern Workbooks Workbooks { [DispId(572)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021CA RID: 8650
		// (get) Token: 0x06004200 RID: 16896
		[DispId(1440)]
		public virtual extern WorksheetFunction WorksheetFunction { [DispId(1440)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021CB RID: 8651
		// (get) Token: 0x06004201 RID: 16897
		[DispId(494)]
		public virtual extern Sheets Worksheets { [DispId(494)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021CC RID: 8652
		// (get) Token: 0x06004202 RID: 16898
		[DispId(581)]
		public virtual extern Sheets Excel4IntlMacroSheets { [DispId(581)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021CD RID: 8653
		// (get) Token: 0x06004203 RID: 16899
		[DispId(579)]
		public virtual extern Sheets Excel4MacroSheets { [DispId(579)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004204 RID: 16900
		[DispId(1095)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ActivateMicrosoftApp([In] XlMSApplication Index);

		// Token: 0x06004205 RID: 16901
		[TypeLibFunc(64)]
		[DispId(216)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddChartAutoFormat([MarshalAs(UnmanagedType.Struct)] [In] object Chart, [MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description);

		// Token: 0x06004206 RID: 16902
		[DispId(780)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void AddCustomList([MarshalAs(UnmanagedType.Struct)] [In] object ListArray, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ByRow);

		// Token: 0x170021CE RID: 8654
		// (get) Token: 0x06004207 RID: 16903
		// (set) Token: 0x06004208 RID: 16904
		[DispId(930)]
		public virtual extern bool AlertBeforeOverwriting { [DispId(930)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(930)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021CF RID: 8655
		// (get) Token: 0x06004209 RID: 16905
		// (set) Token: 0x0600420A RID: 16906
		[DispId(313)]
		public virtual extern string AltStartupPath { [LCIDConversion(0)] [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(313)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170021D0 RID: 8656
		// (get) Token: 0x0600420B RID: 16907
		// (set) Token: 0x0600420C RID: 16908
		[DispId(992)]
		public virtual extern bool AskToUpdateLinks { [DispId(992)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(992)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021D1 RID: 8657
		// (get) Token: 0x0600420D RID: 16909
		// (set) Token: 0x0600420E RID: 16910
		[DispId(1180)]
		public virtual extern bool EnableAnimations { [DispId(1180)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(1180)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021D2 RID: 8658
		// (get) Token: 0x0600420F RID: 16911
		[DispId(1145)]
		public virtual extern AutoCorrect AutoCorrect { [DispId(1145)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021D3 RID: 8659
		// (get) Token: 0x06004210 RID: 16912
		[DispId(314)]
		public virtual extern int Build { [LCIDConversion(0)] [DispId(314)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170021D4 RID: 8660
		// (get) Token: 0x06004211 RID: 16913
		// (set) Token: 0x06004212 RID: 16914
		[DispId(315)]
		public virtual extern bool CalculateBeforeSave { [DispId(315)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(315)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021D5 RID: 8661
		// (get) Token: 0x06004213 RID: 16915
		// (set) Token: 0x06004214 RID: 16916
		[DispId(316)]
		public virtual extern XlCalculation Calculation { [DispId(316)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(316)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021D6 RID: 8662
		// (get) Token: 0x06004215 RID: 16917
		[DispId(317)]
		public virtual extern object Caller { [DispId(317)] [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170021D7 RID: 8663
		// (get) Token: 0x06004216 RID: 16918
		[DispId(318)]
		public virtual extern bool CanPlaySounds { [DispId(318)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170021D8 RID: 8664
		// (get) Token: 0x06004217 RID: 16919
		[DispId(319)]
		public virtual extern bool CanRecordSounds { [LCIDConversion(0)] [DispId(319)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170021D9 RID: 8665
		// (get) Token: 0x06004218 RID: 16920
		// (set) Token: 0x06004219 RID: 16921
		[DispId(139)]
		public virtual extern string Caption { [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(139)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170021DA RID: 8666
		// (get) Token: 0x0600421A RID: 16922
		// (set) Token: 0x0600421B RID: 16923
		[DispId(320)]
		public virtual extern bool CellDragAndDrop { [LCIDConversion(0)] [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(320)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600421C RID: 16924
		[LCIDConversion(1)]
		[DispId(1086)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern double CentimetersToPoints([In] double Centimeters);

		// Token: 0x0600421D RID: 16925
		[DispId(505)]
		[LCIDConversion(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool CheckSpelling([MarshalAs(UnmanagedType.BStr)] [In] string Word, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object CustomDictionary, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object IgnoreUppercase);

		// Token: 0x170021DB RID: 8667
		// (get) Token: 0x0600421E RID: 16926
		[DispId(321)]
		public virtual extern object ClipboardFormats { [LCIDConversion(1)] [DispId(321)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170021DC RID: 8668
		// (get) Token: 0x0600421F RID: 16927
		// (set) Token: 0x06004220 RID: 16928
		[DispId(322)]
		public virtual extern bool DisplayClipboardWindow { [LCIDConversion(0)] [DispId(322)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(322)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021DD RID: 8669
		// (get) Token: 0x06004221 RID: 16929
		// (set) Token: 0x06004222 RID: 16930
		[DispId(365)]
		public virtual extern bool ColorButtons { [DispId(365)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(365)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021DE RID: 8670
		// (get) Token: 0x06004223 RID: 16931
		// (set) Token: 0x06004224 RID: 16932
		[DispId(323)]
		public virtual extern XlCommandUnderlines CommandUnderlines { [DispId(323)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(323)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021DF RID: 8671
		// (get) Token: 0x06004225 RID: 16933
		// (set) Token: 0x06004226 RID: 16934
		[DispId(324)]
		public virtual extern bool ConstrainNumeric { [LCIDConversion(0)] [DispId(324)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(324)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004227 RID: 16935
		[LCIDConversion(5)]
		[DispId(325)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object ConvertFormula([MarshalAs(UnmanagedType.Struct)] [In] object Formula, [In] XlReferenceStyle FromReferenceStyle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToReferenceStyle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ToAbsolute, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object RelativeTo);

		// Token: 0x170021E0 RID: 8672
		// (get) Token: 0x06004228 RID: 16936
		// (set) Token: 0x06004229 RID: 16937
		[DispId(991)]
		public virtual extern bool CopyObjectsWithCells { [DispId(991)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(991)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021E1 RID: 8673
		// (get) Token: 0x0600422A RID: 16938
		// (set) Token: 0x0600422B RID: 16939
		[DispId(1161)]
		public virtual extern XlMousePointer Cursor { [LCIDConversion(0)] [DispId(1161)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1161)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021E2 RID: 8674
		// (get) Token: 0x0600422C RID: 16940
		[DispId(787)]
		public virtual extern int CustomListCount { [DispId(787)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170021E3 RID: 8675
		// (get) Token: 0x0600422D RID: 16941
		// (set) Token: 0x0600422E RID: 16942
		[DispId(330)]
		public virtual extern XlCutCopyMode CutCopyMode { [DispId(330)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(330)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021E4 RID: 8676
		// (get) Token: 0x0600422F RID: 16943
		// (set) Token: 0x06004230 RID: 16944
		[DispId(331)]
		public virtual extern int DataEntryMode { [LCIDConversion(0)] [DispId(331)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(331)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004231 RID: 16945
		[DispId(1782)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy1([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4);

		// Token: 0x06004232 RID: 16946
		[TypeLibFunc(64)]
		[DispId(1783)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy2([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8);

		// Token: 0x06004233 RID: 16947
		[TypeLibFunc(64)]
		[DispId(1784)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy3();

		// Token: 0x06004234 RID: 16948
		[TypeLibFunc(64)]
		[DispId(1785)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy4([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15);

		// Token: 0x06004235 RID: 16949
		[TypeLibFunc(64)]
		[DispId(1786)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy5([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13);

		// Token: 0x06004236 RID: 16950
		[DispId(1787)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy6();

		// Token: 0x06004237 RID: 16951
		[DispId(1788)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy7();

		// Token: 0x06004238 RID: 16952
		[TypeLibFunc(64)]
		[DispId(1789)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy8([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1);

		// Token: 0x06004239 RID: 16953
		[DispId(1790)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy9();

		// Token: 0x0600423A RID: 16954
		[TypeLibFunc(64)]
		[DispId(1791)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Dummy10([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object arg);

		// Token: 0x0600423B RID: 16955
		[TypeLibFunc(64)]
		[DispId(1792)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Dummy11();

		// Token: 0x170021E5 RID: 8677
		// (get) Token: 0x0600423C RID: 16956
		[DispId(0)]
		[IndexerName("_Default")]
		public virtual extern string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170021E6 RID: 8678
		// (get) Token: 0x0600423D RID: 16957
		// (set) Token: 0x0600423E RID: 16958
		[DispId(1038)]
		public virtual extern string DefaultFilePath { [LCIDConversion(0)] [DispId(1038)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1038)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600423F RID: 16959
		[TypeLibFunc(64)]
		[DispId(217)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DeleteChartAutoFormat([MarshalAs(UnmanagedType.BStr)] [In] string Name);

		// Token: 0x06004240 RID: 16960
		[LCIDConversion(1)]
		[DispId(783)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DeleteCustomList([In] int ListNum);

		// Token: 0x170021E7 RID: 8679
		// (get) Token: 0x06004241 RID: 16961
		[DispId(761)]
		public virtual extern Dialogs Dialogs { [DispId(761)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021E8 RID: 8680
		// (get) Token: 0x06004242 RID: 16962
		// (set) Token: 0x06004243 RID: 16963
		[DispId(343)]
		public virtual extern bool DisplayAlerts { [LCIDConversion(0)] [DispId(343)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(343)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021E9 RID: 8681
		// (get) Token: 0x06004244 RID: 16964
		// (set) Token: 0x06004245 RID: 16965
		[DispId(344)]
		public virtual extern bool DisplayFormulaBar { [LCIDConversion(0)] [DispId(344)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(344)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021EA RID: 8682
		// (get) Token: 0x06004246 RID: 16966
		// (set) Token: 0x06004247 RID: 16967
		[DispId(1061)]
		public virtual extern bool DisplayFullScreen { [LCIDConversion(0)] [DispId(1061)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1061)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021EB RID: 8683
		// (get) Token: 0x06004248 RID: 16968
		// (set) Token: 0x06004249 RID: 16969
		[DispId(345)]
		public virtual extern bool DisplayNoteIndicator { [DispId(345)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(345)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021EC RID: 8684
		// (get) Token: 0x0600424A RID: 16970
		// (set) Token: 0x0600424B RID: 16971
		[DispId(1196)]
		public virtual extern XlCommentDisplayMode DisplayCommentIndicator { [DispId(1196)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1196)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021ED RID: 8685
		// (get) Token: 0x0600424C RID: 16972
		// (set) Token: 0x0600424D RID: 16973
		[DispId(927)]
		public virtual extern bool DisplayExcel4Menus { [LCIDConversion(0)] [DispId(927)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(927)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021EE RID: 8686
		// (get) Token: 0x0600424E RID: 16974
		// (set) Token: 0x0600424F RID: 16975
		[DispId(926)]
		public virtual extern bool DisplayRecentFiles { [DispId(926)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(926)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021EF RID: 8687
		// (get) Token: 0x06004250 RID: 16976
		// (set) Token: 0x06004251 RID: 16977
		[DispId(346)]
		public virtual extern bool DisplayScrollBars { [DispId(346)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(346)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021F0 RID: 8688
		// (get) Token: 0x06004252 RID: 16978
		// (set) Token: 0x06004253 RID: 16979
		[DispId(347)]
		public virtual extern bool DisplayStatusBar { [LCIDConversion(0)] [DispId(347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004254 RID: 16980
		[LCIDConversion(0)]
		[DispId(349)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoubleClick();

		// Token: 0x170021F1 RID: 8689
		// (get) Token: 0x06004255 RID: 16981
		// (set) Token: 0x06004256 RID: 16982
		[DispId(929)]
		public virtual extern bool EditDirectlyInCell { [LCIDConversion(0)] [DispId(929)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(929)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021F2 RID: 8690
		// (get) Token: 0x06004257 RID: 16983
		// (set) Token: 0x06004258 RID: 16984
		[DispId(1179)]
		public virtual extern bool EnableAutoComplete { [DispId(1179)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1179)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021F3 RID: 8691
		// (get) Token: 0x06004259 RID: 16985
		// (set) Token: 0x0600425A RID: 16986
		[DispId(1096)]
		public virtual extern XlEnableCancelKey EnableCancelKey { [LCIDConversion(0)] [DispId(1096)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(1096)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021F4 RID: 8692
		// (get) Token: 0x0600425B RID: 16987
		// (set) Token: 0x0600425C RID: 16988
		[DispId(1197)]
		public virtual extern bool EnableSound { [DispId(1197)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1197)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021F5 RID: 8693
		// (get) Token: 0x0600425D RID: 16989
		// (set) Token: 0x0600425E RID: 16990
		[DispId(1064)]
		public virtual extern bool EnableTipWizard { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(1064)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1064)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021F6 RID: 8694
		// (get) Token: 0x0600425F RID: 16991
		[DispId(931)]
		public virtual extern object FileConverters { [LCIDConversion(2)] [DispId(931)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170021F7 RID: 8695
		// (get) Token: 0x06004260 RID: 16992
		[DispId(1200)]
		public virtual extern FileSearch FileSearch { [TypeLibFunc(64)] [DispId(1200)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170021F8 RID: 8696
		// (get) Token: 0x06004261 RID: 16993
		[DispId(1201)]
		public virtual extern IFind FileFind { [DispId(1201)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004262 RID: 16994
		[DispId(1068)]
		[TypeLibFunc(1088)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _FindFile();

		// Token: 0x170021F9 RID: 8697
		// (get) Token: 0x06004263 RID: 16995
		// (set) Token: 0x06004264 RID: 16996
		[DispId(351)]
		public virtual extern bool FixedDecimal { [DispId(351)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(351)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021FA RID: 8698
		// (get) Token: 0x06004265 RID: 16997
		// (set) Token: 0x06004266 RID: 16998
		[DispId(352)]
		public virtual extern int FixedDecimalPlaces { [DispId(352)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(352)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004267 RID: 16999
		[LCIDConversion(1)]
		[DispId(786)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object GetCustomListContents([In] int ListNum);

		// Token: 0x06004268 RID: 17000
		[LCIDConversion(1)]
		[DispId(785)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int GetCustomListNum([MarshalAs(UnmanagedType.Struct)] [In] object ListArray);

		// Token: 0x06004269 RID: 17001
		[LCIDConversion(5)]
		[DispId(1075)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object GetOpenFilename([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFilter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FilterIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ButtonText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MultiSelect);

		// Token: 0x0600426A RID: 17002
		[DispId(1076)]
		[LCIDConversion(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object GetSaveAsFilename([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object InitialFilename, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FileFilter, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FilterIndex, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ButtonText);

		// Token: 0x0600426B RID: 17003
		[LCIDConversion(2)]
		[DispId(475)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Goto([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Reference, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Scroll);

		// Token: 0x170021FB RID: 8699
		// (get) Token: 0x0600426C RID: 17004
		// (set) Token: 0x0600426D RID: 17005
		[DispId(123)]
		public virtual extern double Height { [DispId(123)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600426E RID: 17006
		[LCIDConversion(2)]
		[DispId(354)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Help([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpContextID);

		// Token: 0x170021FC RID: 8700
		// (get) Token: 0x0600426F RID: 17007
		// (set) Token: 0x06004270 RID: 17008
		[DispId(356)]
		public virtual extern bool IgnoreRemoteRequests { [DispId(356)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(356)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004271 RID: 17009
		[DispId(1087)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern double InchesToPoints([In] double Inches);

		// Token: 0x06004272 RID: 17010
		[DispId(357)]
		[LCIDConversion(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object InputBox([MarshalAs(UnmanagedType.BStr)] [In] string Prompt, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Title, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Default, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Left, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Top, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpFile, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpContextID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type);

		// Token: 0x170021FD RID: 8701
		// (get) Token: 0x06004273 RID: 17011
		// (set) Token: 0x06004274 RID: 17012
		[DispId(361)]
		public virtual extern bool Interactive { [LCIDConversion(0)] [DispId(361)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(361)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170021FE RID: 8702
		// (get) Token: 0x06004275 RID: 17013
		[DispId(362)]
		public virtual extern object International { [DispId(362)] [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170021FF RID: 8703
		// (get) Token: 0x06004276 RID: 17014
		// (set) Token: 0x06004277 RID: 17015
		[DispId(363)]
		public virtual extern bool Iteration { [DispId(363)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(363)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002200 RID: 8704
		// (get) Token: 0x06004278 RID: 17016
		// (set) Token: 0x06004279 RID: 17017
		[DispId(364)]
		public virtual extern bool LargeButtons { [TypeLibFunc(64)] [DispId(364)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(364)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002201 RID: 8705
		// (get) Token: 0x0600427A RID: 17018
		// (set) Token: 0x0600427B RID: 17019
		[DispId(127)]
		public virtual extern double Left { [LCIDConversion(0)] [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(127)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002202 RID: 8706
		// (get) Token: 0x0600427C RID: 17020
		[DispId(366)]
		public virtual extern string LibraryPath { [LCIDConversion(0)] [DispId(366)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600427D RID: 17021
		[DispId(1135)]
		[LCIDConversion(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void MacroOptions([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Macro, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Description, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasMenu, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object MenuText, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HasShortcutKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object ShortcutKey, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Category, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object StatusBar, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpContextID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object HelpFile);

		// Token: 0x0600427E RID: 17022
		[LCIDConversion(0)]
		[DispId(945)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void MailLogoff();

		// Token: 0x0600427F RID: 17023
		[LCIDConversion(3)]
		[DispId(943)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void MailLogon([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Password, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object DownloadNewMail);

		// Token: 0x17002203 RID: 8707
		// (get) Token: 0x06004280 RID: 17024
		[DispId(942)]
		public virtual extern object MailSession { [DispId(942)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17002204 RID: 8708
		// (get) Token: 0x06004281 RID: 17025
		[DispId(971)]
		public virtual extern XlMailSystem MailSystem { [DispId(971)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002205 RID: 8709
		// (get) Token: 0x06004282 RID: 17026
		[DispId(367)]
		public virtual extern bool MathCoprocessorAvailable { [LCIDConversion(0)] [DispId(367)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002206 RID: 8710
		// (get) Token: 0x06004283 RID: 17027
		// (set) Token: 0x06004284 RID: 17028
		[DispId(368)]
		public virtual extern double MaxChange { [DispId(368)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(368)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002207 RID: 8711
		// (get) Token: 0x06004285 RID: 17029
		// (set) Token: 0x06004286 RID: 17030
		[DispId(369)]
		public virtual extern int MaxIterations { [DispId(369)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(369)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002208 RID: 8712
		// (get) Token: 0x06004287 RID: 17031
		[DispId(370)]
		public virtual extern int MemoryFree { [DispId(370)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002209 RID: 8713
		// (get) Token: 0x06004288 RID: 17032
		[DispId(371)]
		public virtual extern int MemoryTotal { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(371)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700220A RID: 8714
		// (get) Token: 0x06004289 RID: 17033
		[DispId(372)]
		public virtual extern int MemoryUsed { [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(372)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700220B RID: 8715
		// (get) Token: 0x0600428A RID: 17034
		[DispId(373)]
		public virtual extern bool MouseAvailable { [DispId(373)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700220C RID: 8716
		// (get) Token: 0x0600428B RID: 17035
		// (set) Token: 0x0600428C RID: 17036
		[DispId(374)]
		public virtual extern bool MoveAfterReturn { [DispId(374)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(374)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700220D RID: 8717
		// (get) Token: 0x0600428D RID: 17037
		// (set) Token: 0x0600428E RID: 17038
		[DispId(1144)]
		public virtual extern XlDirection MoveAfterReturnDirection { [LCIDConversion(0)] [DispId(1144)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1144)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700220E RID: 8718
		// (get) Token: 0x0600428F RID: 17039
		[DispId(1202)]
		public virtual extern RecentFiles RecentFiles { [DispId(1202)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700220F RID: 8719
		// (get) Token: 0x06004290 RID: 17040
		[DispId(110)]
		public virtual extern string Name { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06004291 RID: 17041
		[DispId(972)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Workbook NextLetter();

		// Token: 0x17002210 RID: 8720
		// (get) Token: 0x06004292 RID: 17042
		[DispId(388)]
		public virtual extern string NetworkTemplatesPath { [LCIDConversion(0)] [DispId(388)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17002211 RID: 8721
		// (get) Token: 0x06004293 RID: 17043
		[DispId(1203)]
		public virtual extern ODBCErrors ODBCErrors { [DispId(1203)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002212 RID: 8722
		// (get) Token: 0x06004294 RID: 17044
		// (set) Token: 0x06004295 RID: 17045
		[DispId(1204)]
		public virtual extern int ODBCTimeout { [DispId(1204)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1204)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002213 RID: 8723
		// (get) Token: 0x06004296 RID: 17046
		// (set) Token: 0x06004297 RID: 17047
		[DispId(625)]
		public virtual extern string OnCalculate { [TypeLibFunc(64)] [DispId(625)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(625)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002214 RID: 8724
		// (get) Token: 0x06004298 RID: 17048
		// (set) Token: 0x06004299 RID: 17049
		[DispId(629)]
		public virtual extern string OnData { [DispId(629)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(629)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002215 RID: 8725
		// (get) Token: 0x0600429A RID: 17050
		// (set) Token: 0x0600429B RID: 17051
		[DispId(628)]
		public virtual extern string OnDoubleClick { [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(628)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(628)] [TypeLibFunc(64)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002216 RID: 8726
		// (get) Token: 0x0600429C RID: 17052
		// (set) Token: 0x0600429D RID: 17053
		[DispId(627)]
		public virtual extern string OnEntry { [TypeLibFunc(64)] [DispId(627)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(627)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600429E RID: 17054
		[LCIDConversion(2)]
		[DispId(626)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OnKey([MarshalAs(UnmanagedType.BStr)] [In] string Key, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Procedure);

		// Token: 0x0600429F RID: 17055
		[LCIDConversion(2)]
		[DispId(769)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OnRepeat([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.BStr)] [In] string Procedure);

		// Token: 0x17002217 RID: 8727
		// (get) Token: 0x060042A0 RID: 17056
		// (set) Token: 0x060042A1 RID: 17057
		[DispId(1031)]
		public virtual extern string OnSheetActivate { [DispId(1031)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1031)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002218 RID: 8728
		// (get) Token: 0x060042A2 RID: 17058
		// (set) Token: 0x060042A3 RID: 17059
		[DispId(1081)]
		public virtual extern string OnSheetDeactivate { [TypeLibFunc(64)] [DispId(1081)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1081)] [LCIDConversion(0)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x060042A4 RID: 17060
		[LCIDConversion(4)]
		[DispId(624)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OnTime([MarshalAs(UnmanagedType.Struct)] [In] object EarliestTime, [MarshalAs(UnmanagedType.BStr)] [In] string Procedure, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LatestTime, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Schedule);

		// Token: 0x060042A5 RID: 17061
		[DispId(770)]
		[LCIDConversion(2)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void OnUndo([MarshalAs(UnmanagedType.BStr)] [In] string Text, [MarshalAs(UnmanagedType.BStr)] [In] string Procedure);

		// Token: 0x17002219 RID: 8729
		// (get) Token: 0x060042A6 RID: 17062
		// (set) Token: 0x060042A7 RID: 17063
		[DispId(623)]
		public virtual extern string OnWindow { [LCIDConversion(0)] [DispId(623)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(623)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700221A RID: 8730
		// (get) Token: 0x060042A8 RID: 17064
		[DispId(375)]
		public virtual extern string OperatingSystem { [DispId(375)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700221B RID: 8731
		// (get) Token: 0x060042A9 RID: 17065
		[DispId(376)]
		public virtual extern string OrganizationName { [DispId(376)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700221C RID: 8732
		// (get) Token: 0x060042AA RID: 17066
		[DispId(291)]
		public virtual extern string Path { [LCIDConversion(0)] [DispId(291)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700221D RID: 8733
		// (get) Token: 0x060042AB RID: 17067
		[DispId(377)]
		public virtual extern string PathSeparator { [DispId(377)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700221E RID: 8734
		// (get) Token: 0x060042AC RID: 17068
		[DispId(378)]
		public virtual extern object PreviousSelections { [DispId(378)] [LCIDConversion(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700221F RID: 8735
		// (get) Token: 0x060042AD RID: 17069
		// (set) Token: 0x060042AE RID: 17070
		[DispId(1205)]
		public virtual extern bool PivotTableSelection { [DispId(1205)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1205)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002220 RID: 8736
		// (get) Token: 0x060042AF RID: 17071
		// (set) Token: 0x060042B0 RID: 17072
		[DispId(1062)]
		public virtual extern bool PromptForSummaryInfo { [LCIDConversion(0)] [DispId(1062)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(1062)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060042B1 RID: 17073
		[DispId(302)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Quit();

		// Token: 0x060042B2 RID: 17074
		[LCIDConversion(2)]
		[DispId(773)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void RecordMacro([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object BasicCode, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object XlmCode);

		// Token: 0x17002221 RID: 8737
		// (get) Token: 0x060042B3 RID: 17075
		[DispId(379)]
		public virtual extern bool RecordRelative { [DispId(379)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002222 RID: 8738
		// (get) Token: 0x060042B4 RID: 17076
		// (set) Token: 0x060042B5 RID: 17077
		[DispId(380)]
		public virtual extern XlReferenceStyle ReferenceStyle { [DispId(380)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(380)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002223 RID: 8739
		// (get) Token: 0x060042B6 RID: 17078
		[DispId(775)]
		public virtual extern object RegisteredFunctions { [LCIDConversion(2)] [DispId(775)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x060042B7 RID: 17079
		[DispId(30)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool RegisterXLL([MarshalAs(UnmanagedType.BStr)] [In] string Filename);

		// Token: 0x060042B8 RID: 17080
		[LCIDConversion(0)]
		[DispId(301)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Repeat();

		// Token: 0x060042B9 RID: 17081
		[DispId(928)]
		[TypeLibFunc(64)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void ResetTipWizard();

		// Token: 0x17002224 RID: 8740
		// (get) Token: 0x060042BA RID: 17082
		// (set) Token: 0x060042BB RID: 17083
		[DispId(1206)]
		public virtual extern bool RollZoom { [DispId(1206)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1206)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060042BC RID: 17084
		[TypeLibFunc(64)]
		[LCIDConversion(1)]
		[DispId(283)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Save([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename);

		// Token: 0x060042BD RID: 17085
		[LCIDConversion(1)]
		[DispId(212)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SaveWorkspace([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Filename);

		// Token: 0x17002225 RID: 8741
		// (get) Token: 0x060042BE RID: 17086
		// (set) Token: 0x060042BF RID: 17087
		[DispId(382)]
		public virtual extern bool ScreenUpdating { [DispId(382)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(382)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060042C0 RID: 17088
		[DispId(219)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SetDefaultChart([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object FormatName, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Gallery);

		// Token: 0x17002226 RID: 8742
		// (get) Token: 0x060042C1 RID: 17089
		// (set) Token: 0x060042C2 RID: 17090
		[DispId(993)]
		public virtual extern int SheetsInNewWorkbook { [LCIDConversion(0)] [DispId(993)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(993)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002227 RID: 8743
		// (get) Token: 0x060042C3 RID: 17091
		// (set) Token: 0x060042C4 RID: 17092
		[DispId(1207)]
		public virtual extern bool ShowChartTipNames { [DispId(1207)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1207)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002228 RID: 8744
		// (get) Token: 0x060042C5 RID: 17093
		// (set) Token: 0x060042C6 RID: 17094
		[DispId(1208)]
		public virtual extern bool ShowChartTipValues { [DispId(1208)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1208)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002229 RID: 8745
		// (get) Token: 0x060042C7 RID: 17095
		// (set) Token: 0x060042C8 RID: 17096
		[DispId(924)]
		public virtual extern string StandardFont { [LCIDConversion(0)] [DispId(924)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(924)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700222A RID: 8746
		// (get) Token: 0x060042C9 RID: 17097
		// (set) Token: 0x060042CA RID: 17098
		[DispId(925)]
		public virtual extern double StandardFontSize { [LCIDConversion(0)] [DispId(925)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(925)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700222B RID: 8747
		// (get) Token: 0x060042CB RID: 17099
		[DispId(385)]
		public virtual extern string StartupPath { [DispId(385)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700222C RID: 8748
		// (get) Token: 0x060042CC RID: 17100
		// (set) Token: 0x060042CD RID: 17101
		[DispId(386)]
		public virtual extern object StatusBar { [LCIDConversion(0)] [DispId(386)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(386)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700222D RID: 8749
		// (get) Token: 0x060042CE RID: 17102
		[DispId(381)]
		public virtual extern string TemplatesPath { [LCIDConversion(0)] [DispId(381)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700222E RID: 8750
		// (get) Token: 0x060042CF RID: 17103
		// (set) Token: 0x060042D0 RID: 17104
		[DispId(387)]
		public virtual extern bool ShowToolTips { [DispId(387)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(387)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700222F RID: 8751
		// (get) Token: 0x060042D1 RID: 17105
		// (set) Token: 0x060042D2 RID: 17106
		[DispId(126)]
		public virtual extern double Top { [LCIDConversion(0)] [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002230 RID: 8752
		// (get) Token: 0x060042D3 RID: 17107
		// (set) Token: 0x060042D4 RID: 17108
		[DispId(1209)]
		public virtual extern XlFileFormat DefaultSaveFormat { [DispId(1209)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1209)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002231 RID: 8753
		// (get) Token: 0x060042D5 RID: 17109
		// (set) Token: 0x060042D6 RID: 17110
		[DispId(310)]
		public virtual extern string TransitionMenuKey { [LCIDConversion(0)] [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(310)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002232 RID: 8754
		// (get) Token: 0x060042D7 RID: 17111
		// (set) Token: 0x060042D8 RID: 17112
		[DispId(311)]
		public virtual extern int TransitionMenuKeyAction { [DispId(311)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(311)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002233 RID: 8755
		// (get) Token: 0x060042D9 RID: 17113
		// (set) Token: 0x060042DA RID: 17114
		[DispId(312)]
		public virtual extern bool TransitionNavigKeys { [DispId(312)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(312)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060042DB RID: 17115
		[LCIDConversion(0)]
		[DispId(303)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Undo();

		// Token: 0x17002234 RID: 8756
		// (get) Token: 0x060042DC RID: 17116
		[DispId(389)]
		public virtual extern double UsableHeight { [LCIDConversion(0)] [DispId(389)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002235 RID: 8757
		// (get) Token: 0x060042DD RID: 17117
		[DispId(390)]
		public virtual extern double UsableWidth { [LCIDConversion(0)] [DispId(390)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002236 RID: 8758
		// (get) Token: 0x060042DE RID: 17118
		// (set) Token: 0x060042DF RID: 17119
		[DispId(1210)]
		public virtual extern bool UserControl { [DispId(1210)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1210)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002237 RID: 8759
		// (get) Token: 0x060042E0 RID: 17120
		// (set) Token: 0x060042E1 RID: 17121
		[DispId(391)]
		public virtual extern string UserName { [DispId(391)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(391)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002238 RID: 8760
		// (get) Token: 0x060042E2 RID: 17122
		[DispId(6)]
		public virtual extern string Value { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17002239 RID: 8761
		// (get) Token: 0x060042E3 RID: 17123
		[DispId(1211)]
		public virtual extern VBE VBE { [DispId(1211)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700223A RID: 8762
		// (get) Token: 0x060042E4 RID: 17124
		[DispId(392)]
		public virtual extern string Version { [LCIDConversion(0)] [DispId(392)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700223B RID: 8763
		// (get) Token: 0x060042E5 RID: 17125
		// (set) Token: 0x060042E6 RID: 17126
		[DispId(558)]
		public virtual extern bool Visible { [DispId(558)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(558)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060042E7 RID: 17127
		[LCIDConversion(1)]
		[DispId(788)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Volatile([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Volatile);

		// Token: 0x060042E8 RID: 17128
		[LCIDConversion(1)]
		[TypeLibFunc(1088)]
		[DispId(393)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _Wait([MarshalAs(UnmanagedType.Struct)] [In] object Time);

		// Token: 0x1700223C RID: 8764
		// (get) Token: 0x060042E9 RID: 17129
		// (set) Token: 0x060042EA RID: 17130
		[DispId(122)]
		public virtual extern double Width { [DispId(122)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700223D RID: 8765
		// (get) Token: 0x060042EB RID: 17131
		[DispId(395)]
		public virtual extern bool WindowsForPens { [LCIDConversion(0)] [DispId(395)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700223E RID: 8766
		// (get) Token: 0x060042EC RID: 17132
		// (set) Token: 0x060042ED RID: 17133
		[DispId(396)]
		public virtual extern XlWindowState WindowState { [LCIDConversion(0)] [DispId(396)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(396)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700223F RID: 8767
		// (get) Token: 0x060042EE RID: 17134
		// (set) Token: 0x060042EF RID: 17135
		[DispId(2)]
		public virtual extern int UILanguage { [TypeLibFunc(64)] [LCIDConversion(0)] [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [TypeLibFunc(64)] [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002240 RID: 8768
		// (get) Token: 0x060042F0 RID: 17136
		// (set) Token: 0x060042F1 RID: 17137
		[DispId(229)]
		public virtual extern int DefaultSheetDirection { [DispId(229)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(229)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002241 RID: 8769
		// (get) Token: 0x060042F2 RID: 17138
		// (set) Token: 0x060042F3 RID: 17139
		[DispId(232)]
		public virtual extern int CursorMovement { [LCIDConversion(0)] [DispId(232)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(232)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002242 RID: 8770
		// (get) Token: 0x060042F4 RID: 17140
		// (set) Token: 0x060042F5 RID: 17141
		[DispId(233)]
		public virtual extern bool ControlCharacters { [LCIDConversion(0)] [DispId(233)] [MethodImpl(MethodImplOptions.InternalCall)] get; [LCIDConversion(0)] [DispId(233)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060042F6 RID: 17142
		[DispId(169)]
		[LCIDConversion(30)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object _WSFunction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x17002243 RID: 8771
		// (get) Token: 0x060042F7 RID: 17143
		// (set) Token: 0x060042F8 RID: 17144
		[DispId(1212)]
		public virtual extern bool EnableEvents { [DispId(1212)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1212)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002244 RID: 8772
		// (get) Token: 0x060042F9 RID: 17145
		// (set) Token: 0x060042FA RID: 17146
		[DispId(1213)]
		public virtual extern bool DisplayInfoWindow { [DispId(1213)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; [TypeLibFunc(64)] [DispId(1213)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060042FB RID: 17147
		[DispId(1770)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool Wait([MarshalAs(UnmanagedType.Struct)] [In] object Time);

		// Token: 0x17002245 RID: 8773
		// (get) Token: 0x060042FC RID: 17148
		// (set) Token: 0x060042FD RID: 17149
		[DispId(1793)]
		public virtual extern bool ExtendList { [DispId(1793)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1793)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002246 RID: 8774
		// (get) Token: 0x060042FE RID: 17150
		[DispId(1794)]
		public virtual extern OLEDBErrors OLEDBErrors { [DispId(1794)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060042FF RID: 17151
		[DispId(1795)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string GetPhonetic([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Text);

		// Token: 0x17002247 RID: 8775
		// (get) Token: 0x06004300 RID: 17152
		[DispId(1796)]
		public virtual extern COMAddIns COMAddIns { [DispId(1796)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002248 RID: 8776
		// (get) Token: 0x06004301 RID: 17153
		[DispId(1797)]
		public virtual extern DefaultWebOptions DefaultWebOptions { [DispId(1797)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002249 RID: 8777
		// (get) Token: 0x06004302 RID: 17154
		[DispId(1798)]
		public virtual extern string ProductCode { [DispId(1798)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700224A RID: 8778
		// (get) Token: 0x06004303 RID: 17155
		[DispId(1799)]
		public virtual extern string UserLibraryPath { [DispId(1799)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700224B RID: 8779
		// (get) Token: 0x06004304 RID: 17156
		// (set) Token: 0x06004305 RID: 17157
		[DispId(1800)]
		public virtual extern bool AutoPercentEntry { [DispId(1800)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1800)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700224C RID: 8780
		// (get) Token: 0x06004306 RID: 17158
		[DispId(1801)]
		public virtual extern LanguageSettings LanguageSettings { [DispId(1801)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700224D RID: 8781
		// (get) Token: 0x06004307 RID: 17159
		[DispId(1802)]
		public virtual extern object Dummy101 { [DispId(1802)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06004308 RID: 17160
		[DispId(1803)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Dummy12([MarshalAs(UnmanagedType.Interface)] [In] PivotTable p1, [MarshalAs(UnmanagedType.Interface)] [In] PivotTable p2);

		// Token: 0x1700224E RID: 8782
		// (get) Token: 0x06004309 RID: 17161
		[DispId(1804)]
		public virtual extern AnswerWizard AnswerWizard { [DispId(1804)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600430A RID: 17162
		[DispId(1805)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CalculateFull();

		// Token: 0x0600430B RID: 17163
		[DispId(1771)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern bool FindFile();

		// Token: 0x1700224F RID: 8783
		// (get) Token: 0x0600430C RID: 17164
		[DispId(1806)]
		public virtual extern int CalculationVersion { [DispId(1806)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002250 RID: 8784
		// (get) Token: 0x0600430D RID: 17165
		// (set) Token: 0x0600430E RID: 17166
		[DispId(1807)]
		public virtual extern bool ShowWindowsInTaskbar { [DispId(1807)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1807)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002251 RID: 8785
		// (get) Token: 0x0600430F RID: 17167
		// (set) Token: 0x06004310 RID: 17168
		[DispId(1808)]
		public virtual extern MsoFeatureInstall FeatureInstall { [DispId(1808)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1808)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002252 RID: 8786
		// (get) Token: 0x06004311 RID: 17169
		[DispId(1932)]
		public virtual extern bool Ready { [DispId(1932)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06004312 RID: 17170
		[TypeLibFunc(64)]
		[DispId(1933)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy13([MarshalAs(UnmanagedType.Struct)] [In] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x17002253 RID: 8787
		// (get) Token: 0x06004313 RID: 17171
		// (set) Token: 0x06004314 RID: 17172
		[DispId(1934)]
		public virtual extern CellFormat FindFormat { [DispId(1934)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1934)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17002254 RID: 8788
		// (get) Token: 0x06004315 RID: 17173
		// (set) Token: 0x06004316 RID: 17174
		[DispId(1935)]
		public virtual extern CellFormat ReplaceFormat { [DispId(1935)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1935)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17002255 RID: 8789
		// (get) Token: 0x06004317 RID: 17175
		[DispId(1936)]
		public virtual extern UsedObjects UsedObjects { [DispId(1936)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002256 RID: 8790
		// (get) Token: 0x06004318 RID: 17176
		[DispId(1937)]
		public virtual extern XlCalculationState CalculationState { [DispId(1937)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002257 RID: 8791
		// (get) Token: 0x06004319 RID: 17177
		// (set) Token: 0x0600431A RID: 17178
		[DispId(1938)]
		public virtual extern XlCalculationInterruptKey CalculationInterruptKey { [DispId(1938)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1938)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002258 RID: 8792
		// (get) Token: 0x0600431B RID: 17179
		[DispId(1939)]
		public virtual extern Watches Watches { [DispId(1939)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002259 RID: 8793
		// (get) Token: 0x0600431C RID: 17180
		// (set) Token: 0x0600431D RID: 17181
		[DispId(1940)]
		public virtual extern bool DisplayFunctionToolTips { [DispId(1940)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1940)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700225A RID: 8794
		// (get) Token: 0x0600431E RID: 17182
		// (set) Token: 0x0600431F RID: 17183
		[DispId(1941)]
		public virtual extern MsoAutomationSecurity AutomationSecurity { [DispId(1941)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1941)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700225B RID: 8795
		// (get) Token: 0x06004320 RID: 17184
		[DispId(1942)]
		public virtual extern FileDialog FileDialog { [DispId(1942)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004321 RID: 17185
		[DispId(1944)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Dummy14();

		// Token: 0x06004322 RID: 17186
		[DispId(1945)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CalculateFullRebuild();

		// Token: 0x1700225C RID: 8796
		// (get) Token: 0x06004323 RID: 17187
		// (set) Token: 0x06004324 RID: 17188
		[DispId(1946)]
		public virtual extern bool DisplayPasteOptions { [DispId(1946)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1946)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700225D RID: 8797
		// (get) Token: 0x06004325 RID: 17189
		// (set) Token: 0x06004326 RID: 17190
		[DispId(1947)]
		public virtual extern bool DisplayInsertOptions { [DispId(1947)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1947)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700225E RID: 8798
		// (get) Token: 0x06004327 RID: 17191
		// (set) Token: 0x06004328 RID: 17192
		[DispId(1948)]
		public virtual extern bool GenerateGetPivotData { [DispId(1948)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1948)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700225F RID: 8799
		// (get) Token: 0x06004329 RID: 17193
		[DispId(1949)]
		public virtual extern AutoRecover AutoRecover { [DispId(1949)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002260 RID: 8800
		// (get) Token: 0x0600432A RID: 17194
		[DispId(1950)]
		public virtual extern int Hwnd { [DispId(1950)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002261 RID: 8801
		// (get) Token: 0x0600432B RID: 17195
		[DispId(1951)]
		public virtual extern int Hinstance { [DispId(1951)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600432C RID: 17196
		[DispId(1952)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CheckAbort([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object KeepAbort);

		// Token: 0x17002262 RID: 8802
		// (get) Token: 0x0600432D RID: 17197
		[DispId(1954)]
		public virtual extern ErrorCheckingOptions ErrorCheckingOptions { [DispId(1954)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002263 RID: 8803
		// (get) Token: 0x0600432E RID: 17198
		// (set) Token: 0x0600432F RID: 17199
		[DispId(1955)]
		public virtual extern bool AutoFormatAsYouTypeReplaceHyperlinks { [DispId(1955)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1955)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002264 RID: 8804
		// (get) Token: 0x06004330 RID: 17200
		[DispId(1956)]
		public virtual extern SmartTagRecognizers SmartTagRecognizers { [DispId(1956)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002265 RID: 8805
		// (get) Token: 0x06004331 RID: 17201
		[DispId(1565)]
		public virtual extern NewFile NewWorkbook { [DispId(1565)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002266 RID: 8806
		// (get) Token: 0x06004332 RID: 17202
		[DispId(1957)]
		public virtual extern SpellingOptions SpellingOptions { [DispId(1957)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002267 RID: 8807
		// (get) Token: 0x06004333 RID: 17203
		[DispId(1958)]
		public virtual extern Speech Speech { [DispId(1958)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002268 RID: 8808
		// (get) Token: 0x06004334 RID: 17204
		// (set) Token: 0x06004335 RID: 17205
		[DispId(1959)]
		public virtual extern bool MapPaperSize { [DispId(1959)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1959)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002269 RID: 8809
		// (get) Token: 0x06004336 RID: 17206
		// (set) Token: 0x06004337 RID: 17207
		[DispId(1960)]
		public virtual extern bool ShowStartupDialog { [DispId(1960)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1960)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700226A RID: 8810
		// (get) Token: 0x06004338 RID: 17208
		// (set) Token: 0x06004339 RID: 17209
		[DispId(1809)]
		public virtual extern string DecimalSeparator { [DispId(1809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1809)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700226B RID: 8811
		// (get) Token: 0x0600433A RID: 17210
		// (set) Token: 0x0600433B RID: 17211
		[DispId(1810)]
		public virtual extern string ThousandsSeparator { [DispId(1810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1810)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700226C RID: 8812
		// (get) Token: 0x0600433C RID: 17212
		// (set) Token: 0x0600433D RID: 17213
		[DispId(1961)]
		public virtual extern bool UseSystemSeparators { [DispId(1961)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1961)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700226D RID: 8813
		// (get) Token: 0x0600433E RID: 17214
		[DispId(1962)]
		public virtual extern Range ThisCell { [DispId(1962)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700226E RID: 8814
		// (get) Token: 0x0600433F RID: 17215
		[DispId(1963)]
		public virtual extern RTD RTD { [DispId(1963)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700226F RID: 8815
		// (get) Token: 0x06004340 RID: 17216
		// (set) Token: 0x06004341 RID: 17217
		[DispId(2251)]
		public virtual extern bool DisplayDocumentActionTaskPane { [DispId(2251)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2251)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004342 RID: 17218
		[DispId(2252)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DisplayXMLSourcePane([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object XmlMap);

		// Token: 0x17002270 RID: 8816
		// (get) Token: 0x06004343 RID: 17219
		[DispId(2254)]
		public virtual extern bool ArbitraryXMLSupportAvailable { [DispId(2254)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06004344 RID: 17220
		[DispId(2255)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Support([MarshalAs(UnmanagedType.IDispatch)] [In] object Object, [In] int ID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object arg);

		// Token: 0x06004345 RID: 17221
		[DispId(2373)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Dummy20([In] int grfCompareFunctions);

		// Token: 0x17002271 RID: 8817
		// (get) Token: 0x06004346 RID: 17222
		// (set) Token: 0x06004347 RID: 17223
		[DispId(2375)]
		public virtual extern int MeasurementUnit { [DispId(2375)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2375)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002272 RID: 8818
		// (get) Token: 0x06004348 RID: 17224
		// (set) Token: 0x06004349 RID: 17225
		[DispId(2376)]
		public virtual extern bool ShowSelectionFloaties { [DispId(2376)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2376)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002273 RID: 8819
		// (get) Token: 0x0600434A RID: 17226
		// (set) Token: 0x0600434B RID: 17227
		[DispId(2377)]
		public virtual extern bool ShowMenuFloaties { [DispId(2377)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2377)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002274 RID: 8820
		// (get) Token: 0x0600434C RID: 17228
		// (set) Token: 0x0600434D RID: 17229
		[DispId(2378)]
		public virtual extern bool ShowDevTools { [DispId(2378)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2378)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002275 RID: 8821
		// (get) Token: 0x0600434E RID: 17230
		// (set) Token: 0x0600434F RID: 17231
		[DispId(2379)]
		public virtual extern bool EnableLivePreview { [DispId(2379)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2379)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002276 RID: 8822
		// (get) Token: 0x06004350 RID: 17232
		// (set) Token: 0x06004351 RID: 17233
		[DispId(2380)]
		public virtual extern bool DisplayDocumentInformationPanel { [DispId(2380)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2380)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002277 RID: 8823
		// (get) Token: 0x06004352 RID: 17234
		// (set) Token: 0x06004353 RID: 17235
		[DispId(2381)]
		public virtual extern bool AlwaysUseClearType { [DispId(2381)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2381)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002278 RID: 8824
		// (get) Token: 0x06004354 RID: 17236
		// (set) Token: 0x06004355 RID: 17237
		[DispId(2382)]
		public virtual extern bool WarnOnFunctionNameConflict { [DispId(2382)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2382)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002279 RID: 8825
		// (get) Token: 0x06004356 RID: 17238
		// (set) Token: 0x06004357 RID: 17239
		[DispId(2383)]
		public virtual extern int FormulaBarHeight { [DispId(2383)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2383)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700227A RID: 8826
		// (get) Token: 0x06004358 RID: 17240
		// (set) Token: 0x06004359 RID: 17241
		[DispId(2384)]
		public virtual extern bool DisplayFormulaAutoComplete { [DispId(2384)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2384)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700227B RID: 8827
		// (get) Token: 0x0600435A RID: 17242
		// (set) Token: 0x0600435B RID: 17243
		[DispId(2385)]
		public virtual extern XlGenerateTableRefs GenerateTableRefs { [LCIDConversion(0)] [DispId(2385)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2385)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700227C RID: 8828
		// (get) Token: 0x0600435C RID: 17244
		[DispId(2386)]
		public virtual extern IAssistance Assistance { [DispId(2386)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600435D RID: 17245
		[DispId(2387)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CalculateUntilAsyncQueriesDone();

		// Token: 0x1700227D RID: 8829
		// (get) Token: 0x0600435E RID: 17246
		// (set) Token: 0x0600435F RID: 17247
		[DispId(2388)]
		public virtual extern bool EnableLargeOperationAlert { [DispId(2388)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2388)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700227E RID: 8830
		// (get) Token: 0x06004360 RID: 17248
		// (set) Token: 0x06004361 RID: 17249
		[DispId(2389)]
		public virtual extern int LargeOperationCellThousandCount { [DispId(2389)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2389)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700227F RID: 8831
		// (get) Token: 0x06004362 RID: 17250
		// (set) Token: 0x06004363 RID: 17251
		[DispId(2390)]
		public virtual extern bool DeferAsyncQueries { [DispId(2390)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2390)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002280 RID: 8832
		// (get) Token: 0x06004364 RID: 17252
		[DispId(2391)]
		public virtual extern MultiThreadedCalculation MultiThreadedCalculation { [DispId(2391)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004365 RID: 17253
		[DispId(2392)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int SharePointVersion([MarshalAs(UnmanagedType.BStr)] [In] string bstrUrl);

		// Token: 0x17002281 RID: 8833
		// (get) Token: 0x06004366 RID: 17254
		[DispId(2394)]
		public virtual extern int ActiveEncryptionSession { [DispId(2394)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002282 RID: 8834
		// (get) Token: 0x06004367 RID: 17255
		// (set) Token: 0x06004368 RID: 17256
		[DispId(2395)]
		public virtual extern bool HighQualityModeForGraphics { [DispId(2395)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2395)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06004369 RID: 17257
		// (remove) Token: 0x0600436A RID: 17258
		public virtual extern event AppEvents_NewWorkbookEventHandler AppEvents_Event_NewWorkbook;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600436B RID: 17259
		// (remove) Token: 0x0600436C RID: 17260
		public virtual extern event AppEvents_SheetSelectionChangeEventHandler SheetSelectionChange;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x0600436D RID: 17261
		// (remove) Token: 0x0600436E RID: 17262
		public virtual extern event AppEvents_SheetBeforeDoubleClickEventHandler SheetBeforeDoubleClick;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x0600436F RID: 17263
		// (remove) Token: 0x06004370 RID: 17264
		public virtual extern event AppEvents_SheetBeforeRightClickEventHandler SheetBeforeRightClick;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06004371 RID: 17265
		// (remove) Token: 0x06004372 RID: 17266
		public virtual extern event AppEvents_SheetActivateEventHandler SheetActivate;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06004373 RID: 17267
		// (remove) Token: 0x06004374 RID: 17268
		public virtual extern event AppEvents_SheetDeactivateEventHandler SheetDeactivate;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06004375 RID: 17269
		// (remove) Token: 0x06004376 RID: 17270
		public virtual extern event AppEvents_SheetCalculateEventHandler SheetCalculate;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06004377 RID: 17271
		// (remove) Token: 0x06004378 RID: 17272
		public virtual extern event AppEvents_SheetChangeEventHandler SheetChange;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06004379 RID: 17273
		// (remove) Token: 0x0600437A RID: 17274
		public virtual extern event AppEvents_WorkbookOpenEventHandler WorkbookOpen;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x0600437B RID: 17275
		// (remove) Token: 0x0600437C RID: 17276
		public virtual extern event AppEvents_WorkbookActivateEventHandler WorkbookActivate;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x0600437D RID: 17277
		// (remove) Token: 0x0600437E RID: 17278
		public virtual extern event AppEvents_WorkbookDeactivateEventHandler WorkbookDeactivate;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x0600437F RID: 17279
		// (remove) Token: 0x06004380 RID: 17280
		public virtual extern event AppEvents_WorkbookBeforeCloseEventHandler WorkbookBeforeClose;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06004381 RID: 17281
		// (remove) Token: 0x06004382 RID: 17282
		public virtual extern event AppEvents_WorkbookBeforeSaveEventHandler WorkbookBeforeSave;

		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06004383 RID: 17283
		// (remove) Token: 0x06004384 RID: 17284
		public virtual extern event AppEvents_WorkbookBeforePrintEventHandler WorkbookBeforePrint;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06004385 RID: 17285
		// (remove) Token: 0x06004386 RID: 17286
		public virtual extern event AppEvents_WorkbookNewSheetEventHandler WorkbookNewSheet;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x06004387 RID: 17287
		// (remove) Token: 0x06004388 RID: 17288
		public virtual extern event AppEvents_WorkbookAddinInstallEventHandler WorkbookAddinInstall;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x06004389 RID: 17289
		// (remove) Token: 0x0600438A RID: 17290
		public virtual extern event AppEvents_WorkbookAddinUninstallEventHandler WorkbookAddinUninstall;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x0600438B RID: 17291
		// (remove) Token: 0x0600438C RID: 17292
		public virtual extern event AppEvents_WindowResizeEventHandler WindowResize;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x0600438D RID: 17293
		// (remove) Token: 0x0600438E RID: 17294
		public virtual extern event AppEvents_WindowActivateEventHandler WindowActivate;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x0600438F RID: 17295
		// (remove) Token: 0x06004390 RID: 17296
		public virtual extern event AppEvents_WindowDeactivateEventHandler WindowDeactivate;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06004391 RID: 17297
		// (remove) Token: 0x06004392 RID: 17298
		public virtual extern event AppEvents_SheetFollowHyperlinkEventHandler SheetFollowHyperlink;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06004393 RID: 17299
		// (remove) Token: 0x06004394 RID: 17300
		public virtual extern event AppEvents_SheetPivotTableUpdateEventHandler SheetPivotTableUpdate;

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06004395 RID: 17301
		// (remove) Token: 0x06004396 RID: 17302
		public virtual extern event AppEvents_WorkbookPivotTableCloseConnectionEventHandler WorkbookPivotTableCloseConnection;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06004397 RID: 17303
		// (remove) Token: 0x06004398 RID: 17304
		public virtual extern event AppEvents_WorkbookPivotTableOpenConnectionEventHandler WorkbookPivotTableOpenConnection;

		// Token: 0x1400001D RID: 29
		// (add) Token: 0x06004399 RID: 17305
		// (remove) Token: 0x0600439A RID: 17306
		public virtual extern event AppEvents_WorkbookSyncEventHandler WorkbookSync;

		// Token: 0x1400001E RID: 30
		// (add) Token: 0x0600439B RID: 17307
		// (remove) Token: 0x0600439C RID: 17308
		public virtual extern event AppEvents_WorkbookBeforeXmlImportEventHandler WorkbookBeforeXmlImport;

		// Token: 0x1400001F RID: 31
		// (add) Token: 0x0600439D RID: 17309
		// (remove) Token: 0x0600439E RID: 17310
		public virtual extern event AppEvents_WorkbookAfterXmlImportEventHandler WorkbookAfterXmlImport;

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x0600439F RID: 17311
		// (remove) Token: 0x060043A0 RID: 17312
		public virtual extern event AppEvents_WorkbookBeforeXmlExportEventHandler WorkbookBeforeXmlExport;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x060043A1 RID: 17313
		// (remove) Token: 0x060043A2 RID: 17314
		public virtual extern event AppEvents_WorkbookAfterXmlExportEventHandler WorkbookAfterXmlExport;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x060043A3 RID: 17315
		// (remove) Token: 0x060043A4 RID: 17316
		public virtual extern event AppEvents_WorkbookRowsetCompleteEventHandler WorkbookRowsetComplete;

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x060043A5 RID: 17317
		// (remove) Token: 0x060043A6 RID: 17318
		public virtual extern event AppEvents_AfterCalculateEventHandler AfterCalculate;
	}
}
