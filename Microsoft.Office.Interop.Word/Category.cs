using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002AD RID: 685
	[Guid("ECFBDB5E-ACD2-4530-AD79-4560B7FF055C")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Category
	{
		// Token: 0x170010CD RID: 4301
		// (get) Token: 0x060020AD RID: 8365
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010CE RID: 4302
		// (get) Token: 0x060020AE RID: 8366
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x060020AF RID: 8367
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010D0 RID: 4304
		// (get) Token: 0x060020B0 RID: 8368
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010D1 RID: 4305
		// (get) Token: 0x060020B1 RID: 8369
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010D2 RID: 4306
		// (get) Token: 0x060020B2 RID: 8370
		[DispId(3)]
		BuildingBlocks BuildingBlocks { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010D3 RID: 4307
		// (get) Token: 0x060020B3 RID: 8371
		[DispId(4)]
		BuildingBlockType Type { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
