using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Office;

namespace Word
{
	// Token: 0x02000174 RID: 372
	[TypeLibType(4288)]
	[Guid("000209C9-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FreeformBuilder
	{
		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06001116 RID: 4374
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06001117 RID: 4375
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06001118 RID: 4376
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06001119 RID: 4377
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddNodes([In] MsoSegmentType SegmentType, [In] MsoEditingType EditingType, [In] float X1, [In] float Y1, [In] float X2 = 0f, [In] float Y2 = 0f, [In] float X3 = 0f, [In] float Y3 = 0f);

		// Token: 0x0600111A RID: 4378
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape ConvertToShape([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);
	}
}
