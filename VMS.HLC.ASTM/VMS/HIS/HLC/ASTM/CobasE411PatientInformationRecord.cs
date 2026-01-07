using System;

namespace VMS.HIS.HLC.ASTM
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	public class CobasE411PatientInformationRecord : AstmBaseRecord
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00002BFD File Offset: 0x00000DFD
		public CobasE411PatientInformationRecord() : this(string.Empty)
		{
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002C10 File Offset: 0x00000E10
		public CobasE411PatientInformationRecord(string rawString)
		{
			this.RecordType = new AstmField(0, "P");
			base.RecordLength = 1;
			base.DefaultValue = string.Empty;
			base.Parse(rawString);
		}

		// Token: 0x0400001A RID: 26
		public AstmField SequenceNumber = new AstmField(1);
	}
}
