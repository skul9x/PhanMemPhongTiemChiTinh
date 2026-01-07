using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x0200016A RID: 362
	[TypeLibType(4288)]
	[Guid("000209BB-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[ComImport]
	public interface ProofreadingErrors : IEnumerable
	{
		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06001091 RID: 4241
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06001092 RID: 4242
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06001093 RID: 4243
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001094 RID: 4244
		[DispId(-4)]
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06001095 RID: 4245
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06001096 RID: 4246
		[DispId(2)]
		WdProofreadingErrorType Type { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06001097 RID: 4247
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Range Item([In] int Index);
	}
}
