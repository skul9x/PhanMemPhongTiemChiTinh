using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000333 RID: 819
	[TypeLibType(4112)]
	[Guid("0002442E-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IDummy
	{
		// Token: 0x0600413B RID: 16699
		[TypeLibFunc(1024)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void _ActiveSheetOrChart();

		// Token: 0x0600413C RID: 16700
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RGB();

		// Token: 0x0600413D RID: 16701
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ChDir();

		// Token: 0x0600413E RID: 16702
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DoScript();

		// Token: 0x0600413F RID: 16703
		[MethodImpl(MethodImplOptions.InternalCall)]
		void DirectObject();

		// Token: 0x06004140 RID: 16704
		[MethodImpl(MethodImplOptions.InternalCall)]
		void RefreshDocument();

		// Token: 0x06004141 RID: 16705
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Signature AddSignatureLine([MarshalAs(UnmanagedType.Struct)] [In] object SigProv);

		// Token: 0x06004142 RID: 16706
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		Signature AddNonVisibleSignature([MarshalAs(UnmanagedType.Struct)] [In] object SigProv);

		// Token: 0x17002169 RID: 8553
		// (get) Token: 0x06004143 RID: 16707
		// (set) Token: 0x06004144 RID: 16708
		[DispId(2635)]
		bool ShowSignaturesPane { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06004145 RID: 16709
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ThemeFontScheme();

		// Token: 0x06004146 RID: 16710
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ThemeColorScheme();

		// Token: 0x06004147 RID: 16711
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ThemeEffectScheme();

		// Token: 0x06004148 RID: 16712
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Load();
	}
}
