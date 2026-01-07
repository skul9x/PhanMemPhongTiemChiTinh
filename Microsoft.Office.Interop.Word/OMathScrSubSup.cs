using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200029E RID: 670
	[Guid("DC489AD4-23C4-4F4B-990F-45A51C7C0C4F")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathScrSubSup
	{
		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x06002011 RID: 8209
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x06002012 RID: 8210
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x06002013 RID: 8211
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x06002014 RID: 8212
		[DispId(103)]
		OMath E { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x06002015 RID: 8213
		[DispId(104)]
		OMath Sub { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x06002016 RID: 8214
		[DispId(105)]
		OMath Sup { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x06002017 RID: 8215
		// (set) Token: 0x06002018 RID: 8216
		[DispId(106)]
		bool AlignScripts { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002019 RID: 8217
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OMathFunction RemoveSub();

		// Token: 0x0600201A RID: 8218
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OMathFunction RemoveSup();

		// Token: 0x0600201B RID: 8219
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OMathFunction ToScrPre();
	}
}
