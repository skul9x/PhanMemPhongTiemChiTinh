using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002AA RID: 682
	[Guid("B5828B50-0E3D-448A-962D-A40702A5868D")]
	[TypeLibType(4288)]
	[DefaultMember("Item")]
	[ComImport]
	public interface BuildingBlockTypes
	{
		// Token: 0x170010BF RID: 4287
		// (get) Token: 0x0600209D RID: 8349
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010C0 RID: 4288
		// (get) Token: 0x0600209E RID: 8350
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010C1 RID: 4289
		// (get) Token: 0x0600209F RID: 8351
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170010C2 RID: 4290
		// (get) Token: 0x060020A0 RID: 8352
		[DispId(1)]
		int Count { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x060020A1 RID: 8353
		[DispId(0)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		BuildingBlockType Item([In] WdBuildingBlockTypes Index);
	}
}
