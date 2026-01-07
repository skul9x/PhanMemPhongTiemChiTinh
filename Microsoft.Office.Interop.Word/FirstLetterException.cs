using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020000F2 RID: 242
	[TypeLibType(4288)]
	[Guid("00020945-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FirstLetterException
	{
		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x060008C0 RID: 2240
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x060008C1 RID: 2241
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x060008C2 RID: 2242
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x060008C3 RID: 2243
		[DispId(1)]
		int Index { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x060008C4 RID: 2244
		[DispId(2)]
		string Name { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x060008C5 RID: 2245
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();
	}
}
