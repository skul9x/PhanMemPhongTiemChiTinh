using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000083 RID: 131
	[Guid("000C0331-0000-0000-C000-000000000046")]
	[TypeLibType(4160)]
	[ComImport]
	public interface FoundFiles : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060004C9 RID: 1225
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060004CA RID: 1226
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002AD RID: 685
		[DispId(0)]
		string this[[In] int Index]
		{
			[DispId(0)]
			[LCIDConversion(1)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060004CC RID: 1228
		[DispId(4)]
		int Count { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060004CD RID: 1229
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
