using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000288 RID: 648
	[TypeLibType(4288)]
	[DefaultMember("Type")]
	[Guid("F1F37152-1DB1-4901-AD9A-C740F99464B4")]
	[ComImport]
	public interface OMathFunction
	{
		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x06001F27 RID: 7975
		[DispId(0)]
		[IndexerName("Type")]
		WdOMathFunctionType Type { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x06001F28 RID: 7976
		[DispId(100)]
		Application Application { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x06001F29 RID: 7977
		[DispId(101)]
		int Creator { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FBA RID: 4026
		// (get) Token: 0x06001F2A RID: 7978
		[DispId(102)]
		object Parent { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FBB RID: 4027
		// (get) Token: 0x06001F2B RID: 7979
		[DispId(103)]
		Range Range { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FBC RID: 4028
		// (get) Token: 0x06001F2C RID: 7980
		[DispId(104)]
		OMathArgs Args { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FBD RID: 4029
		// (get) Token: 0x06001F2D RID: 7981
		[DispId(105)]
		OMathAcc Acc { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FBE RID: 4030
		// (get) Token: 0x06001F2E RID: 7982
		[DispId(106)]
		OMathBar Bar { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FBF RID: 4031
		// (get) Token: 0x06001F2F RID: 7983
		[DispId(107)]
		OMathBox Box { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FC0 RID: 4032
		// (get) Token: 0x06001F30 RID: 7984
		[DispId(108)]
		OMathBorderBox BorderBox { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FC1 RID: 4033
		// (get) Token: 0x06001F31 RID: 7985
		[DispId(109)]
		OMathDelim Delim { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FC2 RID: 4034
		// (get) Token: 0x06001F32 RID: 7986
		[DispId(110)]
		OMathEqArray EqArray { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FC3 RID: 4035
		// (get) Token: 0x06001F33 RID: 7987
		[DispId(111)]
		OMathFrac Frac { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FC4 RID: 4036
		// (get) Token: 0x06001F34 RID: 7988
		[DispId(112)]
		OMathFunc Func { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FC5 RID: 4037
		// (get) Token: 0x06001F35 RID: 7989
		[DispId(113)]
		OMathGroupChar GroupChar { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FC6 RID: 4038
		// (get) Token: 0x06001F36 RID: 7990
		[DispId(114)]
		OMathLimLow LimLow { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FC7 RID: 4039
		// (get) Token: 0x06001F37 RID: 7991
		[DispId(115)]
		OMathLimUpp LimUpp { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FC8 RID: 4040
		// (get) Token: 0x06001F38 RID: 7992
		[DispId(116)]
		OMathMat Mat { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FC9 RID: 4041
		// (get) Token: 0x06001F39 RID: 7993
		[DispId(117)]
		OMathNary Nary { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FCA RID: 4042
		// (get) Token: 0x06001F3A RID: 7994
		[DispId(118)]
		OMathPhantom Phantom { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FCB RID: 4043
		// (get) Token: 0x06001F3B RID: 7995
		[DispId(119)]
		OMathScrPre ScrPre { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FCC RID: 4044
		// (get) Token: 0x06001F3C RID: 7996
		[DispId(120)]
		OMathRad Rad { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FCD RID: 4045
		// (get) Token: 0x06001F3D RID: 7997
		[DispId(121)]
		OMathScrSub ScrSub { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FCE RID: 4046
		// (get) Token: 0x06001F3E RID: 7998
		[DispId(122)]
		OMathScrSubSup ScrSubSup { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FCF RID: 4047
		// (get) Token: 0x06001F3F RID: 7999
		[DispId(123)]
		OMathScrSup ScrSup { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FD0 RID: 4048
		// (get) Token: 0x06001F40 RID: 8000
		[DispId(125)]
		OMath OMath { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06001F41 RID: 8001
		[DispId(201)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		OMathFunction Remove();
	}
}
