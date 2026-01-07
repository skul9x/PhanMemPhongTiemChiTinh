using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200022E RID: 558
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00020857-0000-0000-C000-000000000046")]
	[ComImport]
	public interface AddIn
	{
		// Token: 0x1700134F RID: 4943
		// (get) Token: 0x060026F3 RID: 9971
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001350 RID: 4944
		// (get) Token: 0x060026F4 RID: 9972
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001351 RID: 4945
		// (get) Token: 0x060026F5 RID: 9973
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001352 RID: 4946
		// (get) Token: 0x060026F6 RID: 9974
		[DispId(574)]
		string Author { [TypeLibFunc(64)] [DispId(574)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001353 RID: 4947
		// (get) Token: 0x060026F7 RID: 9975
		[DispId(575)]
		string Comments { [DispId(575)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001354 RID: 4948
		// (get) Token: 0x060026F8 RID: 9976
		[DispId(289)]
		string FullName { [DispId(289)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001355 RID: 4949
		// (get) Token: 0x060026F9 RID: 9977
		// (set) Token: 0x060026FA RID: 9978
		[DispId(550)]
		bool Installed { [DispId(550)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(550)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001356 RID: 4950
		// (get) Token: 0x060026FB RID: 9979
		[DispId(577)]
		string Keywords { [TypeLibFunc(64)] [DispId(577)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001357 RID: 4951
		// (get) Token: 0x060026FC RID: 9980
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001358 RID: 4952
		// (get) Token: 0x060026FD RID: 9981
		[DispId(291)]
		string Path { [DispId(291)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001359 RID: 4953
		// (get) Token: 0x060026FE RID: 9982
		[DispId(953)]
		string Subject { [DispId(953)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700135A RID: 4954
		// (get) Token: 0x060026FF RID: 9983
		[DispId(199)]
		string Title { [TypeLibFunc(64)] [DispId(199)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700135B RID: 4955
		// (get) Token: 0x06002700 RID: 9984
		[DispId(1523)]
		string progID { [DispId(1523)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700135C RID: 4956
		// (get) Token: 0x06002701 RID: 9985
		[DispId(2043)]
		string CLSID { [DispId(2043)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
