using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002F7 RID: 759
	[DefaultMember("_Default")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024476-0000-0000-C000-000000000046")]
	[ComImport]
	public interface XmlNamespace
	{
		// Token: 0x17001F8B RID: 8075
		// (get) Token: 0x06003E81 RID: 16001
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F8C RID: 8076
		// (get) Token: 0x06003E82 RID: 16002
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F8D RID: 8077
		// (get) Token: 0x06003E83 RID: 16003
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001F8E RID: 8078
		// (get) Token: 0x06003E84 RID: 16004
		[DispId(0)]
		[IndexerName("_Default")]
		string _Default { [DispId(0)] [TypeLibFunc(1024)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001F8F RID: 8079
		// (get) Token: 0x06003E85 RID: 16005
		[DispId(2325)]
		string Uri { [DispId(2325)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001F90 RID: 8080
		// (get) Token: 0x06003E86 RID: 16006
		[DispId(2326)]
		string Prefix { [DispId(2326)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
