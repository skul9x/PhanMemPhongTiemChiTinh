using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000085 RID: 133
	[TypeLibType(4160)]
	[Guid("000C0334-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PropertyTests : _IMsoDispObj, IEnumerable
	{
		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060004AA RID: 1194
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060004AB RID: 1195
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700029F RID: 671
		[DispId(0)]
		PropertyTest this[[In] int Index]
		{
			[DispId(0)]
			[LCIDConversion(1)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x060004AD RID: 1197
		[DispId(4)]
		int Count { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060004AE RID: 1198
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] MsoCondition Condition, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Value, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SecondValue, [In] MsoConnector Connector = MsoConnector.msoConnectorAnd);

		// Token: 0x060004AF RID: 1199
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([In] int Index);

		// Token: 0x060004B0 RID: 1200
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
