using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000268 RID: 616
	[Guid("352840A9-AF7D-4CA4-87FC-21C68FDAB3E4")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Page
	{
		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06001DF5 RID: 7669
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x06001DF6 RID: 7670
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x06001DF7 RID: 7671
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x06001DF8 RID: 7672
		[DispId(2)]
		int Left { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x06001DF9 RID: 7673
		[DispId(3)]
		int Top { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x06001DFA RID: 7674
		[DispId(4)]
		int Width { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x06001DFB RID: 7675
		[DispId(5)]
		int Height { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06001DFC RID: 7676
		[DispId(6)]
		Rectangles Rectangles { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x06001DFD RID: 7677
		[DispId(7)]
		Breaks Breaks { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06001DFE RID: 7678
		[DispId(8)]
		object EnhMetaFileBits { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
