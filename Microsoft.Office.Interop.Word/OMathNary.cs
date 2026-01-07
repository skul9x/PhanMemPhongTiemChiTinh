using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000299 RID: 665
	[Guid("CEBD4184-4E6D-4FC6-A42D-2142B1B76AF5")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathNary
	{
		// Token: 0x17001040 RID: 4160
		// (get) Token: 0x06001FDE RID: 8158
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001041 RID: 4161
		// (get) Token: 0x06001FDF RID: 8159
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001042 RID: 4162
		// (get) Token: 0x06001FE0 RID: 8160
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001043 RID: 4163
		// (get) Token: 0x06001FE1 RID: 8161
		[DispId(103)]
		OMath Sub { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001044 RID: 4164
		// (get) Token: 0x06001FE2 RID: 8162
		[DispId(104)]
		OMath Sup { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001045 RID: 4165
		// (get) Token: 0x06001FE3 RID: 8163
		[DispId(105)]
		OMath E { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001046 RID: 4166
		// (get) Token: 0x06001FE4 RID: 8164
		// (set) Token: 0x06001FE5 RID: 8165
		[DispId(106)]
		short Char { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001047 RID: 4167
		// (get) Token: 0x06001FE6 RID: 8166
		// (set) Token: 0x06001FE7 RID: 8167
		[DispId(107)]
		bool Grow { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001048 RID: 4168
		// (get) Token: 0x06001FE8 RID: 8168
		// (set) Token: 0x06001FE9 RID: 8169
		[DispId(108)]
		bool SubSupLim { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001049 RID: 4169
		// (get) Token: 0x06001FEA RID: 8170
		// (set) Token: 0x06001FEB RID: 8171
		[DispId(109)]
		bool HideSub { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700104A RID: 4170
		// (get) Token: 0x06001FEC RID: 8172
		// (set) Token: 0x06001FED RID: 8173
		[DispId(110)]
		bool HideSup { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
