using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000085 RID: 133
	[TypeLibType(4160)]
	[Guid("000C0334-0000-0000-C000-000000000046")]
	[ComImport]
	public interface PropertyTests : _IMsoDispObj, IEnumerable
	{
		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060004D5 RID: 1237
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060004D6 RID: 1238
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002B8 RID: 696
		[DispId(0)]
		PropertyTest this[[In] int Index]
		{
			[LCIDConversion(1)]
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060004D8 RID: 1240
		[DispId(4)]
		int Count { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060004D9 RID: 1241
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.BStr)] [In] string Name, [In] MsoCondition Condition, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Value, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object SecondValue, [In] MsoConnector Connector = MsoConnector.msoConnectorAnd);

		// Token: 0x060004DA RID: 1242
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Remove([In] int Index);

		// Token: 0x060004DB RID: 1243
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
