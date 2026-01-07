using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002AB RID: 683
	[TypeLibType(4288)]
	[Guid("817F99FA-CCC4-4971-8E9D-1238F735AAFF")]
	[ComImport]
	public interface BuildingBlockType
	{
		// Token: 0x170010C3 RID: 4291
		// (get) Token: 0x060020A2 RID: 8354
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010C4 RID: 4292
		// (get) Token: 0x060020A3 RID: 8355
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010C5 RID: 4293
		// (get) Token: 0x060020A4 RID: 8356
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010C6 RID: 4294
		// (get) Token: 0x060020A5 RID: 8357
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010C7 RID: 4295
		// (get) Token: 0x060020A6 RID: 8358
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010C8 RID: 4296
		// (get) Token: 0x060020A7 RID: 8359
		[DispId(20)]
		Categories Categories { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
