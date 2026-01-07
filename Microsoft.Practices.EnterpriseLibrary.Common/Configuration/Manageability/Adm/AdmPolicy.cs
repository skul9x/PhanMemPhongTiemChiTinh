using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm
{
	// Token: 0x0200003B RID: 59
	public class AdmPolicy
	{
		// Token: 0x0600017E RID: 382 RVA: 0x0000584E File Offset: 0x0000484E
		internal AdmPolicy(string name, string keyName, string valueName)
		{
			this.keyName = keyName;
			this.name = name;
			this.valueName = valueName;
			this.parts = new List<AdmPart>();
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00005876 File Offset: 0x00004876
		internal void AddPart(AdmPart part)
		{
			this.parts.Add(part);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00005884 File Offset: 0x00004884
		internal void Write(TextWriter writer)
		{
			writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "\tPOLICY \"{0}\"", new object[]
			{
				this.name
			}));
			writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "\t\t\tKEYNAME \"Software\\Policies\\{0}\"", new object[]
			{
				this.keyName
			}));
			if (this.valueName != null)
			{
				writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "\t\t\tVALUENAME \"{0}\" VALUEON NUMERIC 1 VALUEOFF NUMERIC 0", new object[]
				{
					this.valueName
				}));
			}
			foreach (AdmPart admPart in this.parts)
			{
				admPart.Write(writer);
			}
			writer.WriteLine("\tEND POLICY");
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000181 RID: 385 RVA: 0x00005960 File Offset: 0x00004960
		public string KeyName
		{
			get
			{
				return this.keyName;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00005968 File Offset: 0x00004968
		public IEnumerable<AdmPart> Parts
		{
			get
			{
				return this.parts;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00005970 File Offset: 0x00004970
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00005978 File Offset: 0x00004978
		public string ValueName
		{
			get
			{
				return this.valueName;
			}
		}

		// Token: 0x04000076 RID: 118
		internal const string PolicyStartTemplate = "\tPOLICY \"{0}\"";

		// Token: 0x04000077 RID: 119
		internal const string KeyNameTemplate = "\t\t\tKEYNAME \"Software\\Policies\\{0}\"";

		// Token: 0x04000078 RID: 120
		internal const string ValueNameTemplate = "\t\t\tVALUENAME \"{0}\" VALUEON NUMERIC 1 VALUEOFF NUMERIC 0";

		// Token: 0x04000079 RID: 121
		internal const string PolicyEndTemplate = "\tEND POLICY";

		// Token: 0x0400007A RID: 122
		private List<AdmPart> parts;

		// Token: 0x0400007B RID: 123
		private string keyName;

		// Token: 0x0400007C RID: 124
		private string name;

		// Token: 0x0400007D RID: 125
		private string valueName;
	}
}
