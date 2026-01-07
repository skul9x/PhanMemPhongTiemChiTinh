using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x020000F9 RID: 249
	[TypeLibType(4288)]
	[Guid("0002093E-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Endnote
	{
		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x06000794 RID: 1940
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x06000795 RID: 1941
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000796 RID: 1942
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000797 RID: 1943
		[DispId(4)]
		Range Range { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000798 RID: 1944
		[DispId(5)]
		Range Reference { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000799 RID: 1945
		[DispId(6)]
		int Index { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600079A RID: 1946
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
