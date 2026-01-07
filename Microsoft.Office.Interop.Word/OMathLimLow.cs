using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000292 RID: 658
	[TypeLibType(4288)]
	[Guid("74DE9576-8E99-4E28-912B-CB30747C60CE")]
	[ComImport]
	public interface OMathLimLow
	{
		// Token: 0x17001014 RID: 4116
		// (get) Token: 0x06001FA2 RID: 8098
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x06001FA3 RID: 8099
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x06001FA4 RID: 8100
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001017 RID: 4119
		// (get) Token: 0x06001FA5 RID: 8101
		[DispId(103)]
		OMath E { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001018 RID: 4120
		// (get) Token: 0x06001FA6 RID: 8102
		[DispId(104)]
		OMath Lim { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001FA7 RID: 8103
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OMathFunction ToLimUpp();
	}
}
