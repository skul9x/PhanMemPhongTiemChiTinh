using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020001DE RID: 478
	[Guid("000209E1-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OtherCorrectionsException
	{
		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x060015C2 RID: 5570
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x060015C3 RID: 5571
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x060015C4 RID: 5572
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x060015C5 RID: 5573
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x060015C6 RID: 5574
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060015C7 RID: 5575
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
