using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200022A RID: 554
	[InterfaceType(2)]
	[Guid("00024411-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface DocEvents
	{
		// Token: 0x0600269A RID: 9882
		[DispId(1543)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SelectionChange([MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x0600269B RID: 9883
		[DispId(1537)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeDoubleClick([MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x0600269C RID: 9884
		[DispId(1534)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeRightClick([MarshalAs(UnmanagedType.Interface)] [In] Range Target, [In] [Out] ref bool Cancel);

		// Token: 0x0600269D RID: 9885
		[DispId(304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x0600269E RID: 9886
		[DispId(1530)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Deactivate();

		// Token: 0x0600269F RID: 9887
		[DispId(279)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Calculate();

		// Token: 0x060026A0 RID: 9888
		[DispId(1545)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Change([MarshalAs(UnmanagedType.Interface)] [In] Range Target);

		// Token: 0x060026A1 RID: 9889
		[DispId(1470)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void FollowHyperlink([MarshalAs(UnmanagedType.Interface)] [In] Hyperlink Target);

		// Token: 0x060026A2 RID: 9890
		[DispId(2156)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PivotTableUpdate([MarshalAs(UnmanagedType.Interface)] [In] PivotTable Target);
	}
}
