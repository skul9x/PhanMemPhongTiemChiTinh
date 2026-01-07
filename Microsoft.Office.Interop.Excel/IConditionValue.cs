using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001FC RID: 508
	[Guid("00024492-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IConditionValue
	{
		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x06002237 RID: 8759
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001150 RID: 4432
		// (get) Token: 0x06002238 RID: 8760
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x06002239 RID: 8761
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600223A RID: 8762
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Modify([In] XlConditionValueTypes newtype, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object newvalue);

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x0600223B RID: 8763
		[DispId(108)]
		XlConditionValueTypes Type { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x0600223C RID: 8764
		[DispId(6)]
		object Value { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
