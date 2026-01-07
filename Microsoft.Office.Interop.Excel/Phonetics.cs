using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020002CE RID: 718
	[InterfaceType(2)]
	[TypeLibType(4096)]
	[Guid("00024447-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Phonetics
	{
		// Token: 0x17001E30 RID: 7728
		// (get) Token: 0x06003C81 RID: 15489
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E31 RID: 7729
		// (get) Token: 0x06003C82 RID: 15490
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E32 RID: 7730
		// (get) Token: 0x06003C83 RID: 15491
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001E33 RID: 7731
		// (get) Token: 0x06003C84 RID: 15492
		[DispId(118)]
		int Count { [DispId(118)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E34 RID: 7732
		// (get) Token: 0x06003C85 RID: 15493
		[DispId(608)]
		int Start { [DispId(608)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E35 RID: 7733
		// (get) Token: 0x06003C86 RID: 15494
		[DispId(609)]
		int Length { [DispId(609)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001E36 RID: 7734
		// (get) Token: 0x06003C87 RID: 15495
		// (set) Token: 0x06003C88 RID: 15496
		[DispId(558)]
		bool Visible { [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(558)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E37 RID: 7735
		// (get) Token: 0x06003C89 RID: 15497
		// (set) Token: 0x06003C8A RID: 15498
		[DispId(1674)]
		int CharacterType { [DispId(1674)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1674)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E38 RID: 7736
		// (get) Token: 0x06003C8B RID: 15499
		// (set) Token: 0x06003C8C RID: 15500
		[DispId(453)]
		int Alignment { [DispId(453)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(453)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001E39 RID: 7737
		// (get) Token: 0x06003C8D RID: 15501
		[DispId(146)]
		Font Font { [DispId(146)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001E3A RID: 7738
		// (get) Token: 0x06003C8E RID: 15502
		[DispId(170)]
		object Item { [DispId(170)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x06003C8F RID: 15503
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06003C90 RID: 15504
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Add([In] int Start, [In] int Length, [MarshalAs(UnmanagedType.BStr)] [In] string Text);

		// Token: 0x17001E3B RID: 7739
		// (get) Token: 0x06003C91 RID: 15505
		// (set) Token: 0x06003C92 RID: 15506
		[DispId(138)]
		string Text { [DispId(138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(138)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001E3C RID: 7740
		[DispId(0)]
		[IndexerName("_Default")]
		object this[[In] int Index]
		{
			[DispId(0)]
			[TypeLibFunc(1024)]
			[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.IDispatch)]
			get;
		}

		// Token: 0x06003C94 RID: 15508
		[TypeLibFunc(1024)]
		[DispId(-4)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = System.Runtime.InteropServices.CustomMarshalers.EnumeratorToEnumVariantMarshaler)]
		IEnumerator GetEnumerator();
	}
}
