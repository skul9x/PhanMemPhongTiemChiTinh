using System;

namespace VMS.HIS.HLC.ASTM
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class AstmTerminationResultRecord : AstmBaseRecord
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00002ADD File Offset: 0x00000CDD
		public AstmTerminationResultRecord() : this(string.Empty)
		{
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002AF0 File Offset: 0x00000CF0
		public AstmTerminationResultRecord(string rawString)
		{
			this.RecordType = new AstmField(0, "L");
			base.RecordLength = 2;
			base.DefaultValue = string.Empty;
			base.Parse(rawString);
		}

		// Token: 0x04000012 RID: 18
		public AstmField SequenceNumber = new AstmField(1, "1");

		// Token: 0x04000013 RID: 19
		public AstmField TerminationCode = new AstmField(2, "L");
	}
}
