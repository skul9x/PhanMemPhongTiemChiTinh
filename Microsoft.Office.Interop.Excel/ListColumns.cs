using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002F3 RID: 755
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("00024472-0000-0000-C000-000000000046")]
	[ComImport]
	public interface ListColumns
	{
		// Token: 0x17001F6C RID: 8044
		// (get) Token: 0x06003E59 RID: 15961
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F6D RID: 8045
		// (get) Token: 0x06003E5A RID: 15962
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F6E RID: 8046
		// (get) Token: 0x06003E5B RID: 15963
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003E5C RID: 15964
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		ListColumn Add([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Position);

		// Token: 0x17001F6F RID: 8047
		[DispId(0)]
		[IndexerName("_Default")]
		ListColumn this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06003E5E RID: 15966
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17001F70 RID: 8048
		// (get) Token: 0x06003E5F RID: 15967
		[DispId(170)]
		ListColumn Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F71 RID: 8049
		// (get) Token: 0x06003E60 RID: 15968
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
