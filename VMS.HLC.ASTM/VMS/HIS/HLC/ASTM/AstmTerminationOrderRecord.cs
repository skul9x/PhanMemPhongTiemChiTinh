using System;

namespace VMS.HIS.HLC.ASTM
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class AstmTerminationOrderRecord : AstmBaseRecord
	{
		// Token: 0x06000032 RID: 50 RVA: 0x00002A67 File Offset: 0x00000C67
		public AstmTerminationOrderRecord() : this(string.Empty)
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002A78 File Offset: 0x00000C78
		public AstmTerminationOrderRecord(string rawString)
		{
			this.RecordType = new AstmField(0, "L");
			base.RecordLength = 2;
			base.DefaultValue = string.Empty;
			base.Parse(rawString);
		}

		// Token: 0x04000010 RID: 16
		public AstmField SequenceNumber = new AstmField(1, "1");

		// Token: 0x04000011 RID: 17
		public AstmField TerminationCode = new AstmField(2, "F");
	}
}
