using System;
using System.ComponentModel;
using System.IO.Ports;

namespace App.Properties
{
	// Token: 0x0200004D RID: 77
	public class GCOMProperty
	{
		// Token: 0x0600017B RID: 379 RVA: 0x0000BE20 File Offset: 0x0000A020
		public GCOMProperty()
		{
			this.COMNAME = "COM1";
			this.Baudrate = BaudRate.Baud4800;
			this.Databits = 8;
			this.Stopbits = StopBits.One;
			this.Parity = Parity.None;
			this.Autostart = true;
			this.GCOMVn = false;
			this.KvpMax = 150m;
			this.KvpMin = 15m;
			this.KvpStep = 0.5m;
			this.mAMax = 1000;
			this.mAMin = 0;
			this.mAStep = 1;
			this.msMax = 5000;
			this.msMin = 1;
			this.msStep = 1;
			this.TimeofResendData = 5;
			this.TimetoResendData = 5;
			this.TimeofResendExp = 5;
			this.TimetoResendExp = 5;
			this.pwdON = false;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600017C RID: 380 RVA: 0x0000BF08 File Offset: 0x0000A108
		// (set) Token: 0x0600017D RID: 381 RVA: 0x0000BF1F File Offset: 0x0000A11F
		[Category("COM Interface")]
		[Description("Active COM")]
		[DisplayName("COM is active")]
		[Browsable(true)]
		[ReadOnly(false)]
		public bool hasGCOM { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600017E RID: 382 RVA: 0x0000BF28 File Offset: 0x0000A128
		// (set) Token: 0x0600017F RID: 383 RVA: 0x0000BF3F File Offset: 0x0000A13F
		[Description("COM name")]
		[DisplayName("COM name")]
		[ReadOnly(false)]
		[Category("COM Interface")]
		[Browsable(true)]
		public string COMNAME { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000180 RID: 384 RVA: 0x0000BF48 File Offset: 0x0000A148
		// (set) Token: 0x06000181 RID: 385 RVA: 0x0000BF5F File Offset: 0x0000A15F
		[Category("COM Interface")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Baudrate. Default value=8")]
		[DisplayName("Baudrate")]
		public BaudRate Baudrate { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000182 RID: 386 RVA: 0x0000BF68 File Offset: 0x0000A168
		// (set) Token: 0x06000183 RID: 387 RVA: 0x0000BF7F File Offset: 0x0000A17F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("COM Interface")]
		[Description("Databits")]
		[DisplayName("Databits")]
		public int Databits { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000184 RID: 388 RVA: 0x0000BF88 File Offset: 0x0000A188
		// (set) Token: 0x06000185 RID: 389 RVA: 0x0000BF9F File Offset: 0x0000A19F
		[Category("COM Interface")]
		[DisplayName("Stopbits")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Stopbits.Default value=StopBits.One")]
		public StopBits Stopbits { get; set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000186 RID: 390 RVA: 0x0000BFA8 File Offset: 0x0000A1A8
		// (set) Token: 0x06000187 RID: 391 RVA: 0x0000BFBF File Offset: 0x0000A1BF
		[Browsable(true)]
		[Description("Parity.Default value=Parity.None")]
		[DisplayName("Parity")]
		[ReadOnly(false)]
		[Category("COM Interface")]
		public Parity Parity { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000188 RID: 392 RVA: 0x0000BFC8 File Offset: 0x0000A1C8
		// (set) Token: 0x06000189 RID: 393 RVA: 0x0000BFDF File Offset: 0x0000A1DF
		[Description("Auto start COM")]
		[DisplayName("Autostart")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("COM Interface")]
		public bool Autostart { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600018A RID: 394 RVA: 0x0000BFE8 File Offset: 0x0000A1E8
		// (set) Token: 0x0600018B RID: 395 RVA: 0x0000BFFF File Offset: 0x0000A1FF
		[Category("COM Interface")]
		[ReadOnly(false)]
		[DisplayName("GCOMVn")]
		[Browsable(true)]
		[Description("No Desc")]
		public bool GCOMVn { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600018C RID: 396 RVA: 0x0000C008 File Offset: 0x0000A208
		// (set) Token: 0x0600018D RID: 397 RVA: 0x0000C01F File Offset: 0x0000A21F
		[Browsable(true)]
		[DisplayName("KvpMin")]
		[ReadOnly(false)]
		[Category("Cấu hình Kvp")]
		[Description("")]
		public decimal KvpMin { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600018E RID: 398 RVA: 0x0000C028 File Offset: 0x0000A228
		// (set) Token: 0x0600018F RID: 399 RVA: 0x0000C03F File Offset: 0x0000A23F
		[DisplayName("KvpMax")]
		[Browsable(true)]
		[Category("Cấu hình Kvp")]
		[Description("")]
		[ReadOnly(false)]
		public decimal KvpMax { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000190 RID: 400 RVA: 0x0000C048 File Offset: 0x0000A248
		// (set) Token: 0x06000191 RID: 401 RVA: 0x0000C05F File Offset: 0x0000A25F
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình Kvp")]
		[Description("")]
		[DisplayName("KvpStep")]
		public decimal KvpStep { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000192 RID: 402 RVA: 0x0000C068 File Offset: 0x0000A268
		// (set) Token: 0x06000193 RID: 403 RVA: 0x0000C07F File Offset: 0x0000A27F
		[DisplayName("mAMin")]
		[ReadOnly(false)]
		[Category("Cấu hình mA")]
		[Description("")]
		[Browsable(true)]
		public int mAMin { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000194 RID: 404 RVA: 0x0000C088 File Offset: 0x0000A288
		// (set) Token: 0x06000195 RID: 405 RVA: 0x0000C09F File Offset: 0x0000A29F
		[Category("Cấu hình mA")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("")]
		[DisplayName("mAMax")]
		public int mAMax { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000196 RID: 406 RVA: 0x0000C0A8 File Offset: 0x0000A2A8
		// (set) Token: 0x06000197 RID: 407 RVA: 0x0000C0BF File Offset: 0x0000A2BF
		[Category("Cấu hình mA")]
		[Description("")]
		[DisplayName("mAStep")]
		[ReadOnly(false)]
		[Browsable(true)]
		public int mAStep { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000198 RID: 408 RVA: 0x0000C0C8 File Offset: 0x0000A2C8
		// (set) Token: 0x06000199 RID: 409 RVA: 0x0000C0DF File Offset: 0x0000A2DF
		[DisplayName("msMin")]
		[Description("")]
		[Browsable(true)]
		[ReadOnly(false)]
		[Category("Cấu hình ms")]
		public int msMin { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600019A RID: 410 RVA: 0x0000C0E8 File Offset: 0x0000A2E8
		// (set) Token: 0x0600019B RID: 411 RVA: 0x0000C0FF File Offset: 0x0000A2FF
		[Category("Cấu hình ms")]
		[DisplayName("msMax")]
		[Description("")]
		[Browsable(true)]
		[ReadOnly(false)]
		public int msMax { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600019C RID: 412 RVA: 0x0000C108 File Offset: 0x0000A308
		// (set) Token: 0x0600019D RID: 413 RVA: 0x0000C11F File Offset: 0x0000A31F
		[Description("")]
		[DisplayName("msStep")]
		[ReadOnly(false)]
		[Category("Cấu hình ms")]
		[Browsable(true)]
		public int msStep { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600019E RID: 414 RVA: 0x0000C128 File Offset: 0x0000A328
		// (set) Token: 0x0600019F RID: 415 RVA: 0x0000C13F File Offset: 0x0000A33F
		[DisplayName("TimeofResendData")]
		[ReadOnly(false)]
		[Category("COM Interface")]
		[Description("Time of ResendData")]
		[Browsable(true)]
		public int TimeofResendData { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x0000C148 File Offset: 0x0000A348
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x0000C15F File Offset: 0x0000A35F
		[Category("COM Interface")]
		[ReadOnly(false)]
		[Browsable(true)]
		[Description("Time to ResendData(seconds)")]
		[DisplayName("TimetoResendData")]
		public int TimetoResendData { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x0000C168 File Offset: 0x0000A368
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x0000C17F File Offset: 0x0000A37F
		[Category("COM Interface")]
		[Description("Time of ResendExp")]
		[DisplayName("TimeofResendExp")]
		[ReadOnly(false)]
		[Browsable(true)]
		public int TimeofResendExp { get; set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x0000C188 File Offset: 0x0000A388
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x0000C19F File Offset: 0x0000A39F
		[Description("Time to ResendExp")]
		[DisplayName("TimetoResendExp")]
		[ReadOnly(false)]
		[Category("COM Interface")]
		[Browsable(true)]
		public int TimetoResendExp { get; set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x0000C1A8 File Offset: 0x0000A3A8
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x0000C1BF File Offset: 0x0000A3BF
		[Category("PWD")]
		[Description("pwdON")]
		[DisplayName("pwdON")]
		[ReadOnly(false)]
		[Browsable(true)]
		public bool pwdON { get; set; }
	}
}
