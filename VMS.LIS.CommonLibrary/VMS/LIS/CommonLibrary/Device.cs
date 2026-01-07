using System;
using System.IO.Ports;

namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000046 RID: 70
	public class Device
	{
		// Token: 0x0600023E RID: 574 RVA: 0x00014060 File Offset: 0x00012260
		public Device()
		{
			this.DeviceGuid = Guid.NewGuid();
			this.DeviceType = ConnectorType.RS232;
			this.Status = true;
			this.DeviceName = string.Empty;
			this.DeviceAsembly = string.Empty;
			this.DeviceNameSpace = string.Empty;
			this.Connector = string.Empty;
			this.BaudRate = 9600;
			this.DataBits = 8;
			this.StopBits = StopBits.One;
			this.Parity = Parity.None;
			this.Handshake = Handshake.None;
			this.RtsEnable = false;
			this.DtrEnable = false;
			this.TimeInterval = 100;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600023F RID: 575 RVA: 0x00014108 File Offset: 0x00012308
		// (set) Token: 0x06000240 RID: 576 RVA: 0x0001411F File Offset: 0x0001231F
		public ConnectorType DeviceType { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000241 RID: 577 RVA: 0x00014128 File Offset: 0x00012328
		// (set) Token: 0x06000242 RID: 578 RVA: 0x0001413F File Offset: 0x0001233F
		public Guid DeviceGuid { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000243 RID: 579 RVA: 0x00014148 File Offset: 0x00012348
		// (set) Token: 0x06000244 RID: 580 RVA: 0x0001415F File Offset: 0x0001235F
		public bool Status { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000245 RID: 581 RVA: 0x00014168 File Offset: 0x00012368
		// (set) Token: 0x06000246 RID: 582 RVA: 0x0001417F File Offset: 0x0001237F
		public string DeviceName { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000247 RID: 583 RVA: 0x00014188 File Offset: 0x00012388
		// (set) Token: 0x06000248 RID: 584 RVA: 0x0001419F File Offset: 0x0001239F
		public string DeviceAsembly { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000249 RID: 585 RVA: 0x000141A8 File Offset: 0x000123A8
		// (set) Token: 0x0600024A RID: 586 RVA: 0x000141BF File Offset: 0x000123BF
		public string DeviceNameSpace { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600024B RID: 587 RVA: 0x000141C8 File Offset: 0x000123C8
		// (set) Token: 0x0600024C RID: 588 RVA: 0x000141DF File Offset: 0x000123DF
		public string Connector { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600024D RID: 589 RVA: 0x000141E8 File Offset: 0x000123E8
		// (set) Token: 0x0600024E RID: 590 RVA: 0x000141FF File Offset: 0x000123FF
		public int BaudRate { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600024F RID: 591 RVA: 0x00014208 File Offset: 0x00012408
		// (set) Token: 0x06000250 RID: 592 RVA: 0x0001421F File Offset: 0x0001241F
		public int DataBits { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000251 RID: 593 RVA: 0x00014228 File Offset: 0x00012428
		// (set) Token: 0x06000252 RID: 594 RVA: 0x0001423F File Offset: 0x0001243F
		public StopBits StopBits { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000253 RID: 595 RVA: 0x00014248 File Offset: 0x00012448
		// (set) Token: 0x06000254 RID: 596 RVA: 0x0001425F File Offset: 0x0001245F
		public Parity Parity { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000255 RID: 597 RVA: 0x00014268 File Offset: 0x00012468
		// (set) Token: 0x06000256 RID: 598 RVA: 0x0001427F File Offset: 0x0001247F
		public Handshake Handshake { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000257 RID: 599 RVA: 0x00014288 File Offset: 0x00012488
		// (set) Token: 0x06000258 RID: 600 RVA: 0x0001429F File Offset: 0x0001249F
		public bool RtsEnable { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000259 RID: 601 RVA: 0x000142A8 File Offset: 0x000124A8
		// (set) Token: 0x0600025A RID: 602 RVA: 0x000142BF File Offset: 0x000124BF
		public bool DtrEnable { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600025B RID: 603 RVA: 0x000142C8 File Offset: 0x000124C8
		// (set) Token: 0x0600025C RID: 604 RVA: 0x000142DF File Offset: 0x000124DF
		public int TimeInterval { get; set; }
	}
}
