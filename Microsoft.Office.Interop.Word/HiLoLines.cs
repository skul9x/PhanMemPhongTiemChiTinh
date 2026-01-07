using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000305 RID: 773
	[TypeLibType(4288)]
	[Guid("7A1BCE11-5783-4C7D-BD02-F3D84AB40E7F")]
	[ComImport]
	public interface HiLoLines
	{
		// Token: 0x1700136B RID: 4971
		// (get) Token: 0x06002517 RID: 9495
		[DispId(1610743808)]
		object Parent { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700136C RID: 4972
		// (get) Token: 0x06002518 RID: 9496
		[DispId(1610743809)]
		string Name { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x06002519 RID: 9497
		[DispId(1610743810)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Select();

		// Token: 0x1700136D RID: 4973
		// (get) Token: 0x0600251A RID: 9498
		[DispId(1610743811)]
		ChartBorder Border { [DispId(1610743811)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600251B RID: 9499
		[DispId(1610743812)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x1700136E RID: 4974
		// (get) Token: 0x0600251C RID: 9500
		[DispId(1610743813)]
		ChartFormat Format { [DispId(1610743813)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700136F RID: 4975
		// (get) Token: 0x0600251D RID: 9501
		[DispId(148)]
		object Application { [DispId(148)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001370 RID: 4976
		// (get) Token: 0x0600251E RID: 9502
		[DispId(149)]
		int Creator { [DispId(149)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
