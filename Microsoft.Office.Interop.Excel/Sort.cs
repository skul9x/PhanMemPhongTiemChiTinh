using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200032B RID: 811
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("000244AB-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Sort
	{
		// Token: 0x17002133 RID: 8499
		// (get) Token: 0x060040EB RID: 16619
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002134 RID: 8500
		// (get) Token: 0x060040EC RID: 16620
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002135 RID: 8501
		// (get) Token: 0x060040ED RID: 16621
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002136 RID: 8502
		// (get) Token: 0x060040EE RID: 16622
		[DispId(2748)]
		Range Rng { [DispId(2748)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002137 RID: 8503
		// (get) Token: 0x060040EF RID: 16623
		// (set) Token: 0x060040F0 RID: 16624
		[DispId(895)]
		XlYesNoGuess Header { [DispId(895)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(895)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002138 RID: 8504
		// (get) Token: 0x060040F1 RID: 16625
		// (set) Token: 0x060040F2 RID: 16626
		[DispId(426)]
		bool MatchCase { [DispId(426)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(426)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002139 RID: 8505
		// (get) Token: 0x060040F3 RID: 16627
		// (set) Token: 0x060040F4 RID: 16628
		[DispId(134)]
		XlSortOrientation Orientation { [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(134)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700213A RID: 8506
		// (get) Token: 0x060040F5 RID: 16629
		// (set) Token: 0x060040F6 RID: 16630
		[DispId(897)]
		XlSortMethod SortMethod { [DispId(897)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(897)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700213B RID: 8507
		// (get) Token: 0x060040F7 RID: 16631
		[DispId(2749)]
		SortFields SortFields { [DispId(2749)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x060040F8 RID: 16632
		[DispId(2750)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetRange([MarshalAs(UnmanagedType.Interface)] [In] Range Rng);

		// Token: 0x060040F9 RID: 16633
		[DispId(1675)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Apply();
	}
}
