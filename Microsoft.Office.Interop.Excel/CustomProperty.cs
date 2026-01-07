using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002D4 RID: 724
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[DefaultMember("_Default")]
	[Guid("00024453-0000-0000-C000-000000000046")]
	[ComImport]
	public interface CustomProperty
	{
		// Token: 0x17001E7E RID: 7806
		// (get) Token: 0x06003CF9 RID: 15609
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E7F RID: 7807
		// (get) Token: 0x06003CFA RID: 15610
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E80 RID: 7808
		// (get) Token: 0x06003CFB RID: 15611
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E81 RID: 7809
		// (get) Token: 0x06003CFC RID: 15612
		// (set) Token: 0x06003CFD RID: 15613
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001E82 RID: 7810
		// (get) Token: 0x06003CFE RID: 15614
		// (set) Token: 0x06003CFF RID: 15615
		[DispId(6)]
		object Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x17001E83 RID: 7811
		// (get) Token: 0x06003D00 RID: 15616
		[DispId(0)]
		[IndexerName("_Default")]
		object _Default { [TypeLibFunc(1024)] [DispId(0)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x06003D01 RID: 15617
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();
	}
}
