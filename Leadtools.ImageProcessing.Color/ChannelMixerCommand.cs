using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000227 RID: 551
	public class ChannelMixerCommand : RasterCommand
	{
		// Token: 0x0600040C RID: 1036 RVA: 0x0000676C File Offset: 0x00005B6C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				_COLORDATA colordata;
				*(ref colordata + 12) = this.RedFactor.Blue;
				*(ref colordata + 8) = this.RedFactor.Green;
				*(ref colordata + 4) = this.RedFactor.Red;
				*(ref colordata + 16) = this.RedFactor.Constant;
				_COLORDATA colordata2;
				*(ref colordata2 + 12) = this.GreenFactor.Blue;
				*(ref colordata2 + 8) = this.GreenFactor.Green;
				*(ref colordata2 + 4) = this.GreenFactor.Red;
				*(ref colordata2 + 16) = this.GreenFactor.Constant;
				_COLORDATA colordata3;
				*(ref colordata3 + 12) = this.BlueFactor.Blue;
				*(ref colordata3 + 8) = this.BlueFactor.Green;
				*(ref colordata3 + 4) = this.BlueFactor.Red;
				*(ref colordata3 + 16) = this.BlueFactor.Constant;
				result = <Module>.L_ChannelMix((_BITMAPHANDLE*)bitmap.ToPointer(), &colordata, &colordata2, &colordata3, 0U);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x000066B8 File Offset: 0x00005AB8
		public ChannelMixerCommand(ChannelMixerCommandFactor redFactor, ChannelMixerCommandFactor greenFactor, ChannelMixerCommandFactor blueFactor)
		{
			this._redFactor = redFactor;
			this._greenFactor = greenFactor;
			this._blueFactor = blueFactor;
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00006678 File Offset: 0x00005A78
		public ChannelMixerCommand()
		{
			this._redFactor = new ChannelMixerCommandFactor(0, 0, 0, 0);
			this._greenFactor = new ChannelMixerCommandFactor(0, 0, 0, 0);
			this._blueFactor = new ChannelMixerCommandFactor(0, 0, 0, 0);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x000066E0 File Offset: 0x00005AE0
		public override string ToString()
		{
			return "Channel Mixer";
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x00006730 File Offset: 0x00005B30
		// (set) Token: 0x06000411 RID: 1041 RVA: 0x000066F4 File Offset: 0x00005AF4
		public ChannelMixerCommandFactor RedFactor
		{
			get
			{
				return this._redFactor;
			}
			set
			{
				this._redFactor = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x00006744 File Offset: 0x00005B44
		// (set) Token: 0x06000413 RID: 1043 RVA: 0x00006708 File Offset: 0x00005B08
		public ChannelMixerCommandFactor GreenFactor
		{
			get
			{
				return this._greenFactor;
			}
			set
			{
				this._greenFactor = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x00006758 File Offset: 0x00005B58
		// (set) Token: 0x06000415 RID: 1045 RVA: 0x0000671C File Offset: 0x00005B1C
		public ChannelMixerCommandFactor BlueFactor
		{
			get
			{
				return this._blueFactor;
			}
			set
			{
				this._blueFactor = value;
			}
		}

		// Token: 0x04000541 RID: 1345
		private ChannelMixerCommandFactor _redFactor;

		// Token: 0x04000542 RID: 1346
		private ChannelMixerCommandFactor _greenFactor;

		// Token: 0x04000543 RID: 1347
		private ChannelMixerCommandFactor _blueFactor;
	}
}
