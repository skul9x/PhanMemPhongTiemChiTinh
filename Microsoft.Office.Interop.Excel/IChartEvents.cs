using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000101 RID: 257
	[TypeLibType(4112)]
	[Guid("0002440F-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IChartEvents
	{
		// Token: 0x060005A5 RID: 1445
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x060005A6 RID: 1446
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Deactivate();

		// Token: 0x060005A7 RID: 1447
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Resize();

		// Token: 0x060005A8 RID: 1448
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MouseDown([In] int Button, [In] int Shift, [In] int x, [In] int y);

		// Token: 0x060005A9 RID: 1449
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MouseUp([In] int Button, [In] int Shift, [In] int x, [In] int y);

		// Token: 0x060005AA RID: 1450
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MouseMove([In] int Button, [In] int Shift, [In] int x, [In] int y);

		// Token: 0x060005AB RID: 1451
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforeRightClick([In] [Out] ref bool Cancel);

		// Token: 0x060005AC RID: 1452
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DragPlot();

		// Token: 0x060005AD RID: 1453
		[TypeLibFunc(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DragOver();

		// Token: 0x060005AE RID: 1454
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BeforeDoubleClick([In] int ElementID, [In] int Arg1, [In] int Arg2, [In] [Out] ref bool Cancel);

		// Token: 0x060005AF RID: 1455
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select([In] int ElementID, [In] int Arg1, [In] int Arg2);

		// Token: 0x060005B0 RID: 1456
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SeriesChange([In] int SeriesIndex, [In] int PointIndex);

		// Token: 0x060005B1 RID: 1457
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Calculate();
	}
}
