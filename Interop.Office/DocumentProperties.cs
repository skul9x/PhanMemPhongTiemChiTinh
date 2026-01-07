using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000076 RID: 118
	[TypeLibType(4096)]
	[Guid("2DF8D04D-5BFA-101B-BDE5-00AA0044DE52")]
	[ComImport]
	public interface DocumentProperties : IEnumerable
	{
		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000464 RID: 1124
		[DispId(1)]
		object Parent { [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000276 RID: 630
		[DispId(0)]
		DocumentProperty this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[LCIDConversion(1)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000466 RID: 1126
		[DispId(4)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000467 RID: 1127
		[LCIDConversion(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DocumentProperty Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] bool LinkToContent, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Value, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LinkSource);

		// Token: 0x06000468 RID: 1128
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000469 RID: 1129
		[DispId(1610743813)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600046A RID: 1130
		[DispId(1610743814)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
