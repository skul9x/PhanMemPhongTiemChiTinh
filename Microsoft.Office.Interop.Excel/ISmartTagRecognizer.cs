using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001CD RID: 461
	[DefaultMember("_Default")]
	[Guid("00024462-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ISmartTagRecognizer
	{
		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x06002013 RID: 8211
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x06002014 RID: 8212
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x06002015 RID: 8213
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x06002016 RID: 8214
		// (set) Token: 0x06002017 RID: 8215
		[DispId(600)]
		bool Enabled { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x06002018 RID: 8216
		[DispId(2216)]
		string progID { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x06002019 RID: 8217
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000FDC RID: 4060
		// (get) Token: 0x0600201A RID: 8218
		[DispId(289)]
		string FullName { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
