using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001DA RID: 474
	[TypeLibType(4112)]
	[Guid("0002446F-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IDiagram
	{
		// Token: 0x1700101B RID: 4123
		// (get) Token: 0x06002081 RID: 8321
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700101C RID: 4124
		// (get) Token: 0x06002082 RID: 8322
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700101D RID: 4125
		// (get) Token: 0x06002083 RID: 8323
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700101E RID: 4126
		// (get) Token: 0x06002084 RID: 8324
		[DispId(1701)]
		DiagramNodes Nodes { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700101F RID: 4127
		// (get) Token: 0x06002085 RID: 8325
		[DispId(108)]
		MsoDiagramType Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001020 RID: 4128
		// (get) Token: 0x06002086 RID: 8326
		// (set) Token: 0x06002087 RID: 8327
		[DispId(2243)]
		MsoTriState AutoLayout { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001021 RID: 4129
		// (get) Token: 0x06002088 RID: 8328
		// (set) Token: 0x06002089 RID: 8329
		[DispId(2244)]
		MsoTriState Reverse { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001022 RID: 4130
		// (get) Token: 0x0600208A RID: 8330
		// (set) Token: 0x0600208B RID: 8331
		[DispId(114)]
		MsoTriState AutoFormat { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600208C RID: 8332
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Convert([In] MsoDiagramType Type);

		// Token: 0x0600208D RID: 8333
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FitText();
	}
}
