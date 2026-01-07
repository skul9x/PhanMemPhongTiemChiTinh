using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000076 RID: 118
	[Guid("2DF8D04D-5BFA-101B-BDE5-00AA0044DE52")]
	[TypeLibType(4096)]
	[ComImport]
	public interface DocumentProperties : IEnumerable
	{
		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600048F RID: 1167
		[DispId(1)]
		object Parent { [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700028F RID: 655
		[DispId(0)]
		DocumentProperty this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[LCIDConversion(1)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000491 RID: 1169
		[DispId(4)]
		int Count { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000492 RID: 1170
		[LCIDConversion(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		DocumentProperty Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] bool LinkToContent, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Value, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object LinkSource);

		// Token: 0x06000493 RID: 1171
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000494 RID: 1172
		[DispId(1610743813)]
		object Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000495 RID: 1173
		[DispId(1610743814)]
		int Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
