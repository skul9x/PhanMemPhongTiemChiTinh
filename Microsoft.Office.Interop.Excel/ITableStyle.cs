using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000211 RID: 529
	[Guid("000244A7-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ITableStyle
	{
		// Token: 0x170011EF RID: 4591
		// (get) Token: 0x06002329 RID: 9001
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011F0 RID: 4592
		// (get) Token: 0x0600232A RID: 9002
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011F1 RID: 4593
		// (get) Token: 0x0600232B RID: 9003
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011F2 RID: 4594
		// (get) Token: 0x0600232C RID: 9004
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011F3 RID: 4595
		// (get) Token: 0x0600232D RID: 9005
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011F4 RID: 4596
		// (get) Token: 0x0600232E RID: 9006
		[DispId(937)]
		string NameLocal { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170011F5 RID: 4597
		// (get) Token: 0x0600232F RID: 9007
		[DispId(553)]
		bool BuiltIn { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011F6 RID: 4598
		// (get) Token: 0x06002330 RID: 9008
		[DispId(2737)]
		TableStyleElements TableStyleElements { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170011F7 RID: 4599
		// (get) Token: 0x06002331 RID: 9009
		// (set) Token: 0x06002332 RID: 9010
		[DispId(2738)]
		bool ShowAsAvailableTableStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170011F8 RID: 4600
		// (get) Token: 0x06002333 RID: 9011
		// (set) Token: 0x06002334 RID: 9012
		[DispId(2739)]
		bool ShowAsAvailablePivotTableStyle { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002335 RID: 9013
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06002336 RID: 9014
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		TableStyle Duplicate([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object NewTableStyleName);
	}
}
