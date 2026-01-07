using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200029A RID: 666
	[Guid("DB77D541-85C3-42E8-8649-AFBD7CF87866")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathPhantom
	{
		// Token: 0x1700104B RID: 4171
		// (get) Token: 0x06001FEE RID: 8174
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700104C RID: 4172
		// (get) Token: 0x06001FEF RID: 8175
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700104D RID: 4173
		// (get) Token: 0x06001FF0 RID: 8176
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700104E RID: 4174
		// (get) Token: 0x06001FF1 RID: 8177
		[DispId(103)]
		OMath E { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700104F RID: 4175
		// (get) Token: 0x06001FF2 RID: 8178
		// (set) Token: 0x06001FF3 RID: 8179
		[DispId(104)]
		bool Show { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001050 RID: 4176
		// (get) Token: 0x06001FF4 RID: 8180
		// (set) Token: 0x06001FF5 RID: 8181
		[DispId(105)]
		bool ZeroWid { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001051 RID: 4177
		// (get) Token: 0x06001FF6 RID: 8182
		// (set) Token: 0x06001FF7 RID: 8183
		[DispId(106)]
		bool ZeroAsc { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x06001FF8 RID: 8184
		// (set) Token: 0x06001FF9 RID: 8185
		[DispId(107)]
		bool ZeroDesc { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001053 RID: 4179
		// (get) Token: 0x06001FFA RID: 8186
		// (set) Token: 0x06001FFB RID: 8187
		[DispId(108)]
		bool Transp { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x06001FFC RID: 8188
		// (set) Token: 0x06001FFD RID: 8189
		[DispId(109)]
		bool Smash { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
