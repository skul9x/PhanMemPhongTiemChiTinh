using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x0200022C RID: 556
	public class FunctionalLightCommand : RasterCommand
	{
		// Token: 0x060004A6 RID: 1190 RVA: 0x00008364 File Offset: 0x00007764
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			ref int int32& = (this.Buffer == null) ? 0L : ref this.Buffer[0];
			int result;
			try
			{
				_LIGHTPARAMS lightparams = 52;
				*(ref lightparams + 4) = this.Frequency;
				*(ref lightparams + 8) = this.RedAmplitude;
				*(ref lightparams + 12) = this.GreenAmplitude;
				*(ref lightparams + 16) = this.BlueAmplitude;
				*(ref lightparams + 20) = this.Angle;
				LeadPoint origin = this.Origin;
				*(ref lightparams + 24) = origin.X;
				LeadPoint origin2 = this.Origin;
				*(ref lightparams + 28) = origin2.Y;
				*(ref lightparams + 32) = this.PhaseShift;
				*(ref lightparams + 36) = ref int32&;
				*(ref lightparams + 48) = (int)this.Flags;
				if (this.Buffer != null)
				{
					*(ref lightparams + 44) = this.Buffer.Length;
				}
				else
				{
					*(ref lightparams + 44) = 0;
				}
				result = <Module>.L_FunctionalLightBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), &lightparams, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0000819C File Offset: 0x0000759C
		public FunctionalLightCommand(int frequency, int redAmplitude, int greenAmplitude, int blueAmplitude, int angle, int[] buffer, FunctionalLightCommandFlags flags)
		{
			this._frequency = frequency;
			this._redAmplitude = redAmplitude;
			this._greenAmplitude = greenAmplitude;
			this._blueAmplitude = blueAmplitude;
			this._angle = angle;
			this._buffer = buffer;
			this._flags = flags;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0000814C File Offset: 0x0000754C
		public FunctionalLightCommand(int frequency, int redAmplitude, int greenAmplitude, int blueAmplitude, int angle, LeadPoint origin, int phaseShift, FunctionalLightCommandFlags flags)
		{
			this._frequency = frequency;
			this._redAmplitude = redAmplitude;
			this._greenAmplitude = greenAmplitude;
			this._blueAmplitude = blueAmplitude;
			this._angle = angle;
			this._origin = origin;
			this._phaseShift = phaseShift;
			this._flags = flags;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00008124 File Offset: 0x00007524
		public FunctionalLightCommand(int redAmplitude, LeadPoint origin, FunctionalLightCommandFlags flags)
		{
			this._redAmplitude = redAmplitude;
			this._origin = origin;
			this._flags = flags;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x000080B4 File Offset: 0x000074B4
		public FunctionalLightCommand()
		{
			this._frequency = 2500;
			this._redAmplitude = 75;
			this._greenAmplitude = 75;
			this._blueAmplitude = 75;
			this._angle = 4500;
			LeadPoint empty = LeadPoint.Empty;
			this._origin = empty;
			this._phaseShift = 1000;
			this._buffer = new int[100];
			this._flags = FunctionalLightCommandFlags.None;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x000081E4 File Offset: 0x000075E4
		public override string ToString()
		{
			return "Functional Light";
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x000082AC File Offset: 0x000076AC
		// (set) Token: 0x060004AD RID: 1197 RVA: 0x000081F8 File Offset: 0x000075F8
		public int Frequency
		{
			get
			{
				return this._frequency;
			}
			set
			{
				this._frequency = value;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x000082C0 File Offset: 0x000076C0
		// (set) Token: 0x060004AF RID: 1199 RVA: 0x0000820C File Offset: 0x0000760C
		public int RedAmplitude
		{
			get
			{
				return this._redAmplitude;
			}
			set
			{
				this._redAmplitude = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x000082D4 File Offset: 0x000076D4
		// (set) Token: 0x060004B1 RID: 1201 RVA: 0x00008220 File Offset: 0x00007620
		public int GreenAmplitude
		{
			get
			{
				return this._greenAmplitude;
			}
			set
			{
				this._greenAmplitude = value;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x000082E8 File Offset: 0x000076E8
		// (set) Token: 0x060004B3 RID: 1203 RVA: 0x00008234 File Offset: 0x00007634
		public int BlueAmplitude
		{
			get
			{
				return this._blueAmplitude;
			}
			set
			{
				this._blueAmplitude = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x000082FC File Offset: 0x000076FC
		// (set) Token: 0x060004B5 RID: 1205 RVA: 0x00008248 File Offset: 0x00007648
		public int Angle
		{
			get
			{
				return this._angle;
			}
			set
			{
				this._angle = value;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00008310 File Offset: 0x00007710
		// (set) Token: 0x060004B7 RID: 1207 RVA: 0x0000825C File Offset: 0x0000765C
		public LeadPoint Origin
		{
			get
			{
				return this._origin;
			}
			set
			{
				this._origin = value;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x00008328 File Offset: 0x00007728
		// (set) Token: 0x060004B9 RID: 1209 RVA: 0x00008270 File Offset: 0x00007670
		public int PhaseShift
		{
			get
			{
				return this._phaseShift;
			}
			set
			{
				this._phaseShift = value;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x0000833C File Offset: 0x0000773C
		// (set) Token: 0x060004BB RID: 1211 RVA: 0x00008284 File Offset: 0x00007684
		public int[] Buffer
		{
			get
			{
				return this._buffer;
			}
			set
			{
				this._buffer = value;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x00008350 File Offset: 0x00007750
		// (set) Token: 0x060004BD RID: 1213 RVA: 0x00008298 File Offset: 0x00007698
		public FunctionalLightCommandFlags Flags
		{
			get
			{
				return this._flags;
			}
			set
			{
				this._flags = value;
			}
		}

		// Token: 0x040005BA RID: 1466
		private int _frequency;

		// Token: 0x040005BB RID: 1467
		private int _redAmplitude;

		// Token: 0x040005BC RID: 1468
		private int _greenAmplitude;

		// Token: 0x040005BD RID: 1469
		private int _blueAmplitude;

		// Token: 0x040005BE RID: 1470
		private int _angle;

		// Token: 0x040005BF RID: 1471
		private LeadPoint _origin;

		// Token: 0x040005C0 RID: 1472
		private int _phaseShift;

		// Token: 0x040005C1 RID: 1473
		private int[] _buffer;

		// Token: 0x040005C2 RID: 1474
		private FunctionalLightCommandFlags _flags;
	}
}
