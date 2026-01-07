using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000073 RID: 115
	[TypeLibType(4288)]
	[Guid("000C0360-0000-0000-C000-000000000046")]
	[ComImport]
	public interface AnswerWizard : _IMsoDispObj
	{
		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000447 RID: 1095
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000448 RID: 1096
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000449 RID: 1097
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x0600044A RID: 1098
		[DispId(1610809345)]
		AnswerWizardFiles Files { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600044B RID: 1099
		[DispId(1610809346)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearFileList();

		// Token: 0x0600044C RID: 1100
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetFileList();
	}
}
