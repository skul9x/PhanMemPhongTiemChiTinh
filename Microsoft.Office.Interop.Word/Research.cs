using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002B3 RID: 691
	[Guid("E6AAEC05-E543-4085-BA92-9BF7D2474F51")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Research
	{
		// Token: 0x170010F0 RID: 4336
		// (get) Token: 0x060020DE RID: 8414
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010F1 RID: 4337
		// (get) Token: 0x060020DF RID: 8415
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x060020E0 RID: 8416
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060020E1 RID: 8417
		[DispId(500)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Query([MarshalAs(UnmanagedType.BStr)] [In] string ServiceID, [MarshalAs(UnmanagedType.BStr)] [In] string QueryString = "", [In] WdLanguageID QueryLanguage = WdLanguageID.wdLanguageNone, [In] bool UseSelection = false, [In] bool LaunchQuery = true);

		// Token: 0x060020E2 RID: 8418
		[DispId(501)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object SetLanguagePair([In] WdLanguageID LanguageFrom, [In] WdLanguageID LanguageTo);

		// Token: 0x060020E3 RID: 8419
		[DispId(502)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		bool IsResearchService([MarshalAs(UnmanagedType.BStr)] [In] string ServiceID);

		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x060020E4 RID: 8420
		// (set) Token: 0x060020E5 RID: 8421
		[DispId(1003)]
		string FavoriteService { [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1003)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
