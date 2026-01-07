using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200023C RID: 572
	[TypeLibType(4288)]
	[Guid("1498F56D-ED33-41F9-B37B-EF30E50B08AC")]
	[ComImport]
	public interface ConditionalStyle
	{
		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x06001D24 RID: 7460
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x06001D25 RID: 7461
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x06001D26 RID: 7462
		[DispId(100)]
		object Parent { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x06001D27 RID: 7463
		[DispId(1)]
		Shading Shading { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x06001D28 RID: 7464
		// (set) Token: 0x06001D29 RID: 7465
		[DispId(2)]
		Borders Borders { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06001D2A RID: 7466
		// (set) Token: 0x06001D2B RID: 7467
		[DispId(3)]
		float BottomPadding { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06001D2C RID: 7468
		// (set) Token: 0x06001D2D RID: 7469
		[DispId(4)]
		float TopPadding { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06001D2E RID: 7470
		// (set) Token: 0x06001D2F RID: 7471
		[DispId(5)]
		float LeftPadding { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x06001D30 RID: 7472
		// (set) Token: 0x06001D31 RID: 7473
		[DispId(6)]
		float RightPadding { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x06001D32 RID: 7474
		// (set) Token: 0x06001D33 RID: 7475
		[DispId(9)]
		ParagraphFormat ParagraphFormat { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x06001D34 RID: 7476
		// (set) Token: 0x06001D35 RID: 7477
		[DispId(10)]
		Font Font { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }
	}
}
