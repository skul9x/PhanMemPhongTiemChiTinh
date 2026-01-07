using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000304 RID: 772
	[TypeLibType(4288)]
	[Guid("9F1DF642-3CCE-4D83-A770-D2634A05D278")]
	[ComImport]
	public interface DropLines
	{
		// Token: 0x17001365 RID: 4965
		// (get) Token: 0x0600250F RID: 9487
		[DispId(1610743808)]
		string Name { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002510 RID: 9488
		[DispId(1610743809)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x17001366 RID: 4966
		// (get) Token: 0x06002511 RID: 9489
		[DispId(1610743810)]
		object Parent { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001367 RID: 4967
		// (get) Token: 0x06002512 RID: 9490
		[DispId(1610743811)]
		ChartBorder Border { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06002513 RID: 9491
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001368 RID: 4968
		// (get) Token: 0x06002514 RID: 9492
		[DispId(1610743813)]
		ChartFormat Format { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001369 RID: 4969
		// (get) Token: 0x06002515 RID: 9493
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700136A RID: 4970
		// (get) Token: 0x06002516 RID: 9494
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
