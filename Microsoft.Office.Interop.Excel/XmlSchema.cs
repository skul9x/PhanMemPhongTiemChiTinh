using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002FA RID: 762
	[InterfaceType(2)]
	[Guid("00024479-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface XmlSchema
	{
		// Token: 0x17001F9D RID: 8093
		// (get) Token: 0x06003E98 RID: 16024
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F9E RID: 8094
		// (get) Token: 0x06003E99 RID: 16025
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F9F RID: 8095
		// (get) Token: 0x06003E9A RID: 16026
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001FA0 RID: 8096
		// (get) Token: 0x06003E9B RID: 16027
		[DispId(2332)]
		XmlNamespace Namespace { [DispId(2332)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001FA1 RID: 8097
		// (get) Token: 0x06003E9C RID: 16028
		[DispId(2333)]
		string XML { [DispId(2333)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001FA2 RID: 8098
		// (get) Token: 0x06003E9D RID: 16029
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }
	}
}
