using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000231 RID: 561
	[TypeLibType(4304)]
	[Guid("000209EC-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Diagram
	{
		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x06001CA0 RID: 7328
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x06001CA1 RID: 7329
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x06001CA2 RID: 7330
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x06001CA3 RID: 7331
		[DispId(101)]
		DiagramNodes Nodes { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E51 RID: 3665
		// (get) Token: 0x06001CA4 RID: 7332
		[DispId(102)]
		MsoDiagramType Type { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E52 RID: 3666
		// (get) Token: 0x06001CA5 RID: 7333
		// (set) Token: 0x06001CA6 RID: 7334
		[DispId(103)]
		MsoTriState AutoLayout { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E53 RID: 3667
		// (get) Token: 0x06001CA7 RID: 7335
		// (set) Token: 0x06001CA8 RID: 7336
		[DispId(104)]
		MsoTriState Reverse { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E54 RID: 3668
		// (get) Token: 0x06001CA9 RID: 7337
		// (set) Token: 0x06001CAA RID: 7338
		[DispId(105)]
		MsoTriState AutoFormat { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001CAB RID: 7339
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Convert([In] MsoDiagramType Type);

		// Token: 0x06001CAC RID: 7340
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void FitText();
	}
}
