using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002F0 RID: 752
	[TypeLibType(4112)]
	[InterfaceType(2)]
	[Guid("0002446F-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Diagram
	{
		// Token: 0x17001F40 RID: 8000
		// (get) Token: 0x06003E12 RID: 15890
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F41 RID: 8001
		// (get) Token: 0x06003E13 RID: 15891
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F42 RID: 8002
		// (get) Token: 0x06003E14 RID: 15892
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001F43 RID: 8003
		// (get) Token: 0x06003E15 RID: 15893
		[DispId(1701)]
		DiagramNodes Nodes { [DispId(1701)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F44 RID: 8004
		// (get) Token: 0x06003E16 RID: 15894
		[DispId(108)]
		MsoDiagramType Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F45 RID: 8005
		// (get) Token: 0x06003E17 RID: 15895
		// (set) Token: 0x06003E18 RID: 15896
		[DispId(2243)]
		MsoTriState AutoLayout { [DispId(2243)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2243)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F46 RID: 8006
		// (get) Token: 0x06003E19 RID: 15897
		// (set) Token: 0x06003E1A RID: 15898
		[DispId(2244)]
		MsoTriState Reverse { [DispId(2244)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2244)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F47 RID: 8007
		// (get) Token: 0x06003E1B RID: 15899
		// (set) Token: 0x06003E1C RID: 15900
		[DispId(114)]
		MsoTriState AutoFormat { [DispId(114)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003E1D RID: 15901
		[DispId(1046)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Convert([In] MsoDiagramType Type);

		// Token: 0x06003E1E RID: 15902
		[DispId(2304)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void FitText();
	}
}
