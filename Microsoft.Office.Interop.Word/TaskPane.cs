using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000241 RID: 577
	[TypeLibType(4288)]
	[Guid("B9F1A4E2-0D0A-43B7-8495-139E7ACBD840")]
	[ComImport]
	public interface TaskPane
	{
		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x06001D57 RID: 7511
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06001D58 RID: 7512
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x06001D59 RID: 7513
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x06001D5A RID: 7514
		// (set) Token: 0x06001D5B RID: 7515
		[DispId(1003)]
		bool Visible { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
