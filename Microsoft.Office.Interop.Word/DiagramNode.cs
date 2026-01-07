using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200022E RID: 558
	[Guid("000209E9-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface DiagramNode
	{
		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x06001C7C RID: 7292
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x06001C7D RID: 7293
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x06001C7E RID: 7294
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x06001C7F RID: 7295
		[DispId(101)]
		DiagramNodeChildren Children { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06001C80 RID: 7296
		[DispId(102)]
		Shape Shape { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x06001C81 RID: 7297
		[DispId(103)]
		DiagramNode Root { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x06001C82 RID: 7298
		[DispId(104)]
		Diagram Diagram { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x06001C83 RID: 7299
		// (set) Token: 0x06001C84 RID: 7300
		[DispId(105)]
		MsoOrgChartLayoutType Layout { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06001C85 RID: 7301
		[DispId(106)]
		Shape TextShape { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001C86 RID: 7302
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode AddNode([In] MsoRelativeNodePosition Pos = MsoRelativeNodePosition.msoAfterNode, [In] MsoDiagramNodeType NodeType = MsoDiagramNodeType.msoDiagramNode);

		// Token: 0x06001C87 RID: 7303
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001C88 RID: 7304
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MoveNode([MarshalAs(UnmanagedType.Interface)] out DiagramNode TargetNode, [In] MsoRelativeNodePosition Pos);

		// Token: 0x06001C89 RID: 7305
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplaceNode([MarshalAs(UnmanagedType.Interface)] out DiagramNode TargetNode);

		// Token: 0x06001C8A RID: 7306
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SwapNode([MarshalAs(UnmanagedType.Interface)] out DiagramNode TargetNode, [In] MsoRelativeNodePosition Pos = (MsoRelativeNodePosition)(-1));

		// Token: 0x06001C8B RID: 7307
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode CloneNode([In] bool copyChildren, [MarshalAs(UnmanagedType.Interface)] out DiagramNode TargetNode = null, [In] MsoRelativeNodePosition Pos = MsoRelativeNodePosition.msoAfterNode);

		// Token: 0x06001C8C RID: 7308
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TransferChildren([MarshalAs(UnmanagedType.Interface)] out DiagramNode ReceivingNode);

		// Token: 0x06001C8D RID: 7309
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode NextNode();

		// Token: 0x06001C8E RID: 7310
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode PrevNode();
	}
}
