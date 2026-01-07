using System;
using System.Runtime.InteropServices;

namespace FPDType
{
	// Token: 0x0200002E RID: 46
	public class ToshibaFPD
	{
		// Token: 0x04000096 RID: 150
		public const int TE_OK = 0;

		// Token: 0x04000097 RID: 151
		public const int TE_COMMUERR = 1;

		// Token: 0x04000098 RID: 152
		public const int TE_PERFORMERR = 2;

		// Token: 0x04000099 RID: 153
		public const int TE_MAPERR = 3;

		// Token: 0x0400009A RID: 154
		public const int TE_STATUSERR = 4;

		// Token: 0x0400009B RID: 155
		public const int TE_PARAMERR = 5;

		// Token: 0x0400009C RID: 156
		public const int TE_NOTINIT = 6;

		// Token: 0x0400009D RID: 157
		public const int TE_NOTSUPPORT = 7;

		// Token: 0x0400009E RID: 158
		public const int TE_PROCESS_NONE = 0;

		// Token: 0x0400009F RID: 159
		public const int TE_PROCESS_OFFSET = 1;

		// Token: 0x040000A0 RID: 160
		public const int TE_PROCESS_GAIN = 2;

		// Token: 0x040000A1 RID: 161
		public const int TE_PROCESS_DEFECTIVE = 4;

		// Token: 0x040000A2 RID: 162
		public const int TE_IMG_RAW = 1;

		// Token: 0x040000A3 RID: 163
		public const int TE_IMG_OFFSET = 2;

		// Token: 0x040000A4 RID: 164
		public const int TE_IMG_AFTEROFFSET = 4;

		// Token: 0x040000A5 RID: 165
		public const int TE_IMG_AFTERGAIN = 8;

		// Token: 0x040000A6 RID: 166
		public const int TE_IMG_CLEAN = 16;

		// Token: 0x040000A7 RID: 167
		public const int TE_RadiographyStatus = 1;

		// Token: 0x040000A8 RID: 168
		public const int TE_FPDReady = 2;

		// Token: 0x040000A9 RID: 169
		public const int TE_FlashMemoryStatus = 4;

		// Token: 0x040000AA RID: 170
		public const int TE_TemperatureSensor1 = 1;

		// Token: 0x040000AB RID: 171
		public const int TE_TemperatureSensor2 = 2;

		// Token: 0x040000AC RID: 172
		public const int TE_TFTONVoltageMonitor = 1;

		// Token: 0x040000AD RID: 173
		public const int TE_TFTOFFVoltageMonitor = 2;

		// Token: 0x040000AE RID: 174
		public const int TE_Correction1VoltageMonitor = 4;

		// Token: 0x040000AF RID: 175
		public const int TE_Correction2VoltageMonitor = 8;

		// Token: 0x040000B0 RID: 176
		public const int TE_PDVoltageMonitor = 16;

		// Token: 0x040000B1 RID: 177
		public const int TE_SeqStartEvent = 1;

		// Token: 0x040000B2 RID: 178
		public const int TE_XWindowOnEvent = 2;

		// Token: 0x040000B3 RID: 179
		public const int TE_XWindowOffEvent = 3;

		// Token: 0x040000B4 RID: 180
		public const int TE_ImgTransStartEvent = 4;

		// Token: 0x040000B5 RID: 181
		public const int TE_ImgTransEndEvent = 5;

		// Token: 0x040000B6 RID: 182
		public const int TE_ImgDataReadyEvent = 6;

		// Token: 0x040000B7 RID: 183
		public const int TE_FPDPrePareEvent = 7;

		// Token: 0x040000B8 RID: 184
		public const int TE_FPDReadyEvent = 8;

		// Token: 0x040000B9 RID: 185
		public const int TE_FPDAbortEvent = 9;

		// Token: 0x040000BA RID: 186
		public const int TE_FPDSleepEvent = 10;

		// Token: 0x040000BB RID: 187
		public const int TE_FPDWakingEvent = 11;

		// Token: 0x040000BC RID: 188
		public const int TE_FPDErrorEvent = 12;

		// Token: 0x040000BD RID: 189
		public const int TE_FPDWarningEvent = 13;

		// Token: 0x040000BE RID: 190
		public const int TE_ImgAcqTimeoutEvent = 14;

		// Token: 0x040000BF RID: 191
		public const int TE_FPDCalProgressEvent = 32;

		// Token: 0x040000C0 RID: 192
		public const int TE_FPDHWStatusEvent = 48;

		// Token: 0x040000C1 RID: 193
		public const int TE_FPDWarningFlatImageCheckFailed = 6;

		// Token: 0x040000C2 RID: 194
		public const int TE_FPDWarningDarkImageCheckFailed = 7;

		// Token: 0x040000C3 RID: 195
		public const int TE_FPDErrorNotConnected = 230;

		// Token: 0x040000C4 RID: 196
		public const int TE_PANEL_STATE_INITIAL = 1;

		// Token: 0x040000C5 RID: 197
		public const int TE_PANEL_STATE_STANDBY = 2;

		// Token: 0x040000C6 RID: 198
		public const int TE_PANEL_STATE_CALIBRATION = 3;

		// Token: 0x040000C7 RID: 199
		public const int TE_PANEL_STATE_WORK = 4;

		// Token: 0x040000C8 RID: 200
		public const int TE_PANEL_STATE_INACTIVE = 5;

		// Token: 0x040000C9 RID: 201
		public const int TE_PANEL_STATE_OFFSET = 6;

		// Token: 0x040000CA RID: 202
		public const int TE_SINGLE_MODE = 0;

		// Token: 0x040000CB RID: 203
		public const int TE_DUAL_ENERGY_MODE = 1;

		// Token: 0x040000CC RID: 204
		public const int TE_OFFSET_MODE = 2;

		// Token: 0x040000CD RID: 205
		public const int TE_MAXCHAR_LENGTH = 256;

		// Token: 0x0200002F RID: 47
		[Serializable]
		public struct tagFPDInfo
		{
			// Token: 0x040000CE RID: 206
			public int nColumn;

			// Token: 0x040000CF RID: 207
			public int nRow;

			// Token: 0x040000D0 RID: 208
			public int nBits;

			// Token: 0x040000D1 RID: 209
			public float fFPDTemperature;

			// Token: 0x040000D2 RID: 210
			public float fFPDElementPhysicalSize;

			// Token: 0x040000D3 RID: 211
			public float fFPDElementSpacing;

			// Token: 0x040000D4 RID: 212
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
			public string charFPDType;

			// Token: 0x040000D5 RID: 213
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
			public string charFPDID;

			// Token: 0x040000D6 RID: 214
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
			public string charFPDBinning;

			// Token: 0x040000D7 RID: 215
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
			public string charFPDCalDateTime;
		}

		// Token: 0x02000030 RID: 48
		public struct tagImgInfo
		{
			// Token: 0x040000D8 RID: 216
			public int nWidth;

			// Token: 0x040000D9 RID: 217
			public int nHeight;

			// Token: 0x040000DA RID: 218
			public int nBits;

			// Token: 0x040000DB RID: 219
			public IntPtr pwData;
		}

		// Token: 0x02000031 RID: 49
		[Serializable]
		public struct tagErrInfo
		{
			// Token: 0x040000DC RID: 220
			public int nCode;

			// Token: 0x040000DD RID: 221
			[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
			public string charMeaning;
		}

		// Token: 0x02000032 RID: 50
		[Serializable]
		public struct tagCalProgressInfo
		{
			// Token: 0x040000DE RID: 222
			public float fPercentage;
		}

		// Token: 0x02000033 RID: 51
		[Serializable]
		public struct tagFPIHWStatusInfo
		{
			// Token: 0x040000DF RID: 223
			public int nFPDstatus;

			// Token: 0x040000E0 RID: 224
			public int nFPDtemperature;

			// Token: 0x040000E1 RID: 225
			public int nFPDvoltage;
		}
	}
}
