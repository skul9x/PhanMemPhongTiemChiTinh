using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002DF RID: 735
	[Guid("4A304B59-31FF-42DD-B436-7FC9C5DB7559")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ChartData
	{
		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x06002102 RID: 8450
		[DispId(1610743808)]
		object Workbook { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06002103 RID: 8451
		[DispId(1610743809)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Activate();

		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x06002104 RID: 8452
		[DispId(1610743810)]
		bool IsLinked { [DispId(1610743810)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06002105 RID: 8453
		[DispId(1610743811)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void BreakLink();
	}
}
