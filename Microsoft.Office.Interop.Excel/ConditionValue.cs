using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000312 RID: 786
	[Guid("00024492-0000-0000-C000-000000000046")]
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[ComImport]
	public interface ConditionValue
	{
		// Token: 0x17002074 RID: 8308
		// (get) Token: 0x06003FC8 RID: 16328
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17002075 RID: 8309
		// (get) Token: 0x06003FC9 RID: 16329
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002076 RID: 8310
		// (get) Token: 0x06003FCA RID: 16330
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003FCB RID: 16331
		[DispId(1581)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Modify([In] XlConditionValueTypes newtype, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object newvalue);

		// Token: 0x17002077 RID: 8311
		// (get) Token: 0x06003FCC RID: 16332
		[DispId(108)]
		XlConditionValueTypes Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17002078 RID: 8312
		// (get) Token: 0x06003FCD RID: 16333
		[DispId(6)]
		object Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
