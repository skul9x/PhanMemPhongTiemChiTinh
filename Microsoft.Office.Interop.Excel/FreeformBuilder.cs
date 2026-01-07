using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002C7 RID: 711
	[InterfaceType(2)]
	[Guid("0002443F-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface FreeformBuilder
	{
		// Token: 0x17001DFD RID: 7677
		// (get) Token: 0x06003C2F RID: 15407
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001DFE RID: 7678
		// (get) Token: 0x06003C30 RID: 15408
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001DFF RID: 7679
		// (get) Token: 0x06003C31 RID: 15409
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003C32 RID: 15410
		[DispId(1762)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void AddNodes([In] MsoSegmentType SegmentType, [In] MsoEditingType EditingType, [In] float X1, [In] float Y1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object X2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Y2, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object X3, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Y3);

		// Token: 0x06003C33 RID: 15411
		[DispId(1766)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape ConvertToShape();
	}
}
