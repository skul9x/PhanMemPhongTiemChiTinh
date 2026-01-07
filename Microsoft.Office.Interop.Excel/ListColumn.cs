using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002F4 RID: 756
	[Guid("00024473-0000-0000-C000-000000000046")]
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[TypeLibType(4096)]
	[ComImport]
	public interface ListColumn
	{
		// Token: 0x17001F72 RID: 8050
		// (get) Token: 0x06003E61 RID: 15969
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F73 RID: 8051
		// (get) Token: 0x06003E62 RID: 15970
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F74 RID: 8052
		// (get) Token: 0x06003E63 RID: 15971
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003E64 RID: 15972
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001F75 RID: 8053
		// (get) Token: 0x06003E65 RID: 15973
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001F76 RID: 8054
		// (get) Token: 0x06003E66 RID: 15974
		[DispId(2321)]
		ListDataFormat ListDataFormat { [TypeLibFunc(64)] [DispId(2321)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F77 RID: 8055
		// (get) Token: 0x06003E67 RID: 15975
		[DispId(486)]
		int Index { [DispId(486)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F78 RID: 8056
		// (get) Token: 0x06003E68 RID: 15976
		// (set) Token: 0x06003E69 RID: 15977
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001F79 RID: 8057
		// (get) Token: 0x06003E6A RID: 15978
		[DispId(197)]
		Range Range { [DispId(197)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F7A RID: 8058
		// (get) Token: 0x06003E6B RID: 15979
		// (set) Token: 0x06003E6C RID: 15980
		[DispId(2322)]
		XlTotalsCalculation TotalsCalculation { [DispId(2322)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2322)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F7B RID: 8059
		// (get) Token: 0x06003E6D RID: 15981
		[DispId(2258)]
		XPath XPath { [DispId(2258)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F7C RID: 8060
		// (get) Token: 0x06003E6E RID: 15982
		[DispId(2323)]
		string SharePointFormula { [DispId(2323)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001F7D RID: 8061
		// (get) Token: 0x06003E6F RID: 15983
		[DispId(705)]
		Range DataBodyRange { [DispId(705)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F7E RID: 8062
		// (get) Token: 0x06003E70 RID: 15984
		[DispId(2681)]
		Range Total { [DispId(2681)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
