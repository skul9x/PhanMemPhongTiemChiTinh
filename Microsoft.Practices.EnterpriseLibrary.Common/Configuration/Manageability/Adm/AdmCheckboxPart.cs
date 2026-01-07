using System;
using System.IO;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm
{
	// Token: 0x02000032 RID: 50
	public class AdmCheckboxPart : AdmPart
	{
		// Token: 0x06000131 RID: 305 RVA: 0x000048C9 File Offset: 0x000038C9
		internal AdmCheckboxPart(string partName, string keyName, string valueName, bool checkedByDefault, bool valueForOn, bool valueForOff) : base(partName, keyName, valueName)
		{
			this.checkedByDefault = checkedByDefault;
			this.valueForOn = valueForOn;
			this.valueForOff = valueForOff;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000048EC File Offset: 0x000038EC
		protected override void WritePart(TextWriter writer)
		{
			base.WritePart(writer);
			if (this.valueForOn)
			{
				writer.WriteLine("\t\t\tVALUEON NUMERIC 1");
			}
			if (this.valueForOff)
			{
				writer.WriteLine("\t\t\tVALUEOFF NUMERIC 0");
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000133 RID: 307 RVA: 0x0000491B File Offset: 0x0000391B
		public bool CheckedByDefault
		{
			get
			{
				return this.checkedByDefault;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00004923 File Offset: 0x00003923
		public bool ValueForOn
		{
			get
			{
				return this.valueForOn;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000135 RID: 309 RVA: 0x0000492B File Offset: 0x0000392B
		public bool ValueForOff
		{
			get
			{
				return this.valueForOff;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00004933 File Offset: 0x00003933
		protected override string PartTypeTemplate
		{
			get
			{
				if (!this.checkedByDefault)
				{
					return "\t\t\tCHECKBOX";
				}
				return "\t\t\tCHECKBOX DEFCHECKED";
			}
		}

		// Token: 0x0400004A RID: 74
		internal const string CheckBoxTemplate = "\t\t\tCHECKBOX";

		// Token: 0x0400004B RID: 75
		internal const string CheckBoxCheckedTemplate = "\t\t\tCHECKBOX DEFCHECKED";

		// Token: 0x0400004C RID: 76
		internal const string DefaultCheckBoxOnTemplate = "\t\t\tVALUEON NUMERIC 1";

		// Token: 0x0400004D RID: 77
		internal const string DefaultCheckBoxOffTemplate = "\t\t\tVALUEOFF NUMERIC 0";

		// Token: 0x0400004E RID: 78
		private bool checkedByDefault;

		// Token: 0x0400004F RID: 79
		private bool valueForOn;

		// Token: 0x04000050 RID: 80
		private bool valueForOff;
	}
}
