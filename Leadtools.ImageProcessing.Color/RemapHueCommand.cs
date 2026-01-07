using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000255 RID: 597
	public class RemapHueCommand : RasterCommand
	{
		// Token: 0x0600051A RID: 1306 RVA: 0x00009DFC File Offset: 0x000091FC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				ref int int32& = (this.Mask == null) ? 0L : ref this.Mask[0];
				int num;
				try
				{
					ref int int32&2 = (this.HueTable == null) ? 0L : ref this.HueTable[0];
					try
					{
						ref int int32&3 = (this.SaturationTable == null) ? 0L : ref this.SaturationTable[0];
						try
						{
							ref int int32&4 = (this.ValueTable == null) ? 0L : ref this.ValueTable[0];
							try
							{
								num = <Module>.L_RemapBitmapHue((_BITMAPHANDLE*)bitmap.ToPointer(), ref int32&, ref int32&2, ref int32&3, ref int32&4, (uint)this.LookUpTableLength, 0U);
							}
							catch
							{
								throw;
							}
						}
						catch
						{
							throw;
						}
					}
					catch
					{
						throw;
					}
				}
				catch
				{
					throw;
				}
				result = num;
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x00009CC4 File Offset: 0x000090C4
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x00009CB0 File Offset: 0x000090B0
		public int[] Mask
		{
			get
			{
				return this._mask;
			}
			set
			{
				this._mask = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x00009CEC File Offset: 0x000090EC
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x00009CD8 File Offset: 0x000090D8
		public int[] HueTable
		{
			get
			{
				return this._hueTable;
			}
			set
			{
				this._hueTable = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x00009D14 File Offset: 0x00009114
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x00009D00 File Offset: 0x00009100
		public int[] SaturationTable
		{
			get
			{
				return this._saturationTable;
			}
			set
			{
				this._saturationTable = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x00009D3C File Offset: 0x0000913C
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x00009D28 File Offset: 0x00009128
		public int[] ValueTable
		{
			get
			{
				return this._valueTable;
			}
			set
			{
				this._valueTable = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x00009D64 File Offset: 0x00009164
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x00009D50 File Offset: 0x00009150
		public int LookUpTableLength
		{
			get
			{
				return this._lookUpTableLength;
			}
			set
			{
				this._lookUpTableLength = value;
			}
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00009DB0 File Offset: 0x000091B0
		public RemapHueCommand(int[] mask, int[] hueTable, int[] saturationTable, int[] valueTable, int lookUpTableLength)
		{
			this._mask = mask;
			this._hueTable = hueTable;
			this._saturationTable = saturationTable;
			this._valueTable = valueTable;
			this._lookUpTableLength = lookUpTableLength;
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00009D78 File Offset: 0x00009178
		public RemapHueCommand()
		{
			this._mask = null;
			this._hueTable = null;
			this._saturationTable = null;
			this._valueTable = null;
			this._lookUpTableLength = 0;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00009DE8 File Offset: 0x000091E8
		public override string ToString()
		{
			return "Remap Hue";
		}

		// Token: 0x040005D9 RID: 1497
		private int[] _mask;

		// Token: 0x040005DA RID: 1498
		private int[] _hueTable;

		// Token: 0x040005DB RID: 1499
		private int[] _saturationTable;

		// Token: 0x040005DC RID: 1500
		private int[] _valueTable;

		// Token: 0x040005DD RID: 1501
		private int _lookUpTableLength;
	}
}
