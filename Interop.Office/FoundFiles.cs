using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000083 RID: 131
	[TypeLibType(4160)]
	[Guid("000C0331-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FoundFiles : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000292 RID: 658
		// (get) Token: 0x0600049E RID: 1182
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x0600049F RID: 1183
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000294 RID: 660
		[DispId(0)]
		string this[[In] int Index]
		{
			[DispId(0)]
			[LCIDConversion(1)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x060004A1 RID: 1185
		[DispId(4)]
		int Count { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060004A2 RID: 1186
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
