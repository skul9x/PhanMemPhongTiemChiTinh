using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Shell32
{
	// Token: 0x02000003 RID: 3
	[TypeLibType(4096)]
	[Guid("62112AA2-EBE4-11CF-A5FB-0020AFE7292D")]
	[InterfaceType(2)]
	[ComImport]
	public interface DShellFolderViewEvents
	{
		// Token: 0x06000002 RID: 2
		[DispId(200)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void SelectionChanged();

		// Token: 0x06000003 RID: 3
		[DispId(201)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void EnumDone();

		// Token: 0x06000004 RID: 4
		[DispId(202)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool VerbInvoked();

		// Token: 0x06000005 RID: 5
		[DispId(203)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool DefaultVerbInvoked();

		// Token: 0x06000006 RID: 6
		[DispId(204)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		bool BeginDrag();
	}
}
