using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000285 RID: 645
	[TypeLibType(4288)]
	[Guid("E4442A83-F623-459C-8E95-8BFB44DCF23A")]
	[ComImport]
	public interface OMath
	{
		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06001EFF RID: 7935
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06001F00 RID: 7936
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x06001F01 RID: 7937
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x06001F02 RID: 7938
		[DispId(103)]
		Range Range { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x06001F03 RID: 7939
		[DispId(104)]
		OMathFunctions Functions { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x06001F04 RID: 7940
		// (set) Token: 0x06001F05 RID: 7941
		[DispId(105)]
		WdOMathType Type { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x06001F06 RID: 7942
		[DispId(106)]
		OMath ParentOMath { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x06001F07 RID: 7943
		[DispId(107)]
		OMathFunction ParentFunction { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06001F08 RID: 7944
		[DispId(108)]
		OMathMatRow ParentRow { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x06001F09 RID: 7945
		[DispId(109)]
		OMathMatCol ParentCol { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x06001F0A RID: 7946
		[DispId(110)]
		OMath ParentArg { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x06001F0B RID: 7947
		[DispId(111)]
		int ArgIndex { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x06001F0C RID: 7948
		[DispId(112)]
		int NestingLevel { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x06001F0D RID: 7949
		// (set) Token: 0x06001F0E RID: 7950
		[DispId(113)]
		int ArgSize { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x06001F0F RID: 7951
		[DispId(114)]
		OMathBreaks Breaks { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x06001F10 RID: 7952
		// (set) Token: 0x06001F11 RID: 7953
		[DispId(115)]
		WdOMathJc Justification { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x06001F12 RID: 7954
		// (set) Token: 0x06001F13 RID: 7955
		[DispId(116)]
		int AlignPoint { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06001F14 RID: 7956
		[DispId(200)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Linearize();

		// Token: 0x06001F15 RID: 7957
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BuildUp();

		// Token: 0x06001F16 RID: 7958
		[DispId(202)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove();

		// Token: 0x06001F17 RID: 7959
		[DispId(203)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertToMathText();

		// Token: 0x06001F18 RID: 7960
		[DispId(204)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertToNormalText();

		// Token: 0x06001F19 RID: 7961
		[DispId(205)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ConvertToLiteralText();
	}
}
