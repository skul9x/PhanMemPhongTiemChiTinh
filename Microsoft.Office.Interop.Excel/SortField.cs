using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000329 RID: 809
	[Guid("000244A9-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface SortField
	{
		// Token: 0x17002123 RID: 8483
		// (get) Token: 0x060040D0 RID: 16592
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002124 RID: 8484
		// (get) Token: 0x060040D1 RID: 16593
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002125 RID: 8485
		// (get) Token: 0x060040D2 RID: 16594
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002126 RID: 8486
		// (get) Token: 0x060040D3 RID: 16595
		// (set) Token: 0x060040D4 RID: 16596
		[DispId(2741)]
		XlSortOn SortOn { [DispId(2741)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2741)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002127 RID: 8487
		// (get) Token: 0x060040D5 RID: 16597
		[DispId(2742)]
		object SortOnValue { [DispId(2742)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002128 RID: 8488
		// (get) Token: 0x060040D6 RID: 16598
		[DispId(155)]
		Range Key { [DispId(155)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002129 RID: 8489
		// (get) Token: 0x060040D7 RID: 16599
		// (set) Token: 0x060040D8 RID: 16600
		[DispId(192)]
		XlSortOrder Order { [DispId(192)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(192)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700212A RID: 8490
		// (get) Token: 0x060040D9 RID: 16601
		// (set) Token: 0x060040DA RID: 16602
		[DispId(2743)]
		object CustomOrder { [DispId(2743)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(2743)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x1700212B RID: 8491
		// (get) Token: 0x060040DB RID: 16603
		// (set) Token: 0x060040DC RID: 16604
		[DispId(2744)]
		XlSortDataOption DataOption { [DispId(2744)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2744)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700212C RID: 8492
		// (get) Token: 0x060040DD RID: 16605
		// (set) Token: 0x060040DE RID: 16606
		[DispId(985)]
		int Priority { [DispId(985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(985)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060040DF RID: 16607
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x060040E0 RID: 16608
		[DispId(2745)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ModifyKey([MarshalAs(UnmanagedType.Interface)] [In] Range Key);

		// Token: 0x060040E1 RID: 16609
		[DispId(2746)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SetIcon([MarshalAs(UnmanagedType.Interface)] [In] Icon Icon);
	}
}
