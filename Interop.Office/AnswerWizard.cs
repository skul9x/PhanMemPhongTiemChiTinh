using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000073 RID: 115
	[Guid("000C0360-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface AnswerWizard : _IMsoDispObj
	{
		// Token: 0x1700024F RID: 591
		// (get) Token: 0x0600041D RID: 1053
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x0600041E RID: 1054
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x0600041F RID: 1055
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000420 RID: 1056
		[DispId(1610809345)]
		AnswerWizardFiles Files { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000421 RID: 1057
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearFileList();

		// Token: 0x06000422 RID: 1058
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetFileList();
	}
}
