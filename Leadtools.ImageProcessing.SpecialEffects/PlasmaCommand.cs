using System;

namespace Leadtools.ImageProcessing.SpecialEffects
{
	// Token: 0x02000248 RID: 584
	public class PlasmaCommand : RasterCommand
	{
		// Token: 0x060005C9 RID: 1481 RVA: 0x0000B1F8 File Offset: 0x0000A5F8
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			_PLASMAINFO plasmainfo = 32;
			*(ref plasmainfo + 4) = this._redFrequency;
			*(ref plasmainfo + 8) = this._greenFrequency;
			*(ref plasmainfo + 12) = this._blueFrequency;
			*(ref plasmainfo + 16) = this._opacity;
			*(ref plasmainfo + 24) = this._size;
			*(ref plasmainfo + 20) = this._shift;
			*(ref plasmainfo + 28) = (int)this._flags;
			int result;
			try
			{
				result = <Module>.L_PlasmaFilterBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), &plasmainfo, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0000B084 File Offset: 0x0000A484
		public PlasmaCommand(int opacity, int size, int shift, int redFrequency, int greenFrequency, int blueFrequency, PlasmaCommandFlags flags)
		{
			this._flags = flags;
			this._redFrequency = redFrequency;
			this._greenFrequency = greenFrequency;
			this._blueFrequency = blueFrequency;
			this._opacity = opacity;
			this._size = size;
			this._shift = shift;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0000B04C File Offset: 0x0000A44C
		public PlasmaCommand()
		{
			this._flags = (PlasmaCommandFlags.Rgb1 | PlasmaCommandFlags.Cross);
			this._opacity = 80;
			this._size = 1000;
			this._shift = 0;
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0000B0CC File Offset: 0x0000A4CC
		public override string ToString()
		{
			return "Plasma Filter";
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x0000B0E0 File Offset: 0x0000A4E0
		// (set) Token: 0x060005CE RID: 1486 RVA: 0x0000B0F4 File Offset: 0x0000A4F4
		public PlasmaCommandFlags Flags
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

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x0000B108 File Offset: 0x0000A508
		// (set) Token: 0x060005D0 RID: 1488 RVA: 0x0000B11C File Offset: 0x0000A51C
		public int RedFrequency
		{
			get
			{
				return this._redFrequency;
			}
			set
			{
				this._redFrequency = value;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0000B130 File Offset: 0x0000A530
		// (set) Token: 0x060005D2 RID: 1490 RVA: 0x0000B144 File Offset: 0x0000A544
		public int GreenFrequency
		{
			get
			{
				return this._greenFrequency;
			}
			set
			{
				this._greenFrequency = value;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0000B158 File Offset: 0x0000A558
		// (set) Token: 0x060005D4 RID: 1492 RVA: 0x0000B16C File Offset: 0x0000A56C
		public int BlueFrequency
		{
			get
			{
				return this._blueFrequency;
			}
			set
			{
				this._blueFrequency = value;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0000B180 File Offset: 0x0000A580
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x0000B194 File Offset: 0x0000A594
		public int Opacity
		{
			get
			{
				return this._opacity;
			}
			set
			{
				this._opacity = value;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0000B1A8 File Offset: 0x0000A5A8
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x0000B1BC File Offset: 0x0000A5BC
		public int Size
		{
			get
			{
				return this._size;
			}
			set
			{
				this._size = value;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x0000B1D0 File Offset: 0x0000A5D0
		// (set) Token: 0x060005DA RID: 1498 RVA: 0x0000B1E4 File Offset: 0x0000A5E4
		public int Shift
		{
			get
			{
				return this._shift;
			}
			set
			{
				this._shift = value;
			}
		}

		// Token: 0x0400066E RID: 1646
		private PlasmaCommandFlags _flags;

		// Token: 0x0400066F RID: 1647
		private int _redFrequency;

		// Token: 0x04000670 RID: 1648
		private int _greenFrequency;

		// Token: 0x04000671 RID: 1649
		private int _blueFrequency;

		// Token: 0x04000672 RID: 1650
		private int _opacity;

		// Token: 0x04000673 RID: 1651
		private int _size;

		// Token: 0x04000674 RID: 1652
		private int _shift;
	}
}
