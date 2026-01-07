using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200014A RID: 330
	[Guid("00020897-0001-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[ComImport]
	public interface IScenario
	{
		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x0600112A RID: 4394
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x0600112B RID: 4395
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x0600112C RID: 4396
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600112D RID: 4397
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object ChangeScenario([MarshalAs(UnmanagedType.Struct)] [In] object ChangingCells, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Values);

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x0600112E RID: 4398
		[DispId(911)]
		Range ChangingCells { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x0600112F RID: 4399
		// (set) Token: 0x06001130 RID: 4400
		[DispId(910)]
		string Comment { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001131 RID: 4401
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Delete();

		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x06001132 RID: 4402
		// (set) Token: 0x06001133 RID: 4403
		[DispId(268)]
		bool Hidden { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x06001134 RID: 4404
		[DispId(486)]
		int Index { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170007F2 RID: 2034
		// (get) Token: 0x06001135 RID: 4405
		// (set) Token: 0x06001136 RID: 4406
		[DispId(269)]
		bool Locked { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06001137 RID: 4407
		// (set) Token: 0x06001138 RID: 4408
		[DispId(110)]
		string Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06001139 RID: 4409
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object Show();

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x0600113A RID: 4410
		[DispId(164)]
		object Values { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }
	}
}
