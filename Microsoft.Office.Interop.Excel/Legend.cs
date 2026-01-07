using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002BD RID: 701
	[Guid("000208CD-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[ComImport]
	public interface Legend
	{
		// Token: 0x17001D42 RID: 7490
		// (get) Token: 0x06003AE5 RID: 15077
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D43 RID: 7491
		// (get) Token: 0x06003AE6 RID: 15078
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001D44 RID: 7492
		// (get) Token: 0x06003AE7 RID: 15079
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001D45 RID: 7493
		// (get) Token: 0x06003AE8 RID: 15080
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003AE9 RID: 15081
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Select();

		// Token: 0x17001D46 RID: 7494
		// (get) Token: 0x06003AEA RID: 15082
		[DispId(128)]
		Border Border { [DispId(128)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003AEB RID: 15083
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x17001D47 RID: 7495
		// (get) Token: 0x06003AEC RID: 15084
		[DispId(146)]
		Font Font { [TypeLibFunc(64)] [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06003AED RID: 15085
		[DispId(173)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.IDispatch)]
		object LegendEntries([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Index);

		// Token: 0x17001D48 RID: 7496
		// (get) Token: 0x06003AEE RID: 15086
		// (set) Token: 0x06003AEF RID: 15087
		[DispId(133)]
		XlLegendPosition Position { [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(133)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D49 RID: 7497
		// (get) Token: 0x06003AF0 RID: 15088
		// (set) Token: 0x06003AF1 RID: 15089
		[DispId(103)]
		bool Shadow { [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003AF2 RID: 15090
		[DispId(111)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Clear();

		// Token: 0x17001D4A RID: 7498
		// (get) Token: 0x06003AF3 RID: 15091
		// (set) Token: 0x06003AF4 RID: 15092
		[DispId(123)]
		double Height { [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D4B RID: 7499
		// (get) Token: 0x06003AF5 RID: 15093
		[DispId(129)]
		Interior Interior { [TypeLibFunc(64)] [DispId(129)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D4C RID: 7500
		// (get) Token: 0x06003AF6 RID: 15094
		[DispId(1663)]
		ChartFillFormat Fill { [DispId(1663)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001D4D RID: 7501
		// (get) Token: 0x06003AF7 RID: 15095
		// (set) Token: 0x06003AF8 RID: 15096
		[DispId(127)]
		double Left { [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(127)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D4E RID: 7502
		// (get) Token: 0x06003AF9 RID: 15097
		// (set) Token: 0x06003AFA RID: 15098
		[DispId(126)]
		double Top { [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D4F RID: 7503
		// (get) Token: 0x06003AFB RID: 15099
		// (set) Token: 0x06003AFC RID: 15100
		[DispId(122)]
		double Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D50 RID: 7504
		// (get) Token: 0x06003AFD RID: 15101
		// (set) Token: 0x06003AFE RID: 15102
		[DispId(1525)]
		object AutoScaleFont { [TypeLibFunc(64)] [DispId(1525)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(1525)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001D51 RID: 7505
		// (get) Token: 0x06003AFF RID: 15103
		// (set) Token: 0x06003B00 RID: 15104
		[DispId(2648)]
		bool IncludeInLayout { [DispId(2648)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2648)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001D52 RID: 7506
		// (get) Token: 0x06003B01 RID: 15105
		[DispId(116)]
		ChartFormat Format { [DispId(116)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
