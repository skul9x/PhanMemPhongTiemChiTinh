using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200023E RID: 574
	[TypeLibType(4288)]
	[Guid("BF043168-F4DE-4E7C-B206-741A8B3EF71A")]
	[ComImport]
	public interface EndnoteOptions
	{
		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x06001D41 RID: 7489
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x06001D42 RID: 7490
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x06001D43 RID: 7491
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x06001D44 RID: 7492
		// (set) Token: 0x06001D45 RID: 7493
		[DispId(100)]
		WdEndnoteLocation Location { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x06001D46 RID: 7494
		// (set) Token: 0x06001D47 RID: 7495
		[DispId(101)]
		WdNoteNumberStyle NumberStyle { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x06001D48 RID: 7496
		// (set) Token: 0x06001D49 RID: 7497
		[DispId(102)]
		int StartingNumber { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x06001D4A RID: 7498
		// (set) Token: 0x06001D4B RID: 7499
		[DispId(103)]
		WdNumberingRule NumberingRule { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
