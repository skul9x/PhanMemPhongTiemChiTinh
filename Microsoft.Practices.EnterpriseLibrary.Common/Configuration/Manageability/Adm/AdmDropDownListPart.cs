using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability.Adm
{
	// Token: 0x02000038 RID: 56
	public class AdmDropDownListPart : AdmPart
	{
		// Token: 0x06000172 RID: 370 RVA: 0x000055AE File Offset: 0x000045AE
		public AdmDropDownListPart(string partName, string keyName, string valueName, IEnumerable<AdmDropDownListItem> items, string defaultValue) : base(partName, keyName, valueName)
		{
			this.items = items;
			this.defaultValue = defaultValue;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000055CC File Offset: 0x000045CC
		protected override void WritePart(TextWriter writer)
		{
			base.WritePart(writer);
			writer.WriteLine("\t\t\tITEMLIST");
			foreach (AdmDropDownListItem admDropDownListItem in this.items)
			{
				if (admDropDownListItem.Name.Equals(this.defaultValue))
				{
					writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "\t\t\t\tNAME \"{0}\" VALUE \"{1}\" DEFAULT", new object[]
					{
						admDropDownListItem.Name,
						admDropDownListItem.Value
					}));
				}
				else
				{
					writer.WriteLine(string.Format(CultureInfo.InvariantCulture, "\t\t\t\tNAME \"{0}\" VALUE \"{1}\"", new object[]
					{
						admDropDownListItem.Name,
						admDropDownListItem.Value
					}));
				}
			}
			writer.WriteLine("\t\t\tEND ITEMLIST");
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000174 RID: 372 RVA: 0x000056AC File Offset: 0x000046AC
		public string DefaultValue
		{
			get
			{
				return this.defaultValue;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000175 RID: 373 RVA: 0x000056B4 File Offset: 0x000046B4
		public IEnumerable<AdmDropDownListItem> Items
		{
			get
			{
				return this.items;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000176 RID: 374 RVA: 0x000056BC File Offset: 0x000046BC
		protected override string PartTypeTemplate
		{
			get
			{
				return "\t\t\tDROPDOWNLIST";
			}
		}

		// Token: 0x04000068 RID: 104
		public const string DropDownListTemplate = "\t\t\tDROPDOWNLIST";

		// Token: 0x04000069 RID: 105
		public const string ItemListStartTemplate = "\t\t\tITEMLIST";

		// Token: 0x0400006A RID: 106
		public const string ListItemTemplate = "\t\t\t\tNAME \"{0}\" VALUE \"{1}\"";

		// Token: 0x0400006B RID: 107
		public const string DefaultListItemTemplate = "\t\t\t\tNAME \"{0}\" VALUE \"{1}\" DEFAULT";

		// Token: 0x0400006C RID: 108
		public const string ItemListEndTemplate = "\t\t\tEND ITEMLIST";

		// Token: 0x0400006D RID: 109
		private IEnumerable<AdmDropDownListItem> items;

		// Token: 0x0400006E RID: 110
		private string defaultValue;
	}
}
