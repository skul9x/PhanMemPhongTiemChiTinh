using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200023D RID: 573
	[TypeLibType(4288)]
	[Guid("BEA85A24-D7DA-4F3D-B58C-ED90FB01D615")]
	[ComImport]
	public interface FootnoteOptions
	{
		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x06001D36 RID: 7478
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x06001D37 RID: 7479
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06001D38 RID: 7480
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x06001D39 RID: 7481
		// (set) Token: 0x06001D3A RID: 7482
		[DispId(100)]
		WdFootnoteLocation Location { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x06001D3B RID: 7483
		// (set) Token: 0x06001D3C RID: 7484
		[DispId(101)]
		WdNoteNumberStyle NumberStyle { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x06001D3D RID: 7485
		// (set) Token: 0x06001D3E RID: 7486
		[DispId(102)]
		int StartingNumber { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x06001D3F RID: 7487
		// (set) Token: 0x06001D40 RID: 7488
		[DispId(103)]
		WdNumberingRule NumberingRule { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
