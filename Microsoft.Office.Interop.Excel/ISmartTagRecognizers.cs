using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001CE RID: 462
	[Guid("00024463-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface ISmartTagRecognizers : IEnumerable
	{
		// Token: 0x17000FDD RID: 4061
		// (get) Token: 0x0600201B RID: 8219
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FDE RID: 4062
		// (get) Token: 0x0600201C RID: 8220
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FDF RID: 4063
		// (get) Token: 0x0600201D RID: 8221
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x0600201E RID: 8222
		[DispId(118)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x0600201F RID: 8223
		[DispId(170)]
		SmartTagRecognizer Item { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000FE2 RID: 4066
		[DispId(0)]
		[IndexerName("_Default")]
		SmartTagRecognizer this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06002021 RID: 8225
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x06002022 RID: 8226
		// (set) Token: 0x06002023 RID: 8227
		[DispId(2217)]
		bool Recognize { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
