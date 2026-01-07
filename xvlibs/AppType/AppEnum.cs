using System;

namespace AppType
{
	// Token: 0x0200001C RID: 28
	public class AppEnum
	{
		// Token: 0x0200001D RID: 29
		public enum InsertReturn
		{
			// Token: 0x0400002C RID: 44
			Exists,
			// Token: 0x0400002D RID: 45
			Error,
			// Token: 0x0400002E RID: 46
			Success
		}

		// Token: 0x0200001E RID: 30
		public enum WORKLISTSEARCHTYPE
		{
			// Token: 0x04000030 RID: 48
			ModalityWorklistQuery,
			// Token: 0x04000031 RID: 49
			PatientRootQueryStudy
		}

		// Token: 0x0200001F RID: 31
		public enum HardKeyType
		{
			// Token: 0x04000033 RID: 51
			SOFTKEY,
			// Token: 0x04000034 RID: 52
			USBDONGLE,
			// Token: 0x04000035 RID: 53
			MIXEDMODE,
			// Token: 0x04000036 RID: 54
			SOFTKEY_EXP
		}

		// Token: 0x02000020 RID: 32
		public enum AppName
		{
			// Token: 0x04000038 RID: 56
			XFILM,
			// Token: 0x04000039 RID: 57
			XVIEW,
			// Token: 0x0400003A RID: 58
			RISLINK,
			// Token: 0x0400003B RID: 59
			DICOMVIEWER,
			// Token: 0x0400003C RID: 60
			WORKLIST
		}

		// Token: 0x02000021 RID: 33
		public enum HIDReaderType
		{
			// Token: 0x0400003E RID: 62
			Internal,
			// Token: 0x0400003F RID: 63
			FromFile
		}

		// Token: 0x02000022 RID: 34
		public enum DataBaseType
		{
			// Token: 0x04000041 RID: 65
			SQLSERVER,
			// Token: 0x04000042 RID: 66
			SQLCE,
			// Token: 0x04000043 RID: 67
			OLEDB,
			// Token: 0x04000044 RID: 68
			ORACLE
		}

		// Token: 0x02000023 RID: 35
		public enum Navigation
		{
			// Token: 0x04000046 RID: 70
			None,
			// Token: 0x04000047 RID: 71
			Next,
			// Token: 0x04000048 RID: 72
			Back
		}

		// Token: 0x02000024 RID: 36
		public enum TabMode
		{
			// Token: 0x0400004A RID: 74
			WorkList,
			// Token: 0x0400004B RID: 75
			Acq,
			// Token: 0x0400004C RID: 76
			StudyList,
			// Token: 0x0400004D RID: 77
			System,
			// Token: 0x0400004E RID: 78
			Viewer,
			// Token: 0x0400004F RID: 79
			Print,
			// Token: 0x04000050 RID: 80
			Option,
			// Token: 0x04000051 RID: 81
			List,
			// Token: 0x04000052 RID: 82
			Other,
			// Token: 0x04000053 RID: 83
			Suspending,
			// Token: 0x04000054 RID: 84
			Capture
		}

		// Token: 0x02000025 RID: 37
		public enum DoubleMode
		{
			// Token: 0x04000056 RID: 86
			WorkList,
			// Token: 0x04000057 RID: 87
			StudyList = 2
		}

		// Token: 0x02000026 RID: 38
		public enum AppMode
		{
			// Token: 0x04000059 RID: 89
			Demo,
			// Token: 0x0400005A RID: 90
			License,
			// Token: 0x0400005B RID: 91
			Developer
		}

		// Token: 0x02000027 RID: 39
		public enum ViewState
		{
			// Token: 0x0400005D RID: 93
			Ready,
			// Token: 0x0400005E RID: 94
			Capture,
			// Token: 0x0400005F RID: 95
			Viewer,
			// Token: 0x04000060 RID: 96
			Select
		}

		// Token: 0x02000028 RID: 40
		public enum FPDMode
		{
			// Token: 0x04000062 RID: 98
			SingleMode,
			// Token: 0x04000063 RID: 99
			DualMode,
			// Token: 0x04000064 RID: 100
			Other
		}

		// Token: 0x02000029 RID: 41
		public enum LoginMode
		{
			// Token: 0x04000066 RID: 102
			None = -1,
			// Token: 0x04000067 RID: 103
			Login,
			// Token: 0x04000068 RID: 104
			Logout
		}

		// Token: 0x0200002A RID: 42
		public enum ClickMode
		{
			// Token: 0x0400006A RID: 106
			Click,
			// Token: 0x0400006B RID: 107
			DoubleClick
		}

		// Token: 0x0200002B RID: 43
		public enum ToolMode
		{
			// Token: 0x0400006D RID: 109
			None,
			// Token: 0x0400006E RID: 110
			WindowLevel,
			// Token: 0x0400006F RID: 111
			Zoom,
			// Token: 0x04000070 RID: 112
			Magnify,
			// Token: 0x04000071 RID: 113
			Crop,
			// Token: 0x04000072 RID: 114
			Annotation,
			// Token: 0x04000073 RID: 115
			Select,
			// Token: 0x04000074 RID: 116
			Stack
		}

		// Token: 0x0200002C RID: 44
		public enum AnnType
		{
			// Token: 0x04000076 RID: 118
			None,
			// Token: 0x04000077 RID: 119
			Arrow,
			// Token: 0x04000078 RID: 120
			Square,
			// Token: 0x04000079 RID: 121
			Ellipse,
			// Token: 0x0400007A RID: 122
			Pen,
			// Token: 0x0400007B RID: 123
			Angle,
			// Token: 0x0400007C RID: 124
			Ruler
		}
	}
}
