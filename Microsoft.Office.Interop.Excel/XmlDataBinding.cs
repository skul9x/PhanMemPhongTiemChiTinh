using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002F9 RID: 761
	[DefaultMember("_Default")]
	[Guid("00024478-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface XmlDataBinding
	{
		// Token: 0x17001F98 RID: 8088
		// (get) Token: 0x06003E90 RID: 16016
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F99 RID: 8089
		// (get) Token: 0x06003E91 RID: 16017
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F9A RID: 8090
		// (get) Token: 0x06003E92 RID: 16018
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001F9B RID: 8091
		// (get) Token: 0x06003E93 RID: 16019
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06003E94 RID: 16020
		[DispId(1417)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		XlXmlImportResult Refresh();

		// Token: 0x06003E95 RID: 16021
		[DispId(2329)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void LoadSettings([MarshalAs(UnmanagedType.BStr)] [In] string Url);

		// Token: 0x06003E96 RID: 16022
		[DispId(2330)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void ClearSettings();

		// Token: 0x17001F9C RID: 8092
		// (get) Token: 0x06003E97 RID: 16023
		[DispId(2331)]
		string SourceUrl { [DispId(2331)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
