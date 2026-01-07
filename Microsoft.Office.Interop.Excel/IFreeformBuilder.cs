using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001AB RID: 427
	[Guid("0002443F-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IFreeformBuilder
	{
		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06001E0C RID: 7692
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06001E0D RID: 7693
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06001E0E RID: 7694
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001E0F RID: 7695
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddNodes([In] MsoSegmentType SegmentType, [In] MsoEditingType EditingType, [In] float X1, [In] float Y1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object X2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Y2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object X3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Y3);

		// Token: 0x06001E10 RID: 7696
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape ConvertToShape();
	}
}
