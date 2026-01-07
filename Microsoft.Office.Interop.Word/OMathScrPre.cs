using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200029B RID: 667
	[TypeLibType(4288)]
	[Guid("AFAF0C0E-8603-40F6-8FD1-42726CAC21E3")]
	[ComImport]
	public interface OMathScrPre
	{
		// Token: 0x17001055 RID: 4181
		// (get) Token: 0x06001FFE RID: 8190
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001056 RID: 4182
		// (get) Token: 0x06001FFF RID: 8191
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001057 RID: 4183
		// (get) Token: 0x06002000 RID: 8192
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x06002001 RID: 8193
		[DispId(103)]
		OMath Sub { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x06002002 RID: 8194
		[DispId(104)]
		OMath Sup { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x06002003 RID: 8195
		[DispId(105)]
		OMath E { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002004 RID: 8196
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OMathFunction ToScrSubSup();
	}
}
