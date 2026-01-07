using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000327 RID: 807
	[Guid("000244A7-0000-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[ComImport]
	public interface TableStyle
	{
		// Token: 0x17002114 RID: 8468
		// (get) Token: 0x060040BA RID: 16570
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002115 RID: 8469
		// (get) Token: 0x060040BB RID: 16571
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002116 RID: 8470
		// (get) Token: 0x060040BC RID: 16572
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002117 RID: 8471
		// (get) Token: 0x060040BD RID: 16573
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17002118 RID: 8472
		// (get) Token: 0x060040BE RID: 16574
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17002119 RID: 8473
		// (get) Token: 0x060040BF RID: 16575
		[DispId(937)]
		string NameLocal { [DispId(937)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700211A RID: 8474
		// (get) Token: 0x060040C0 RID: 16576
		[DispId(553)]
		bool BuiltIn { [DispId(553)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700211B RID: 8475
		// (get) Token: 0x060040C1 RID: 16577
		[DispId(2737)]
		TableStyleElements TableStyleElements { [DispId(2737)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700211C RID: 8476
		// (get) Token: 0x060040C2 RID: 16578
		// (set) Token: 0x060040C3 RID: 16579
		[DispId(2738)]
		bool ShowAsAvailableTableStyle { [DispId(2738)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2738)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700211D RID: 8477
		// (get) Token: 0x060040C4 RID: 16580
		// (set) Token: 0x060040C5 RID: 16581
		[DispId(2739)]
		bool ShowAsAvailablePivotTableStyle { [DispId(2739)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2739)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060040C6 RID: 16582
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060040C7 RID: 16583
		[DispId(1039)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableStyle Duplicate([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewTableStyleName);
	}
}
