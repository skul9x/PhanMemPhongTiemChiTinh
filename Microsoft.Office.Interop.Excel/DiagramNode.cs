using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200000F RID: 15
	[Guid("000C0370-0000-0000-C000-000000000046")]
	[TypeLibType(4304)]
	[ComImport]
	public interface DiagramNode : _IMsoDispObj
	{
		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000123 RID: 291
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000124 RID: 292
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000125 RID: 293
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode AddNode([In] MsoRelativeNodePosition pos = MsoRelativeNodePosition.msoAfterNode, [In] MsoDiagramNodeType nodeType = MsoDiagramNodeType.msoDiagramNode);

		// Token: 0x06000126 RID: 294
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06000127 RID: 295
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void MoveNode([MarshalAs(UnmanagedType.Interface)] [In] DiagramNode pTargetNode, [In] MsoRelativeNodePosition pos);

		// Token: 0x06000128 RID: 296
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ReplaceNode([MarshalAs(UnmanagedType.Interface)] [In] DiagramNode pTargetNode);

		// Token: 0x06000129 RID: 297
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SwapNode([MarshalAs(UnmanagedType.Interface)] [In] DiagramNode pTargetNode, [In] bool swapChildren = true);

		// Token: 0x0600012A RID: 298
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode CloneNode([In] bool copyChildren, [MarshalAs(UnmanagedType.Interface)] [In] DiagramNode pTargetNode, [In] MsoRelativeNodePosition pos = MsoRelativeNodePosition.msoAfterNode);

		// Token: 0x0600012B RID: 299
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void TransferChildren([MarshalAs(UnmanagedType.Interface)] [In] DiagramNode pReceivingNode);

		// Token: 0x0600012C RID: 300
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode NextNode();

		// Token: 0x0600012D RID: 301
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DiagramNode PrevNode();

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600012E RID: 302
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600012F RID: 303
		[DispId(101)]
		DiagramNodeChildren Children { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000130 RID: 304
		[DispId(102)]
		Shape Shape { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000131 RID: 305
		[DispId(103)]
		DiagramNode Root { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000132 RID: 306
		[DispId(104)]
		IMsoDiagram Diagram { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000133 RID: 307
		// (set) Token: 0x06000134 RID: 308
		[DispId(105)]
		MsoOrgChartLayoutType Layout { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000135 RID: 309
		[DispId(106)]
		Shape TextShape { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
