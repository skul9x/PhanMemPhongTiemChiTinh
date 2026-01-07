using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000294 RID: 660
	[Guid("3E061A7E-67AD-4EAA-BC1E-55057D5E596F")]
	[TypeLibType(4288)]
	[ComImport]
	public interface OMathMat
	{
		// Token: 0x1700101E RID: 4126
		// (get) Token: 0x06001FAE RID: 8110
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700101F RID: 4127
		// (get) Token: 0x06001FAF RID: 8111
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001020 RID: 4128
		// (get) Token: 0x06001FB0 RID: 8112
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001021 RID: 4129
		// (get) Token: 0x06001FB1 RID: 8113
		[DispId(103)]
		OMathMatRows Rows { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001022 RID: 4130
		// (get) Token: 0x06001FB2 RID: 8114
		[DispId(104)]
		OMathMatCols Cols { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001023 RID: 4131
		// (get) Token: 0x06001FB3 RID: 8115
		[DispId(105)]
		OMath Cell { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001024 RID: 4132
		// (get) Token: 0x06001FB4 RID: 8116
		// (set) Token: 0x06001FB5 RID: 8117
		[DispId(106)]
		WdOMathVertAlignType Align { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001025 RID: 4133
		// (get) Token: 0x06001FB6 RID: 8118
		// (set) Token: 0x06001FB7 RID: 8119
		[DispId(107)]
		bool PlcHoldHidden { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001026 RID: 4134
		// (get) Token: 0x06001FB8 RID: 8120
		// (set) Token: 0x06001FB9 RID: 8121
		[DispId(108)]
		WdOMathSpacingRule RowSpacingRule { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001027 RID: 4135
		// (get) Token: 0x06001FBA RID: 8122
		// (set) Token: 0x06001FBB RID: 8123
		[DispId(109)]
		int RowSpacing { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001028 RID: 4136
		// (get) Token: 0x06001FBC RID: 8124
		// (set) Token: 0x06001FBD RID: 8125
		[DispId(110)]
		int ColSpacing { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001029 RID: 4137
		// (get) Token: 0x06001FBE RID: 8126
		// (set) Token: 0x06001FBF RID: 8127
		[DispId(111)]
		WdOMathSpacingRule ColGapRule { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700102A RID: 4138
		// (get) Token: 0x06001FC0 RID: 8128
		// (set) Token: 0x06001FC1 RID: 8129
		[DispId(112)]
		int ColGap { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
