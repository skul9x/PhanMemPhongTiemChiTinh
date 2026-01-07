using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x02000174 RID: 372
	[TypeLibType(4288)]
	[Guid("000209C9-0000-0000-C000-000000000046")]
	[ComImport]
	public interface FreeformBuilder
	{
		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x06001478 RID: 5240
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x06001479 RID: 5241
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x0600147A RID: 5242
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600147B RID: 5243
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AddNodes([In] MsoSegmentType SegmentType, [In] MsoEditingType EditingType, [In] float X1, [In] float Y1, [In] float X2 = 0f, [In] float Y2 = 0f, [In] float X3 = 0f, [In] float Y3 = 0f);

		// Token: 0x0600147C RID: 5244
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Shape ConvertToShape([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Anchor);
	}
}
