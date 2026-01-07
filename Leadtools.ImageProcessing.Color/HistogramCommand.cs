using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000246 RID: 582
	public class HistogramCommand : RasterCommand
	{
		// Token: 0x060004BB RID: 1211 RVA: 0x00008CFC File Offset: 0x000080FC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				_BITMAPHANDLE* ptr = (_BITMAPHANDLE*)bitmap.ToPointer();
				int num;
				if ((this.Channel & HistogramCommandFlags.Force256) != HistogramCommandFlags.LowHighBits)
				{
					this.Channel ^= HistogramCommandFlags.Force256;
					num = 256;
				}
				else
				{
					int num2 = *(int*)(ptr + 28L / (long)sizeof(_BITMAPHANDLE));
					if (num2 >= 48)
					{
						num = 65536;
					}
					else if (num2 != 12 && (num2 != 16 || *(int*)(ptr + 68L / (long)sizeof(_BITMAPHANDLE)) != 2))
					{
						num = 256;
					}
					else
					{
						int num3 = *(int*)(ptr + 136L / (long)sizeof(_BITMAPHANDLE)) - *(int*)(ptr + 132L / (long)sizeof(_BITMAPHANDLE));
						if (num3 > 0 && (this.Channel & HistogramCommandFlags.AllBits) == HistogramCommandFlags.LowHighBits)
						{
							num = 1 << num3 + 1;
						}
						else
						{
							num = 1 << num2;
						}
					}
				}
				this._histogram = new long[num];
				ref long int64& = (this.Histogram == null) ? 0L : ref this.Histogram[0];
				int num5;
				try
				{
					int num4;
					if (this.Histogram != null)
					{
						num4 = this.Histogram.Length;
					}
					else
					{
						num4 = 0;
					}
					num5 = <Module>.L_GetBitmapHistogram((_BITMAPHANDLE*)bitmap.ToPointer(), ref int64&, (ulong)((long)num4), (uint)this.Channel);
				}
				catch
				{
					throw;
				}
				result = num5;
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x00008CD4 File Offset: 0x000080D4
		// (set) Token: 0x060004BD RID: 1213 RVA: 0x00008CAC File Offset: 0x000080AC
		public HistogramCommandFlags Channel
		{
			get
			{
				return this._channel;
			}
			set
			{
				this._channel = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x00008CC0 File Offset: 0x000080C0
		public long[] Histogram
		{
			get
			{
				return this._histogram;
			}
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00008C88 File Offset: 0x00008088
		public HistogramCommand(HistogramCommandFlags channel)
		{
			this._histogram = null;
			this._channel = channel;
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00008C64 File Offset: 0x00008064
		public HistogramCommand()
		{
			this._histogram = null;
			this._channel = HistogramCommandFlags.LowHighBits;
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00008CE8 File Offset: 0x000080E8
		public override string ToString()
		{
			return "Histogram";
		}

		// Token: 0x040005A6 RID: 1446
		private long[] _histogram;

		// Token: 0x040005A7 RID: 1447
		private HistogramCommandFlags _channel;
	}
}
