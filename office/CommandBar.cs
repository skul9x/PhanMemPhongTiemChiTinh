using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200004F RID: 79
	[Guid("000C0304-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface CommandBar : _IMsoOleAccDispObj
	{
		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600004E RID: 78
		[DispId(-5000)]
		object accParent { [TypeLibFunc(1088)] [DispId(-5000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600004F RID: 79
		[DispId(-5001)]
		int accChildCount { [DispId(-5001)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000050 RID: 80
		[DispId(-5002)]
		object accChild { [TypeLibFunc(1088)] [DispId(-5002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000051 RID: 81
		// (set) Token: 0x06000061 RID: 97
		[DispId(-5003)]
		string accName { [DispId(-5003)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1088)] [DispId(-5003)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000052 RID: 82
		// (set) Token: 0x06000062 RID: 98
		[DispId(-5004)]
		string accValue { [DispId(-5004)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [TypeLibFunc(1088)] [DispId(-5004)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] [param: Optional] set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000053 RID: 83
		[DispId(-5005)]
		string accDescription { [TypeLibFunc(1088)] [DispId(-5005)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000054 RID: 84
		[DispId(-5006)]
		object accRole { [DispId(-5006)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000055 RID: 85
		[DispId(-5007)]
		object accState { [DispId(-5007)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000056 RID: 86
		[DispId(-5008)]
		string accHelp { [DispId(-5008)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000057 RID: 87
		[DispId(-5009)]
		int accHelpTopic { [DispId(-5009)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000058 RID: 88
		[DispId(-5010)]
		string accKeyboardShortcut { [TypeLibFunc(1088)] [DispId(-5010)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000059 RID: 89
		[DispId(-5011)]
		object accFocus { [TypeLibFunc(1088)] [DispId(-5011)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600005A RID: 90
		[DispId(-5012)]
		object accSelection { [TypeLibFunc(1088)] [DispId(-5012)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x0600005B RID: 91
		[DispId(-5013)]
		string accDefaultAction { [DispId(-5013)] [TypeLibFunc(1088)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600005C RID: 92
		[DispId(-5014)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accSelect([In] int flagsSelect, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x0600005D RID: 93
		[TypeLibFunc(1088)]
		[DispId(-5015)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accLocation(out int pxLeft, out int pyTop, out int pcxWidth, out int pcyHeight, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x0600005E RID: 94
		[TypeLibFunc(1088)]
		[DispId(-5016)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object accNavigate([In] int navDir, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varStart);

		// Token: 0x0600005F RID: 95
		[DispId(-5017)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Struct)]
		object accHitTest([In] int xLeft, [In] int yTop);

		// Token: 0x06000060 RID: 96
		[DispId(-5018)]
		[TypeLibFunc(1088)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void accDoDefaultAction([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object varChild);

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000063 RID: 99
		[DispId(1610809344)]
		object Application { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000064 RID: 100
		[DispId(1610809345)]
		int Creator { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000065 RID: 101
		[DispId(1610874880)]
		bool BuiltIn { [DispId(1610874880)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000066 RID: 102
		// (set) Token: 0x06000067 RID: 103
		[DispId(1610874881)]
		string Context { [DispId(1610874881)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874881)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000068 RID: 104
		[DispId(1610874883)]
		CommandBarControls Controls { [DispId(1610874883)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x06000069 RID: 105
		[DispId(1610874884)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600006A RID: 106
		// (set) Token: 0x0600006B RID: 107
		[DispId(1610874885)]
		bool Enabled { [DispId(1610874885)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874885)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600006C RID: 108
		[DispId(1610874887)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		CommandBarControl FindControl([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Id, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Tag, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Visible, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Recursive);

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600006D RID: 109
		// (set) Token: 0x0600006E RID: 110
		[DispId(1610874888)]
		int Height { [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874888)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600006F RID: 111
		[DispId(1610874890)]
		int Index { [DispId(1610874890)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000070 RID: 112
		[DispId(1610874891)]
		int InstanceId { [TypeLibFunc(64)] [DispId(1610874891)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000071 RID: 113
		// (set) Token: 0x06000072 RID: 114
		[DispId(1610874892)]
		int Left { [DispId(1610874892)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874892)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000073 RID: 115
		// (set) Token: 0x06000074 RID: 116
		[DispId(1610874894)]
		string Name { [DispId(1610874894)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874894)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000075 RID: 117
		// (set) Token: 0x06000076 RID: 118
		[DispId(1610874896)]
		string NameLocal { [DispId(1610874896)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610874896)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000077 RID: 119
		[DispId(1610874898)]
		object Parent { [DispId(1610874898)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000078 RID: 120
		// (set) Token: 0x06000079 RID: 121
		[DispId(1610874899)]
		MsoBarPosition Position { [DispId(1610874899)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874899)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600007A RID: 122
		// (set) Token: 0x0600007B RID: 123
		[DispId(1610874901)]
		int RowIndex { [DispId(1610874901)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874901)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600007C RID: 124
		// (set) Token: 0x0600007D RID: 125
		[DispId(1610874903)]
		MsoBarProtection Protection { [DispId(1610874903)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874903)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600007E RID: 126
		[DispId(1610874905)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x0600007F RID: 127
		[DispId(1610874906)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void ShowPopup([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object x, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object y);

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000080 RID: 128
		// (set) Token: 0x06000081 RID: 129
		[DispId(1610874907)]
		int Top { [DispId(1610874907)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874907)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000082 RID: 130
		[DispId(1610874909)]
		MsoBarType Type { [DispId(1610874909)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000083 RID: 131
		// (set) Token: 0x06000084 RID: 132
		[DispId(1610874910)]
		bool Visible { [DispId(1610874910)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874910)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000085 RID: 133
		// (set) Token: 0x06000086 RID: 134
		[DispId(1610874912)]
		int Width { [DispId(1610874912)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874912)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000087 RID: 135
		// (set) Token: 0x06000088 RID: 136
		[DispId(1610874914)]
		bool AdaptiveMenu { [DispId(1610874914)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610874914)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000089 RID: 137
		[DispId(1610874916)]
		int Id { [DispId(1610874916)] [TypeLibFunc(64)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
