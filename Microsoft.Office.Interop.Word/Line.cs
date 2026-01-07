using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000262 RID: 610
	[TypeLibType(4288)]
	[Guid("AE6CE2F5-B9D3-407D-85A8-0F10C63289A4")]
	[ComImport]
	public interface Line
	{
		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x06001DCA RID: 7626
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x06001DCB RID: 7627
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x06001DCC RID: 7628
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x06001DCD RID: 7629
		[DispId(2)]
		WdLineType LineType { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EF8 RID: 3832
		// (get) Token: 0x06001DCE RID: 7630
		[DispId(3)]
		int Left { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EF9 RID: 3833
		// (get) Token: 0x06001DCF RID: 7631
		[DispId(4)]
		int Top { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EFA RID: 3834
		// (get) Token: 0x06001DD0 RID: 7632
		[DispId(5)]
		int Width { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EFB RID: 3835
		// (get) Token: 0x06001DD1 RID: 7633
		[DispId(6)]
		int Height { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EFC RID: 3836
		// (get) Token: 0x06001DD2 RID: 7634
		[DispId(7)]
		Range Range { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x06001DD3 RID: 7635
		[DispId(8)]
		Rectangles Rectangles { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
