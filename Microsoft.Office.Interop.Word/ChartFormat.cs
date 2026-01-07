using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000309 RID: 777
	[Guid("B66D3C1A-4541-4961-B35B-A353C03F6A99")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ChartFormat
	{
		// Token: 0x1700139C RID: 5020
		// (get) Token: 0x06002565 RID: 9573
		[DispId(1610743808)]
		FillFormat Fill { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700139D RID: 5021
		// (get) Token: 0x06002566 RID: 9574
		[DispId(1610743809)]
		GlowFormat Glow { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700139E RID: 5022
		// (get) Token: 0x06002567 RID: 9575
		[DispId(1610743810)]
		LineFormat Line { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700139F RID: 5023
		// (get) Token: 0x06002568 RID: 9576
		[DispId(1610743811)]
		object Parent { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170013A0 RID: 5024
		// (get) Token: 0x06002569 RID: 9577
		[DispId(1610743812)]
		PictureFormat PictureFormat { [DispId(1610743812)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013A1 RID: 5025
		// (get) Token: 0x0600256A RID: 9578
		[DispId(1610743813)]
		ShadowFormat Shadow { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013A2 RID: 5026
		// (get) Token: 0x0600256B RID: 9579
		[DispId(1610743814)]
		SoftEdgeFormat SoftEdge { [DispId(1610743814)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013A3 RID: 5027
		// (get) Token: 0x0600256C RID: 9580
		[DispId(1610743815)]
		TextFrame2 TextFrame2 { [DispId(1610743815)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013A4 RID: 5028
		// (get) Token: 0x0600256D RID: 9581
		[DispId(1610743816)]
		ThreeDFormat ThreeD { [DispId(1610743816)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170013A5 RID: 5029
		// (get) Token: 0x0600256E RID: 9582
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170013A6 RID: 5030
		// (get) Token: 0x0600256F RID: 9583
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
