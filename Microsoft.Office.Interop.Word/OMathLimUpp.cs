using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000293 RID: 659
	[Guid("FC9086C6-0287-4997-B2E1-816C334A22F8")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathLimUpp
	{
		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x06001FA8 RID: 8104
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x06001FA9 RID: 8105
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700101B RID: 4123
		// (get) Token: 0x06001FAA RID: 8106
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700101C RID: 4124
		// (get) Token: 0x06001FAB RID: 8107
		[DispId(103)]
		OMath E { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700101D RID: 4125
		// (get) Token: 0x06001FAC RID: 8108
		[DispId(104)]
		OMath Lim { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001FAD RID: 8109
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OMathFunction ToLimLow();
	}
}
