using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200012B RID: 299
	[TypeLibType(4112)]
	[Guid("00020876-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[ComImport]
	public interface IPivotItem
	{
		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06000BD1 RID: 3025
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06000BD2 RID: 3026
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06000BD3 RID: 3027
		[DispId(150)]
		PivotField Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06000BD4 RID: 3028
		[DispId(730)]
		object ChildItems { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06000BD5 RID: 3029
		[DispId(720)]
		Range DataRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06000BD6 RID: 3030
		// (set) Token: 0x06000BD7 RID: 3031
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06000BD8 RID: 3032
		[DispId(719)]
		Range LabelRange { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06000BD9 RID: 3033
		// (set) Token: 0x06000BDA RID: 3034
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06000BDB RID: 3035
		[DispId(741)]
		PivotItem ParentItem { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06000BDC RID: 3036
		[DispId(739)]
		bool ParentShowDetail { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06000BDD RID: 3037
		// (set) Token: 0x06000BDE RID: 3038
		[DispId(133)]
		int Position { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06000BDF RID: 3039
		// (set) Token: 0x06000BE0 RID: 3040
		[DispId(585)]
		bool ShowDetail { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06000BE1 RID: 3041
		[DispId(721)]
		object SourceName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06000BE2 RID: 3042
		// (set) Token: 0x06000BE3 RID: 3043
		[DispId(6)]
		string Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06000BE4 RID: 3044
		// (set) Token: 0x06000BE5 RID: 3045
		[DispId(558)]
		bool Visible { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06000BE6 RID: 3046
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06000BE7 RID: 3047
		[DispId(1512)]
		bool IsCalculated { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06000BE8 RID: 3048
		[DispId(1478)]
		int RecordCount { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06000BE9 RID: 3049
		// (set) Token: 0x06000BEA RID: 3050
		[DispId(261)]
		string Formula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06000BEB RID: 3051
		// (set) Token: 0x06000BEC RID: 3052
		[DispId(139)]
		string Caption { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06000BED RID: 3053
		// (set) Token: 0x06000BEE RID: 3054
		[DispId(1850)]
		bool DrilledDown { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06000BEF RID: 3055
		// (set) Token: 0x06000BF0 RID: 3056
		[DispId(2084)]
		string StandardFormula { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06000BF1 RID: 3057
		[DispId(2148)]
		string SourceNameStandard { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000BF2 RID: 3058
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DrillTo([MarshalAs(UnmanagedType.BStr)] [In] string Field);
	}
}
