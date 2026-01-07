using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200008A RID: 138
	[TypeLibType(4288)]
	[Guid("000C0353-0000-0000-C000-000000000046")]
	[ComImport]
	public interface LanguageSettings : _IMsoDispObj
	{
		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000509 RID: 1289
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x0600050A RID: 1290
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x0600050B RID: 1291
		[DispId(1)]
		int LanguageID { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600050C RID: 1292
		[DispId(2)]
		bool LanguagePreferredForEditing { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x0600050D RID: 1293
		[DispId(3)]
		object Parent { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
