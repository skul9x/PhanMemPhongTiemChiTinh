using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x0200007B RID: 123
	[TypeLibType(4288)]
	[Guid("000C0338-0000-0000-C000-000000000046")]
	[ComImport]
	public interface IFoundFiles : IEnumerable
	{
		// Token: 0x1700027A RID: 634
		[DispId(0)]
		string this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x0600046C RID: 1132
		[DispId(1610743809)]
		int Count { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600046D RID: 1133
		[TypeLibFunc(1025)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
