using System;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000216 RID: 534
	public class ColorLevelCommandData
	{
		// Token: 0x06000385 RID: 901 RVA: 0x00006CF8 File Offset: 0x000060F8
		public ColorLevelCommandData(int minimumInput, int maximumInput, int minimumOutput, int maximumOutput, int gamma)
		{
			this._minimumInput = minimumInput;
			this._maximumInput = maximumInput;
			this._minimumOutput = minimumOutput;
			this._maximumOutput = maximumOutput;
			this._gamma = gamma;
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00006CB8 File Offset: 0x000060B8
		public ColorLevelCommandData()
		{
			this._minimumInput = 0;
			this._maximumInput = 255;
			this._minimumOutput = 0;
			this._maximumOutput = 255;
			this._gamma = 100;
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00006CB8 File Offset: 0x000060B8
		private ColorLevelCommandData(int dummy)
		{
			this._minimumInput = 0;
			this._maximumInput = 255;
			this._minimumOutput = 0;
			this._maximumOutput = 255;
			this._gamma = 100;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x00006D30 File Offset: 0x00006130
		internal void SetColorLevel(int minimumInput, int maximumInput, int minimumOutput, int maximumOutput, int gamma)
		{
			this._minimumInput = minimumInput;
			this._maximumInput = maximumInput;
			this._minimumOutput = minimumOutput;
			this._maximumOutput = maximumOutput;
			this._gamma = gamma;
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00006D64 File Offset: 0x00006164
		// (set) Token: 0x0600038A RID: 906 RVA: 0x00006D78 File Offset: 0x00006178
		public int MinimumInput
		{
			get
			{
				return this._minimumInput;
			}
			set
			{
				this._minimumInput = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00006D8C File Offset: 0x0000618C
		// (set) Token: 0x0600038C RID: 908 RVA: 0x00006DA0 File Offset: 0x000061A0
		public int MaximumInput
		{
			get
			{
				return this._maximumInput;
			}
			set
			{
				this._maximumInput = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00006DB4 File Offset: 0x000061B4
		// (set) Token: 0x0600038E RID: 910 RVA: 0x00006DC8 File Offset: 0x000061C8
		public int MinimumOutput
		{
			get
			{
				return this._minimumOutput;
			}
			set
			{
				this._minimumOutput = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00006DDC File Offset: 0x000061DC
		// (set) Token: 0x06000390 RID: 912 RVA: 0x00006DF0 File Offset: 0x000061F0
		public int MaximumOutput
		{
			get
			{
				return this._maximumOutput;
			}
			set
			{
				this._maximumOutput = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00006E04 File Offset: 0x00006204
		// (set) Token: 0x06000392 RID: 914 RVA: 0x00006E18 File Offset: 0x00006218
		public int Gamma
		{
			get
			{
				return this._gamma;
			}
			set
			{
				this._gamma = value;
			}
		}

		// Token: 0x04000507 RID: 1287
		private int _minimumInput;

		// Token: 0x04000508 RID: 1288
		private int _maximumInput;

		// Token: 0x04000509 RID: 1289
		private int _minimumOutput;

		// Token: 0x0400050A RID: 1290
		private int _maximumOutput;

		// Token: 0x0400050B RID: 1291
		private int _gamma;
	}
}
