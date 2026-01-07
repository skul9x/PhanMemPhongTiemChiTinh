using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002EF RID: 751
	[TypeLibType(4288)]
	[Guid("B6511068-70BF-4751-A741-55C1D41AD96F")]
	[ComImport]
	public interface LegendEntries : IEnumerable
	{
		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x06002247 RID: 8775
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x06002248 RID: 8776
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170011C8 RID: 4552
		[DispId(0)]
		LegendEntry this[[MarshalAs(UnmanagedType.Struct)] [In] object Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.Interface)]
			get;
		}

		// Token: 0x0600224A RID: 8778
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();

		// Token: 0x170011C9 RID: 4553
		// (get) Token: 0x0600224B RID: 8779
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x0600224C RID: 8780
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600224D RID: 8781
		[TypeLibFunc(1024)]
		[DispId(1610743814)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		LegendEntry _Default([MarshalAs(UnmanagedType.Struct)] [In] object Index);
	}
}
