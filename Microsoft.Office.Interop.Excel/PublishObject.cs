using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001B0 RID: 432
	[TypeLibType(4288)]
	[Guid("00024444-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PublishObject
	{
		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x06001E4F RID: 7759
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x06001E50 RID: 7760
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x06001E51 RID: 7761
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001E52 RID: 7762
		[DispId(117)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06001E53 RID: 7763
		[DispId(1895)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Publish([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Create);

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x06001E54 RID: 7764
		[DispId(1894)]
		string DivID { [DispId(1894)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x06001E55 RID: 7765
		[DispId(751)]
		string Sheet { [DispId(751)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06001E56 RID: 7766
		[DispId(685)]
		XlSourceType SourceType { [DispId(685)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x06001E57 RID: 7767
		[DispId(222)]
		string Source { [DispId(222)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x06001E58 RID: 7768
		// (set) Token: 0x06001E59 RID: 7769
		[DispId(1893)]
		XlHtmlType HtmlType { [DispId(1893)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1893)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x06001E5A RID: 7770
		// (set) Token: 0x06001E5B RID: 7771
		[DispId(199)]
		string Title { [DispId(199)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(199)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x06001E5C RID: 7772
		// (set) Token: 0x06001E5D RID: 7773
		[DispId(1415)]
		string Filename { [DispId(1415)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1415)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x06001E5E RID: 7774
		// (set) Token: 0x06001E5F RID: 7775
		[DispId(2178)]
		bool AutoRepublish { [DispId(2178)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2178)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
