using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000223 RID: 547
	[Guid("0002440F-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[InterfaceType(2)]
	[ComImport]
	public interface ChartEvents
	{
		// Token: 0x06002657 RID: 9815
		[DispId(304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x06002658 RID: 9816
		[DispId(1530)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Deactivate();

		// Token: 0x06002659 RID: 9817
		[DispId(256)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Resize();

		// Token: 0x0600265A RID: 9818
		[DispId(1531)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MouseDown([In] int Button, [In] int Shift, [In] int x, [In] int y);

		// Token: 0x0600265B RID: 9819
		[DispId(1532)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MouseUp([In] int Button, [In] int Shift, [In] int x, [In] int y);

		// Token: 0x0600265C RID: 9820
		[DispId(1533)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void MouseMove([In] int Button, [In] int Shift, [In] int x, [In] int y);

		// Token: 0x0600265D RID: 9821
		[DispId(1534)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeRightClick([In] [Out] ref bool Cancel);

		// Token: 0x0600265E RID: 9822
		[TypeLibFunc(64)]
		[DispId(1535)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DragPlot();

		// Token: 0x0600265F RID: 9823
		[DispId(1536)]
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void DragOver();

		// Token: 0x06002660 RID: 9824
		[DispId(1537)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void BeforeDoubleClick([In] int ElementID, [In] int Arg1, [In] int Arg2, [In] [Out] ref bool Cancel);

		// Token: 0x06002661 RID: 9825
		[DispId(235)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Select([In] int ElementID, [In] int Arg1, [In] int Arg2);

		// Token: 0x06002662 RID: 9826
		[DispId(1538)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SeriesChange([In] int SeriesIndex, [In] int PointIndex);

		// Token: 0x06002663 RID: 9827
		[DispId(279)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Calculate();
	}
}
