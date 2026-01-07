using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002E5 RID: 741
	[InterfaceType(2)]
	[Guid("00024464-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface SmartTagOptions
	{
		// Token: 0x17001F09 RID: 7945
		// (get) Token: 0x06003DB5 RID: 15797
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F0A RID: 7946
		// (get) Token: 0x06003DB6 RID: 15798
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F0B RID: 7947
		// (get) Token: 0x06003DB7 RID: 15799
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001F0C RID: 7948
		// (get) Token: 0x06003DB8 RID: 15800
		// (set) Token: 0x06003DB9 RID: 15801
		[DispId(2218)]
		XlSmartTagDisplayMode DisplaySmartTags { [DispId(2218)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2218)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001F0D RID: 7949
		// (get) Token: 0x06003DBA RID: 15802
		// (set) Token: 0x06003DBB RID: 15803
		[DispId(2219)]
		bool EmbedSmartTags { [DispId(2219)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2219)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
