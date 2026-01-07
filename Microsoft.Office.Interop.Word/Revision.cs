using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000137 RID: 311
	[Guid("00020981-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface Revision
	{
		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06000E08 RID: 3592
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06000E09 RID: 3593
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06000E0A RID: 3594
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06000E0B RID: 3595
		[DispId(1)]
		string Author { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x06000E0C RID: 3596
		[DispId(2)]
		DateTime Date { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06000E0D RID: 3597
		[DispId(3)]
		Range Range { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06000E0E RID: 3598
		[DispId(4)]
		WdRevisionType Type { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06000E0F RID: 3599
		[DispId(5)]
		int Index { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000E10 RID: 3600
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Accept();

		// Token: 0x06000E11 RID: 3601
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reject();

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06000E12 RID: 3602
		[DispId(8)]
		Style Style { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06000E13 RID: 3603
		[DispId(9)]
		string FormatDescription { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06000E14 RID: 3604
		[DispId(10)]
		Range MovedRange { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06000E15 RID: 3605
		[DispId(11)]
		Cells Cells { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }
	}
}
