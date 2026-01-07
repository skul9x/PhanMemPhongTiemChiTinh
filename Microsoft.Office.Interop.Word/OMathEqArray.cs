using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200028E RID: 654
	[TypeLibType(4288)]
	[Guid("1F998A61-71C6-44C2-A0F2-1D66169B47CB")]
	[ComImport]
	public interface OMathEqArray
	{
		// Token: 0x17000FF9 RID: 4089
		// (get) Token: 0x06001F7E RID: 8062
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FFA RID: 4090
		// (get) Token: 0x06001F7F RID: 8063
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FFB RID: 4091
		// (get) Token: 0x06001F80 RID: 8064
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FFC RID: 4092
		// (get) Token: 0x06001F81 RID: 8065
		[DispId(103)]
		OMathArgs E { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x06001F82 RID: 8066
		// (set) Token: 0x06001F83 RID: 8067
		[DispId(104)]
		bool MaxDist { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x06001F84 RID: 8068
		// (set) Token: 0x06001F85 RID: 8069
		[DispId(105)]
		bool ObjDist { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FFF RID: 4095
		// (get) Token: 0x06001F86 RID: 8070
		// (set) Token: 0x06001F87 RID: 8071
		[DispId(106)]
		WdOMathVertAlignType Align { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001000 RID: 4096
		// (get) Token: 0x06001F88 RID: 8072
		// (set) Token: 0x06001F89 RID: 8073
		[DispId(107)]
		WdOMathSpacingRule RowSpacingRule { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001001 RID: 4097
		// (get) Token: 0x06001F8A RID: 8074
		// (set) Token: 0x06001F8B RID: 8075
		[DispId(108)]
		int RowSpacing { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
