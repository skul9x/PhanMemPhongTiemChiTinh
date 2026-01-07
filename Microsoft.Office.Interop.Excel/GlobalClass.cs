using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000378 RID: 888
	[TypeLibType(27)]
	[Guid("00020812-0000-0000-C000-000000000046")]
	[ClassInterface(0)]
	[ComImport]
	public class GlobalClass : _Global, Global
	{
		// Token: 0x060045E8 RID: 17896
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern GlobalClass();

		// Token: 0x17002308 RID: 8968
		// (get) Token: 0x060045E9 RID: 17897
		[DispId(148)]
		public virtual extern Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002309 RID: 8969
		// (get) Token: 0x060045EA RID: 17898
		[DispId(149)]
		public virtual extern XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700230A RID: 8970
		// (get) Token: 0x060045EB RID: 17899
		[DispId(150)]
		public virtual extern Application Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700230B RID: 8971
		// (get) Token: 0x060045EC RID: 17900
		[DispId(305)]
		public virtual extern Range ActiveCell { [DispId(305)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700230C RID: 8972
		// (get) Token: 0x060045ED RID: 17901
		[DispId(183)]
		public virtual extern Chart ActiveChart { [DispId(183)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700230D RID: 8973
		// (get) Token: 0x060045EE RID: 17902
		[DispId(815)]
		public virtual extern DialogSheet ActiveDialog { [DispId(815)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700230E RID: 8974
		// (get) Token: 0x060045EF RID: 17903
		[DispId(758)]
		public virtual extern MenuBar ActiveMenuBar { [TypeLibFunc(64)] [DispId(758)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700230F RID: 8975
		// (get) Token: 0x060045F0 RID: 17904
		// (set) Token: 0x060045F1 RID: 17905
		[DispId(306)]
		public virtual extern string ActivePrinter { [DispId(306)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [LCIDConversion(0)] [DispId(306)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17002310 RID: 8976
		// (get) Token: 0x060045F2 RID: 17906
		[DispId(307)]
		public virtual extern object ActiveSheet { [DispId(307)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002311 RID: 8977
		// (get) Token: 0x060045F3 RID: 17907
		[DispId(759)]
		public virtual extern Window ActiveWindow { [DispId(759)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002312 RID: 8978
		// (get) Token: 0x060045F4 RID: 17908
		[DispId(308)]
		public virtual extern Workbook ActiveWorkbook { [DispId(308)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002313 RID: 8979
		// (get) Token: 0x060045F5 RID: 17909
		[DispId(549)]
		public virtual extern AddIns AddIns { [DispId(549)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002314 RID: 8980
		// (get) Token: 0x060045F6 RID: 17910
		[DispId(1438)]
		public virtual extern Assistant Assistant { [DispId(1438)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060045F7 RID: 17911
		[DispId(279)]
		[LCIDConversion(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Calculate();

		// Token: 0x17002315 RID: 8981
		// (get) Token: 0x060045F8 RID: 17912
		[DispId(238)]
		public virtual extern Range Cells { [DispId(238)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002316 RID: 8982
		// (get) Token: 0x060045F9 RID: 17913
		[DispId(121)]
		public virtual extern Sheets Charts { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002317 RID: 8983
		// (get) Token: 0x060045FA RID: 17914
		[DispId(241)]
		public virtual extern Range Columns { [TypeLibFunc(1024)] [DispId(241)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002318 RID: 8984
		// (get) Token: 0x060045FB RID: 17915
		[DispId(1439)]
		public virtual extern CommandBars CommandBars { [DispId(1439)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002319 RID: 8985
		// (get) Token: 0x060045FC RID: 17916
		[DispId(332)]
		public virtual extern int DDEAppReturnCode { [LCIDConversion(0)] [DispId(332)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060045FD RID: 17917
		[LCIDConversion(2)]
		[DispId(333)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEExecute([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x060045FE RID: 17918
		[LCIDConversion(2)]
		[DispId(334)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern int DDEInitiate([MarshalAs(UnmanagedType.BStr)] [In] string App, [MarshalAs(UnmanagedType.BStr)] [In] string Topic);

		// Token: 0x060045FF RID: 17919
		[LCIDConversion(3)]
		[DispId(335)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDEPoke([In] int Channel, [MarshalAs(UnmanagedType.Struct)] [In] object Item, [MarshalAs(UnmanagedType.Struct)] [In] object Data);

		// Token: 0x06004600 RID: 17920
		[LCIDConversion(2)]
		[DispId(336)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object DDERequest([In] int Channel, [MarshalAs(UnmanagedType.BStr)] [In] string Item);

		// Token: 0x06004601 RID: 17921
		[DispId(337)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DDETerminate([In] int Channel);

		// Token: 0x1700231A RID: 8986
		// (get) Token: 0x06004602 RID: 17922
		[DispId(764)]
		public virtual extern Sheets DialogSheets { [DispId(764)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004603 RID: 17923
		[LCIDConversion(1)]
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x06004604 RID: 17924
		[LCIDConversion(1)]
		[TypeLibFunc(1024)]
		[DispId(-5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object _Evaluate([MarshalAs(UnmanagedType.Struct)] [In] object Name);

		// Token: 0x06004605 RID: 17925
		[DispId(350)]
		[LCIDConversion(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object ExecuteExcel4Macro([MarshalAs(UnmanagedType.BStr)] [In] string String);

		// Token: 0x06004606 RID: 17926
		[LCIDConversion(30)]
		[DispId(766)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range Intersect([MarshalAs(UnmanagedType.Interface)] [In] Range Arg1, [MarshalAs(UnmanagedType.Interface)] [In] Range Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x1700231B RID: 8987
		// (get) Token: 0x06004607 RID: 17927
		[DispId(589)]
		public virtual extern MenuBars MenuBars { [DispId(589)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700231C RID: 8988
		// (get) Token: 0x06004608 RID: 17928
		[DispId(582)]
		public virtual extern Modules Modules { [TypeLibFunc(64)] [DispId(582)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700231D RID: 8989
		// (get) Token: 0x06004609 RID: 17929
		[DispId(442)]
		public virtual extern Names Names { [DispId(442)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700231E RID: 8990
		// (get) Token: 0x0600460A RID: 17930
		[DispId(197)]
		public virtual extern Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700231F RID: 8991
		// (get) Token: 0x0600460B RID: 17931
		[DispId(258)]
		public virtual extern Range Rows { [DispId(258)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600460C RID: 17932
		[DispId(259)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object Run([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Macro, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x0600460D RID: 17933
		[LCIDConversion(31)]
		[DispId(806)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		public virtual extern object _Run2([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Macro, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x17002320 RID: 8992
		// (get) Token: 0x0600460E RID: 17934
		[DispId(147)]
		public virtual extern object Selection { [LCIDConversion(0)] [DispId(147)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600460F RID: 17935
		[LCIDConversion(2)]
		[DispId(383)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void SendKeys([MarshalAs(UnmanagedType.Struct)] [In] object Keys, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Wait);

		// Token: 0x17002321 RID: 8993
		// (get) Token: 0x06004610 RID: 17936
		[DispId(485)]
		public virtual extern Sheets Sheets { [DispId(485)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002322 RID: 8994
		// (get) Token: 0x06004611 RID: 17937
		[DispId(776)]
		public virtual extern Menu ShortcutMenus { [DispId(776)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002323 RID: 8995
		// (get) Token: 0x06004612 RID: 17938
		[DispId(778)]
		public virtual extern Workbook ThisWorkbook { [DispId(778)] [LCIDConversion(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002324 RID: 8996
		// (get) Token: 0x06004613 RID: 17939
		[DispId(552)]
		public virtual extern Toolbars Toolbars { [DispId(552)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06004614 RID: 17940
		[DispId(779)]
		[LCIDConversion(30)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern Range Union([MarshalAs(UnmanagedType.Interface)] [In] Range Arg1, [MarshalAs(UnmanagedType.Interface)] [In] Range Arg2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg4, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg5, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg6, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg7, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg8, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg9, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg10, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg11, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg12, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg13, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg14, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg15, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg16, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg17, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg18, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg19, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg20, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg21, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg22, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg23, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg24, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg25, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg26, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg27, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg28, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg29, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Arg30);

		// Token: 0x17002325 RID: 8997
		// (get) Token: 0x06004615 RID: 17941
		[DispId(430)]
		public virtual extern Windows Windows { [DispId(430)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002326 RID: 8998
		// (get) Token: 0x06004616 RID: 17942
		[DispId(572)]
		public virtual extern Workbooks Workbooks { [DispId(572)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002327 RID: 8999
		// (get) Token: 0x06004617 RID: 17943
		[DispId(1440)]
		public virtual extern WorksheetFunction WorksheetFunction { [DispId(1440)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002328 RID: 9000
		// (get) Token: 0x06004618 RID: 17944
		[DispId(494)]
		public virtual extern Sheets Worksheets { [DispId(494)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002329 RID: 9001
		// (get) Token: 0x06004619 RID: 17945
		[DispId(581)]
		public virtual extern Sheets Excel4IntlMacroSheets { [DispId(581)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700232A RID: 9002
		// (get) Token: 0x0600461A RID: 17946
		[DispId(579)]
		public virtual extern Sheets Excel4MacroSheets { [DispId(579)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
