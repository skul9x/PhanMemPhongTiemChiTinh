using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001E3 RID: 483
	[TypeLibType(4112)]
	[Guid("00024478-0001-0000-C000-000000000046")]
	[DefaultMember("_Default")]
	[ComImport]
	public interface IXmlDataBinding
	{
		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x060020FF RID: 8447
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x06002100 RID: 8448
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x06002101 RID: 8449
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x06002102 RID: 8450
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002103 RID: 8451
		[MethodImpl(MethodImplOptions.InternalCall)]
		XlXmlImportResult Refresh();

		// Token: 0x06002104 RID: 8452
		[MethodImpl(MethodImplOptions.InternalCall)]
		void LoadSettings([MarshalAs(UnmanagedType.BStr)] [In] string Url);

		// Token: 0x06002105 RID: 8453
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ClearSettings();

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x06002106 RID: 8454
		[DispId(2331)]
		string SourceUrl { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
