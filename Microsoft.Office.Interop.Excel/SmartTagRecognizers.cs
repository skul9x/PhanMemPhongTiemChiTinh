using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002E4 RID: 740
	[InterfaceType(2)]
	[Guid("00024463-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[ComImport]
	public interface SmartTagRecognizers
	{
		// Token: 0x17001F02 RID: 7938
		// (get) Token: 0x06003DAC RID: 15788
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F03 RID: 7939
		// (get) Token: 0x06003DAD RID: 15789
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F04 RID: 7940
		// (get) Token: 0x06003DAE RID: 15790
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001F05 RID: 7941
		// (get) Token: 0x06003DAF RID: 15791
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001F06 RID: 7942
		// (get) Token: 0x06003DB0 RID: 15792
		[DispId(170)]
		SmartTagRecognizer Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001F07 RID: 7943
		[DispId(0)]
		[IndexerName("_Default")]
		SmartTagRecognizer this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06003DB2 RID: 15794
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17001F08 RID: 7944
		// (get) Token: 0x06003DB3 RID: 15795
		// (set) Token: 0x06003DB4 RID: 15796
		[DispId(2217)]
		bool Recognize { [DispId(2217)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(2217)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
