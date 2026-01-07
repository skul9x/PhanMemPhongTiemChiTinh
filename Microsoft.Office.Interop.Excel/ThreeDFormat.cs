using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x0200000B RID: 11
	[Guid("000C0321-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ThreeDFormat : _IMsoDispObj
	{
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000A8 RID: 168
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000A9 RID: 169
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000AA RID: 170
		[DispId(1)]
		object Parent { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x060000AB RID: 171
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationX([In] float Increment);

		// Token: 0x060000AC RID: 172
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationY([In] float Increment);

		// Token: 0x060000AD RID: 173
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ResetRotation();

		// Token: 0x060000AE RID: 174
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetThreeDFormat([In] MsoPresetThreeDFormat PresetThreeDFormat);

		// Token: 0x060000AF RID: 175
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetExtrusionDirection([In] MsoPresetExtrusionDirection PresetExtrusionDirection);

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000B0 RID: 176
		// (set) Token: 0x060000B1 RID: 177
		[DispId(100)]
		float Depth { [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(100)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000B2 RID: 178
		[DispId(101)]
		ColorFormat ExtrusionColor { [DispId(101)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000B3 RID: 179
		// (set) Token: 0x060000B4 RID: 180
		[DispId(102)]
		MsoExtrusionColorType ExtrusionColorType { [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(102)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000B5 RID: 181
		// (set) Token: 0x060000B6 RID: 182
		[DispId(103)]
		MsoTriState Perspective { [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(103)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000B7 RID: 183
		[DispId(104)]
		MsoPresetExtrusionDirection PresetExtrusionDirection { [DispId(104)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000B8 RID: 184
		// (set) Token: 0x060000B9 RID: 185
		[DispId(105)]
		MsoPresetLightingDirection PresetLightingDirection { [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(105)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000BA RID: 186
		// (set) Token: 0x060000BB RID: 187
		[DispId(106)]
		MsoPresetLightingSoftness PresetLightingSoftness { [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(106)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000BC RID: 188
		// (set) Token: 0x060000BD RID: 189
		[DispId(107)]
		MsoPresetMaterial PresetMaterial { [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(107)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000BE RID: 190
		[DispId(108)]
		MsoPresetThreeDFormat PresetThreeDFormat { [DispId(108)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000BF RID: 191
		// (set) Token: 0x060000C0 RID: 192
		[DispId(109)]
		float RotationX { [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(109)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000C1 RID: 193
		// (set) Token: 0x060000C2 RID: 194
		[DispId(110)]
		float RotationY { [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(110)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000C3 RID: 195
		// (set) Token: 0x060000C4 RID: 196
		[DispId(111)]
		MsoTriState Visible { [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(111)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060000C5 RID: 197
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPresetCamera([In] MsoPresetCamera PresetCamera);

		// Token: 0x060000C6 RID: 198
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationZ([In] float Increment);

		// Token: 0x060000C7 RID: 199
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationHorizontal([In] float Increment);

		// Token: 0x060000C8 RID: 200
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void IncrementRotationVertical([In] float Increment);

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060000C9 RID: 201
		// (set) Token: 0x060000CA RID: 202
		[DispId(112)]
		MsoLightRigType PresetLighting { [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(112)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060000CB RID: 203
		// (set) Token: 0x060000CC RID: 204
		[DispId(113)]
		float Z { [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(113)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060000CD RID: 205
		// (set) Token: 0x060000CE RID: 206
		[DispId(114)]
		MsoBevelType BevelTopType { [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(114)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060000CF RID: 207
		// (set) Token: 0x060000D0 RID: 208
		[DispId(115)]
		float BevelTopInset { [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(115)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060000D1 RID: 209
		// (set) Token: 0x060000D2 RID: 210
		[DispId(116)]
		float BevelTopDepth { [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(116)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000D3 RID: 211
		// (set) Token: 0x060000D4 RID: 212
		[DispId(117)]
		MsoBevelType BevelBottomType { [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(117)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000D5 RID: 213
		// (set) Token: 0x060000D6 RID: 214
		[DispId(118)]
		float BevelBottomInset { [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(118)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000D7 RID: 215
		// (set) Token: 0x060000D8 RID: 216
		[DispId(119)]
		float BevelBottomDepth { [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(119)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000D9 RID: 217
		[DispId(120)]
		MsoPresetCamera PresetCamera { [DispId(120)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000DA RID: 218
		// (set) Token: 0x060000DB RID: 219
		[DispId(121)]
		float RotationZ { [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(121)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000DC RID: 220
		// (set) Token: 0x060000DD RID: 221
		[DispId(122)]
		float ContourWidth { [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060000DE RID: 222
		[DispId(123)]
		ColorFormat ContourColor { [DispId(123)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060000DF RID: 223
		// (set) Token: 0x060000E0 RID: 224
		[DispId(124)]
		float FieldOfView { [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(124)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060000E1 RID: 225
		// (set) Token: 0x060000E2 RID: 226
		[DispId(125)]
		MsoTriState ProjectText { [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(125)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060000E3 RID: 227
		// (set) Token: 0x060000E4 RID: 228
		[DispId(126)]
		float LightAngle { [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(126)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
