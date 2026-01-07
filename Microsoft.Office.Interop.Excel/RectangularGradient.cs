using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000330 RID: 816
	[InterfaceType(2)]
	[Guid("000244B0-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface RectangularGradient
	{
		// Token: 0x17002150 RID: 8528
		// (get) Token: 0x0600411B RID: 16667
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002151 RID: 8529
		// (get) Token: 0x0600411C RID: 16668
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002152 RID: 8530
		// (get) Token: 0x0600411D RID: 16669
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17002153 RID: 8531
		// (get) Token: 0x0600411E RID: 16670
		[DispId(2761)]
		ColorStops ColorStops { [DispId(2761)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002154 RID: 8532
		// (get) Token: 0x0600411F RID: 16671
		// (set) Token: 0x06004120 RID: 16672
		[DispId(2762)]
		double RectangleTop { [DispId(2762)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2762)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002155 RID: 8533
		// (get) Token: 0x06004121 RID: 16673
		// (set) Token: 0x06004122 RID: 16674
		[DispId(2763)]
		double RectangleBottom { [DispId(2763)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2763)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002156 RID: 8534
		// (get) Token: 0x06004123 RID: 16675
		// (set) Token: 0x06004124 RID: 16676
		[DispId(2764)]
		double RectangleLeft { [DispId(2764)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2764)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17002157 RID: 8535
		// (get) Token: 0x06004125 RID: 16677
		// (set) Token: 0x06004126 RID: 16678
		[DispId(2765)]
		double RectangleRight { [DispId(2765)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2765)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
