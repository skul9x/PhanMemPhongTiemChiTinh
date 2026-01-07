using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000A1 RID: 161
	[TypeLibType(4288)]
	[Guid("000C0914-0000-0000-C000-000000000046")]
	[ComImport]
	public interface WebPageFonts : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000353 RID: 851
		// (get) Token: 0x0600060E RID: 1550
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x0600060F RID: 1551
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000610 RID: 1552
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000356 RID: 854
		[DispId(0)]
		WebPageFont this[[In] MsoCharacterSet Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000612 RID: 1554
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
