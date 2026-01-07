using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200028C RID: 652
	[Guid("2503B6EE-0889-44DF-B920-6D6F9659DEA3")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathBorderBox
	{
		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x06001F58 RID: 8024
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x06001F59 RID: 8025
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x06001F5A RID: 8026
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x06001F5B RID: 8027
		[DispId(103)]
		OMath E { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x06001F5C RID: 8028
		// (set) Token: 0x06001F5D RID: 8029
		[DispId(104)]
		bool HideTop { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FE7 RID: 4071
		// (get) Token: 0x06001F5E RID: 8030
		// (set) Token: 0x06001F5F RID: 8031
		[DispId(105)]
		bool HideBot { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FE8 RID: 4072
		// (get) Token: 0x06001F60 RID: 8032
		// (set) Token: 0x06001F61 RID: 8033
		[DispId(106)]
		bool HideLeft { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x06001F62 RID: 8034
		// (set) Token: 0x06001F63 RID: 8035
		[DispId(107)]
		bool HideRight { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FEA RID: 4074
		// (get) Token: 0x06001F64 RID: 8036
		// (set) Token: 0x06001F65 RID: 8037
		[DispId(108)]
		bool StrikeH { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FEB RID: 4075
		// (get) Token: 0x06001F66 RID: 8038
		// (set) Token: 0x06001F67 RID: 8039
		[DispId(109)]
		bool StrikeV { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x06001F68 RID: 8040
		// (set) Token: 0x06001F69 RID: 8041
		[DispId(110)]
		bool StrikeBLTR { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FED RID: 4077
		// (get) Token: 0x06001F6A RID: 8042
		// (set) Token: 0x06001F6B RID: 8043
		[DispId(111)]
		bool StrikeTLBR { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
