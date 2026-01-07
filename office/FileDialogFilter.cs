using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000AB RID: 171
	[TypeLibType(4288)]
	[Guid("000C0364-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FileDialogFilter : _IMsoDispObj
	{
		// Token: 0x17000370 RID: 880
		// (get) Token: 0x0600063B RID: 1595
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x0600063C RID: 1596
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x0600063D RID: 1597
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x0600063E RID: 1598
		[DispId(1610809345)]
		string Extensions { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x0600063F RID: 1599
		[DispId(1610809346)]
		string Description { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
