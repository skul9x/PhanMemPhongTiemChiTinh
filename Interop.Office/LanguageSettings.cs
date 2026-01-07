using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x0200008A RID: 138
	[TypeLibType(4288)]
	[Guid("000C0353-0000-0000-C000-000000000046")]
	[ComImport]
	public interface LanguageSettings : _IMsoDispObj
	{
		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060004DA RID: 1242
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060004DB RID: 1243
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060004DC RID: 1244
		[DispId(1)]
		int LanguageID { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060004DD RID: 1245
		[DispId(2)]
		bool LanguagePreferredForEditing { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
