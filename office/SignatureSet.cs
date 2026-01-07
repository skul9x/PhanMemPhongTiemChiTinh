using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000AF RID: 175
	[Guid("000C0410-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface SignatureSet : _IMsoDispObj, IEnumerable
	{
		// Token: 0x17000386 RID: 902
		// (get) Token: 0x0600065E RID: 1630
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x0600065F RID: 1631
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000660 RID: 1632
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000661 RID: 1633
		[DispId(1610809345)]
		int Count { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000389 RID: 905
		[DispId(0)]
		Signature this[[In] int iSig]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x06000663 RID: 1635
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Signature Add();

		// Token: 0x06000664 RID: 1636
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Commit();

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000665 RID: 1637
		[DispId(1610809349)]
		object Parent { [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
	}
}
