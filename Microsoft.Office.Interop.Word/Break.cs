using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000266 RID: 614
	[Guid("79635BF1-BD1D-4B3F-A520-C1106F1AAAD8")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Break
	{
		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x06001DEA RID: 7658
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x06001DEB RID: 7659
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06001DEC RID: 7660
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06001DED RID: 7661
		[DispId(2)]
		Range Range { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06001DEE RID: 7662
		[DispId(3)]
		int PageIndex { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
