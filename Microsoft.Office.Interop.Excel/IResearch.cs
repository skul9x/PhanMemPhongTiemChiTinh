using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000216 RID: 534
	[Guid("000244AC-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IResearch
	{
		// Token: 0x17001217 RID: 4631
		// (get) Token: 0x06002369 RID: 9065
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001218 RID: 4632
		// (get) Token: 0x0600236A RID: 9066
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001219 RID: 4633
		// (get) Token: 0x0600236B RID: 9067
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600236C RID: 9068
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Query([MarshalAs(UnmanagedType.BStr)] [In] string ServiceID, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object QueryString, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object QueryLanguage, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object UseSelection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LaunchQuery);

		// Token: 0x0600236D RID: 9069
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsResearchService([MarshalAs(UnmanagedType.BStr)] [In] string ServiceID);

		// Token: 0x0600236E RID: 9070
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SetLanguagePair([In] int LanguageFrom, [In] int LanguageTo);
	}
}
