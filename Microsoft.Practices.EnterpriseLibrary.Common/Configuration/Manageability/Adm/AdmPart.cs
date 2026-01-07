using System;
using System.Globalization;
using System.IO;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm
{
	// Token: 0x02000031 RID: 49
	public abstract class AdmPart
	{
		// Token: 0x0600012A RID: 298 RVA: 0x000047D4 File Offset: 0x000037D4
		protected AdmPart(string partName, string keyName, string valueName)
		{
			this.keyName = keyName;
			this.partName = partName;
			this.valueName = valueName;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000047F4 File Offset: 0x000037F4
		public void Write(TextWriter writer)
		{
			writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "\t\tPART \"{0}\"", new object[]
			{
				this.partName
			}));
			this.WritePart(writer);
			writer.WriteLine("\t\tEND PART");
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000483C File Offset: 0x0000383C
		protected virtual void WritePart(TextWriter writer)
		{
			writer.WriteLine(this.PartTypeTemplate);
			if (this.valueName != null)
			{
				writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "\t\t\tVALUENAME \"{0}\"", new object[]
				{
					this.valueName
				}));
			}
			if (this.keyName != null)
			{
				writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "\t\t\tKEYNAME \"Software\\Policies\\{0}\"", new object[]
				{
					this.keyName
				}));
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600012D RID: 301 RVA: 0x000048B1 File Offset: 0x000038B1
		public string KeyName
		{
			get
			{
				return this.keyName;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600012E RID: 302 RVA: 0x000048B9 File Offset: 0x000038B9
		public string PartName
		{
			get
			{
				return this.partName;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600012F RID: 303 RVA: 0x000048C1 File Offset: 0x000038C1
		public string ValueName
		{
			get
			{
				return this.valueName;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000130 RID: 304
		protected abstract string PartTypeTemplate { get; }

		// Token: 0x04000043 RID: 67
		public const string PartStartTemplate = "\t\tPART \"{0}\"";

		// Token: 0x04000044 RID: 68
		public const string PartEndTemplate = "\t\tEND PART";

		// Token: 0x04000045 RID: 69
		public const string ValueNameTemplate = "\t\t\tVALUENAME \"{0}\"";

		// Token: 0x04000046 RID: 70
		public const string KeyNameTemplate = "\t\t\tKEYNAME \"Software\\Policies\\{0}\"";

		// Token: 0x04000047 RID: 71
		private string keyName;

		// Token: 0x04000048 RID: 72
		private string partName;

		// Token: 0x04000049 RID: 73
		private string valueName;
	}
}
