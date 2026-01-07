using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200014A RID: 330
	[TypeLibType(4288)]
	[Guid("00020994-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ListGallery
	{
		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06000EE3 RID: 3811
		[DispId(1)]
		ListTemplates ListTemplates { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06000EE4 RID: 3812
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06000EE5 RID: 3813
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06000EE6 RID: 3814
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06000EE7 RID: 3815
		[DispId(101)]
		bool Modified { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000EE8 RID: 3816
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset([In] int Index);
	}
}
