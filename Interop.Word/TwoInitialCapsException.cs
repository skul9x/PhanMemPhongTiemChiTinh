using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000F4 RID: 244
	[Guid("00020943-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface TwoInitialCapsException
	{
		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000750 RID: 1872
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000751 RID: 1873
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000752 RID: 1874
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000753 RID: 1875
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000754 RID: 1876
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06000755 RID: 1877
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
