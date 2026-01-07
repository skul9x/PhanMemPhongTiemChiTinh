using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200024D RID: 589
	public class LightControlCommand : RasterCommand
	{
		// Token: 0x060004DF RID: 1247 RVA: 0x000093D4 File Offset: 0x000087D4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				ref int int32& = (this.LowerAverage == null) ? 0L : ref this.LowerAverage[0];
				int num;
				try
				{
					ref int int32&2 = (this.Average == null) ? 0L : ref this.Average[0];
					try
					{
						ref int int32&3 = (this.UpperAverage == null) ? 0L : ref this.UpperAverage[0];
						try
						{
							num = <Module>.L_LightControlBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), ref int32&, ref int32&2, ref int32&3, (uint)this.Type);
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

		// Token: 0x060004E0 RID: 1248 RVA: 0x000092F0 File Offset: 0x000086F0
		public LightControlCommand(int[] lowerAverage, int[] average, int[] upperAverage, LightControlCommandType type)
		{
			this._lowerAverage = lowerAverage;
			this._average = average;
			this._upperAverage = upperAverage;
			this._type = type;
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x000092C0 File Offset: 0x000086C0
		public LightControlCommand()
		{
			this._lowerAverage = null;
			this._average = null;
			this._upperAverage = null;
			this._type = LightControlCommandType.Rgb;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060004E2 RID: 1250 RVA: 0x00009334 File Offset: 0x00008734
		// (set) Token: 0x060004E3 RID: 1251 RVA: 0x00009320 File Offset: 0x00008720
		public int[] LowerAverage
		{
			get
			{
				return this._lowerAverage;
			}
			set
			{
				this._lowerAverage = value;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060004E4 RID: 1252 RVA: 0x0000935C File Offset: 0x0000875C
		// (set) Token: 0x060004E5 RID: 1253 RVA: 0x00009348 File Offset: 0x00008748
		public int[] UpperAverage
		{
			get
			{
				return this._upperAverage;
			}
			set
			{
				this._upperAverage = value;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060004E6 RID: 1254 RVA: 0x00009384 File Offset: 0x00008784
		// (set) Token: 0x060004E7 RID: 1255 RVA: 0x00009370 File Offset: 0x00008770
		public int[] Average
		{
			get
			{
				return this._average;
			}
			set
			{
				this._average = value;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x000093AC File Offset: 0x000087AC
		// (set) Token: 0x060004E9 RID: 1257 RVA: 0x00009398 File Offset: 0x00008798
		public LightControlCommandType Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x000093C0 File Offset: 0x000087C0
		public override string ToString()
		{
			return "Light Control";
		}

		// Token: 0x040005BC RID: 1468
		private int[] _lowerAverage;

		// Token: 0x040005BD RID: 1469
		private int[] _average;

		// Token: 0x040005BE RID: 1470
		private int[] _upperAverage;

		// Token: 0x040005BF RID: 1471
		private LightControlCommandType _type;
	}
}
