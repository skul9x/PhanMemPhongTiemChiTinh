using System;

namespace VMS.HIS.HLC.ASTM
{
	// Token: 0x0200000A RID: 10
	[Serializable]
	public class CobasE411ResultRecord : AstmBaseRecord
	{
		// Token: 0x0600003A RID: 58 RVA: 0x00002C5F File Offset: 0x00000E5F
		public CobasE411ResultRecord() : this(string.Empty)
		{
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002C70 File Offset: 0x00000E70
		public CobasE411ResultRecord(string rawString)
		{
			this.RecordType = new AstmField(0, "R");
			base.RecordLength = 13;
			base.DefaultValue = string.Empty;
			base.Parse(rawString);
		}

		// Token: 0x0400001B RID: 27
		public AstmField DataOrMeasurementValue = new AstmField(3);

		// Token: 0x0400001C RID: 28
		public AstmField DateTimeTestCompleted = new AstmField(12);

		// Token: 0x0400001D RID: 29
		public AstmField DateTimeTestStarted = new AstmField(11);

		// Token: 0x0400001E RID: 30
		public AstmField OperatorIdentification = new AstmField(10);

		// Token: 0x0400001F RID: 31
		public AstmField ReferenceRanges = new AstmField(5);

		// Token: 0x04000020 RID: 32
		public AstmField ResultAbnormalFlags = new AstmField(6);

		// Token: 0x04000021 RID: 33
		public AstmField ResultStatus = new AstmField(8);

		// Token: 0x04000022 RID: 34
		public AstmField SequenceNumber = new AstmField(1);

		// Token: 0x04000023 RID: 35
		public AstmField Units = new AstmField(4);

		// Token: 0x04000024 RID: 36
		public AstmField UniversalTestId = new AstmField(2);
	}
}
