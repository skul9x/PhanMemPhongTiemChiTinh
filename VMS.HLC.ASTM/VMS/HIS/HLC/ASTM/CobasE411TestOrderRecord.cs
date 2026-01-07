using System;
using System.Collections.Generic;
using System.Linq;

namespace VMS.HIS.HLC.ASTM
{
	// Token: 0x0200000C RID: 12
	[Serializable]
	public class CobasE411TestOrderRecord : AstmBaseRecord
	{
		// Token: 0x0600003D RID: 61 RVA: 0x00002D37 File Offset: 0x00000F37
		public CobasE411TestOrderRecord() : this(string.Empty)
		{
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002D48 File Offset: 0x00000F48
		public CobasE411TestOrderRecord(string rawString)
		{
			this.RecordType = new AstmField(0, "O");
			base.RecordLength = 30;
			base.DefaultValue = string.Empty;
			base.Parse(rawString);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002E40 File Offset: 0x00001040
		public string CreateUniversalTestid(List<string> pOrderList)
		{
			List<string> list = (from s in pOrderList
			select string.Format("{0}{0}{0}{1}{0}", base.Rules.ComponentDelimiter, s)).ToList<string>();
			return string.Join(base.Rules.RepeatDelimiter.ToString(), list.ToArray());
		}

		// Token: 0x04000025 RID: 37
		public AstmField ActionCode = new AstmField(11);

		// Token: 0x04000026 RID: 38
		public AstmField DateTimeResultReportedOrLastModified = new AstmField(22);

		// Token: 0x04000027 RID: 39
		public AstmField InstrumentSpecimenId = new AstmField(3);

		// Token: 0x04000028 RID: 40
		public AstmField Priority = new AstmField(5);

		// Token: 0x04000029 RID: 41
		public AstmField ReportTypes = new AstmField(25);

		// Token: 0x0400002A RID: 42
		public AstmField RequestOrderDateAndTime = new AstmField(6);

		// Token: 0x0400002B RID: 43
		public AstmField SequenceNumber = new AstmField(1);

		// Token: 0x0400002C RID: 44
		public AstmField SpecimenCollectionDateAndTime = new AstmField(7);

		// Token: 0x0400002D RID: 45
		public AstmField SpecimenDescriptor = new AstmField(15);

		// Token: 0x0400002E RID: 46
		public AstmField SpecimenId = new AstmField(2);

		// Token: 0x0400002F RID: 47
		public AstmField UniversalTestId = new AstmField(4);
	}
}
