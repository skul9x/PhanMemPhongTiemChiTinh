using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000DE RID: 222
	[Guid("00020959-0000-0000-C000-000000000046")]
	[DefaultMember("Range")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Section
	{
		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000593 RID: 1427
		[DispId(0)]
		[IndexerName("Range")]
		Range Range { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000594 RID: 1428
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000595 RID: 1429
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000596 RID: 1430
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000597 RID: 1431
		// (set) Token: 0x06000598 RID: 1432
		[DispId(1101)]
		PageSetup PageSetup { [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1101)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000599 RID: 1433
		[DispId(121)]
		HeadersFooters Headers { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x0600059A RID: 1434
		[DispId(122)]
		HeadersFooters Footers { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600059B RID: 1435
		// (set) Token: 0x0600059C RID: 1436
		[DispId(123)]
		bool ProtectedForForms { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x0600059D RID: 1437
		[DispId(124)]
		int Index { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x0600059E RID: 1438
		// (set) Token: 0x0600059F RID: 1439
		[DispId(1100)]
		Borders Borders { [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(1100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Interface)] [param: In] set; }
	}
}
